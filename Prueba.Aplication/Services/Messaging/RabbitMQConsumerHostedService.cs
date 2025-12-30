using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Prueba.Aplication.Configuration;
using Prueba.Domain.Messages;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Prueba.Aplication.Services.Messaging
{
    public class RabbitMQConsumerHostedService : BackgroundService
    {
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<RabbitMQConsumerHostedService> _logger;
        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMQConsumerHostedService(
            IOptions<RabbitMQSettings> settings,
            ILogger<RabbitMQConsumerHostedService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _settings.HostName,
                    Port = _settings.Port,
                    UserName = _settings.UserName,
                    Password = _settings.Password,
                    DispatchConsumersAsync = true,
                    AutomaticRecoveryEnabled = true
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                _channel.QueueDeclare(
                    queue: _settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.Received += async (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var json = Encoding.UTF8.GetString(body);
                        var message = JsonSerializer.Deserialize<StockChangedMessage>(json);

                        if (message != null)
                        {
                            ProcessStockChangedMessage(message);
                        }

                        _channel.BasicAck(ea.DeliveryTag, multiple: false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error al procesar mensaje");
                        _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                };

                _channel.BasicConsume(
                    queue: _settings.QueueName,
                    autoAck: false,
                    consumer: consumer);

                _logger.LogInformation("🐰 RabbitMQ Consumer iniciado en cola: {QueueName}", _settings.QueueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al iniciar RabbitMQ Consumer");
            }

            return Task.CompletedTask;
        }

        private void ProcessStockChangedMessage(StockChangedMessage message)
        {
            // Solo mostrar alerta si el stock realmente cambió
            if (message.TipoOperacion == "UPDATE" && message.StockAnterior != message.StockNuevo)
            {
                var cambio = message.StockNuevo - message.StockAnterior;
                var signo = cambio > 0 ? "+" : "";
                
                _logger.LogWarning(
                    "📦 Stock actualizado: {Producto} | {StockAnterior} → {StockNuevo} ({Signo}{Cambio}) | {Fecha:HH:mm:ss}",
                    message.NombreProducto,
                    message.StockAnterior,
                    message.StockNuevo,
                    signo,
                    cambio,
                    message.FechaHora
                );
            }
            else if (message.TipoOperacion == "CREATE")
            {
                _logger.LogInformation(
                    "||||||| Producto creado: {Producto} | Stock inicial: {Stock}",
                    message.NombreProducto,
                    message.StockNuevo
                );
            }
            else if (message.TipoOperacion == "DELETE")
            {
                _logger.LogInformation(
                    "||||||||| Producto eliminado: {Producto}",
                    message.NombreProducto
                );
            }
        }

        public override void Dispose()
        {
            try
            {
                _channel?.Close();
                _connection?.Close();
                _logger.LogInformation("RabbitMQ Consumer detenido");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cerrar RabbitMQ Consumer");
            }
            base.Dispose();
        }
    }
}