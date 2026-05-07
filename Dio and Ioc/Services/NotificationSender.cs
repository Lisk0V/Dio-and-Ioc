using Dio_and_Ioc.Logging;

namespace Dio_and_Ioc.Services
{
    public class NotificationSender
    {
        private readonly INotificationService _service;
        private readonly ILogger _logger;

        public NotificationSender(INotificationService service, ILogger logger)
        {
            _service = service;
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.LogInfo($"NotificationSender использует сервис: {_service.ServiceName}");
            _service.Send(message);
        }
    }
}
