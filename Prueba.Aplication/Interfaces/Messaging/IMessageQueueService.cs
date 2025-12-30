using System.Threading.Tasks;

namespace Prueba.Aplication.Interfaces.Messaging
{
    public interface IMessageQueueService
    {
        /// <summary>
        /// Publica un mensaje en la cola
        /// </summary>
        Task PublishAsync<T>(T message) where T : class;

        /// <summary>
        /// Obtiene el número de mensajes pendientes en la cola
        /// </summary>
        int GetMessageCount();
    }
}