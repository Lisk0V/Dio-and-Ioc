using Dio_and_Ioc.Logging;
using Dio_and_Ioc.Services;

namespace Dio_and_Ioc
{
    public partial class MainForm : Form
    {
        private List<INotificationService> _services;
        private ILogger _logger;

        // Конструктор получает список сервисов и логгер через DI
        public MainForm(List<INotificationService> services, ILogger logger)
        {
            InitializeComponent();

            _services = services;
            _logger = logger;

            // Говорим логгеру, в какую форму писать логи на экран
            FileLogger fileLogger = (FileLogger)logger;
            fileLogger.SetForm(this);

            // Заполняем ComboBox названиями сервисов
            foreach (INotificationService service in _services)
            {
                comboBoxService.Items.Add(service.ServiceName);
            }
            if (comboBoxService.Items.Count > 0)
            {
                comboBoxService.SelectedIndex = 0;
            }

            _logger.LogInfo("Приложение запущено.");
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string message = textBoxMessage.Text;

            // Проверка на пустое сообщение
            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.LogError("Попытка отправить пустое сообщение.");
                MessageBox.Show("Сообщение не может быть пустым.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем имя выбранного сервиса
            string selectedName = comboBoxService.SelectedItem.ToString();

            // Ищем нужный сервис 
            INotificationService selectedService = null;
            foreach (INotificationService service in _services)
            {
                if (service.ServiceName == selectedName)
                {
                    selectedService = service;
                    break;
                }
            }

            if (selectedService == null)
            {
                _logger.LogError("Сервис уведомлений не выбран.");
                MessageBox.Show("Выберите тип уведомления.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _logger.LogInfo("Пользователь выбрал сервис: " + selectedService.ServiceName);

            // Отправка через NotificationSender
            NotificationSender notificationSender = new NotificationSender(selectedService, _logger);

            try
            {
                notificationSender.Send(message);
                MessageBox.Show("Уведомление успешно отправлено!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxMessage.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка при отправке через " + selectedService.ServiceName + ": " + ex.Message);
                MessageBox.Show("Произошла ошибка: " + ex.Message,
                    "Ошибка отправки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод вызывается из логгера, чтобы добавить строку лога в RichTextBox
        public void AppendLog(string line, bool isError)
        {
            if (isError)
            {
                richTextBoxLogs.SelectionColor = Color.Red;
            }
            else
            {
                richTextBoxLogs.SelectionColor = Color.Black;
            }
            richTextBoxLogs.AppendText(line + Environment.NewLine);
            richTextBoxLogs.ScrollToCaret();
        }
    }
}
