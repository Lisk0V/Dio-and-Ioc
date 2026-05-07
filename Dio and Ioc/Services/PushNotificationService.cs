using Dio_and_Ioc.Logging;

namespace Dio_and_Ioc.Services
{
    public class PushNotificationService : INotificationService
    {
        private ILogger _logger;

        public string ServiceName
        {
            get { return "Push"; }
        }

        public PushNotificationService(ILogger logger)
        {
            _logger = logger;
        }

        public void Send(string message)
        {
            _logger.LogInfo("[" + ServiceName + "] Отправка сообщения: \"" + message + "\"");
            System.Threading.Thread.Sleep(150);

            // Пасхалка: если в сообщении встречается "котик" — сервис мурлычет в логи
            string lower = message.ToLower();
            if (lower.Contains("котик") || lower.Contains("kotik") || lower.Contains("cat"))
            {
                _logger.LogInfo("=^..^= Push доставлен котиком. Мур-мур!");
            }

            _logger.LogInfo("[" + ServiceName + "] Сообщение успешно отправлено.");
        }
    }
}
