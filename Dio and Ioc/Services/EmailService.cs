using Dio_and_Ioc.Logging;

namespace Dio_and_Ioc.Services
{
    public class EmailService : INotificationService
    {
        private ILogger _logger;

        public string ServiceName
        {
            get { return "Email"; }
        }

        public EmailService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.LogInfo("[" + ServiceName + "] Отправка сообщения: \"" + message + "\"");
            System.Threading.Thread.Sleep(150);
            _logger.LogInfo("[" + ServiceName + "] Сообщение успешно отправлено.");
        }
    }
}
