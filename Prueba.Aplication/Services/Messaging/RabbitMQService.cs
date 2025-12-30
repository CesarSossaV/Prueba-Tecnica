using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Prueba.Aplication.Configuration;
using Prueba.Aplication.Interfaces.Messaging;
using RabbitMQ.Client;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Prueba.Aplication.Services.Messaging
{
    public class RabbitMQService : IMessageQueueService, IDisposable
    {
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<RabbitMQService> _logger;
        private IConnection? _connection;
        private IModel? _channel;
        private readonly object _lock = new object();

        public RabbitMQService(
            IOptions<RabbitMQSettings> settings,
            ILogger<RabbitMQService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
            InitializeRabbitMQ();
        }

        private void InitializeRabbitMQ()
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _settings.HostName,
                    Port = _settings.Port,
                    UserName = _settings.UserName,
                    Password = _settings.Password,
                    AutomaticRecoveryEnabled = true,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Declarar la cola (se crea si no existe)
                _channel.QueueDeclare(
                    queue: _settings.QueueName,
                    durable: true,        // Persiste los mensajes
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                _logger.LogInformation("✅ Conectado a RabbitMQ: {HostName}:{Port}", _settings.HostName, _settings.Port);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error al conectar con RabbitMQ");
                throw;
            }
        }

        public Task PublishAsync<T>(T message) where T : class
        {
            lock (_lock)
            {
                try
                {
                    if (_channel == null || !_channel.IsOpen)
                    {
                        InitializeRabbitMQ();
                    }

                    var json = JsonSerializer.Serialize(message);
                    var body = Encoding.UTF8.GetBytes(json);

                    var properties = _channel!.CreateBasicProperties();
                    properties.Persistent = true; // Mensajes persistentes
                    properties.ContentType = "application/json";
                    properties.DeliveryMode = 2; // Persistente

                    _channel.BasicPublish(
                        exchange: string.Empty,
                        routingKey: _settings.QueueName,
                        basicProperties: properties,
                        body: body);

                    _logger.LogInformation("📤 Mensaje publicado en RabbitMQ: {MessageType}", typeof(T).Name);
                    
                    return Task.CompletedTask;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error al publicar mensaje en RabbitMQ");
                    throw;
                }
            }
        }

        public int GetMessageCount()
        {
            try
            {
                if (_channel == null || !_channel.IsOpen)
                {
                    return 0;
                }

                var queueInfo = _channel.QueueDeclarePassive(_settings.QueueName);
                return (int)queueInfo.MessageCount;
            }
            catch
            {
                return 0;
            }
        }

        public void Dispose()
        {
            try
            {
                _channel?.Close();
                _connection?.Close();
                _logger.LogInformation("🔌 Desconectado de RabbitMQ");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cerrar conexión de RabbitMQ");
            }
        }
    }
}