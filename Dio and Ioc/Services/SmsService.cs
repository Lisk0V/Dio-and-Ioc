using Dio_and_Ioc.Logging;

namespace Dio_and_Ioc.Services
{
    public class SmsService : INotificationService
    {
        private ILogger _logger;
        private Random _random = new Random();

        public string ServiceName
        {
            get { return "SMS"; }
        }

        public SmsService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.LogInfo("[" + ServiceName + "] Отправка сообщения: \"" + message + "\"");

            // Имитируем случайный сбой (примерно 30% случаев)
            if (_random.Next(0, 10) < 3)
            {
                throw new InvalidOperationException("SMS-шлюз временно недоступен.");
            }

            System.Threading.Thread.Sleep(150);
            _logger.LogInfo("[" + ServiceName + "] Сообщение успешно отправлено.");
        }
    }
}
