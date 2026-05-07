namespace Dio_and_Ioc.Logging
{
    public class FileLogger : ILogger
    {
        private string _logFilePath;
        private MainForm _form;

        public FileLogger()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            _logFilePath = Path.Combine(folder, "app.log");
        }

        // Форма передаёт сама себя сюда после создания, чтобы логгер мог писать в RichTextBox
        public void SetForm(MainForm form)
        {
            _form = form;
        }

        public void LogInfo(string message)
        {
            Write("INFO", message, false);
        }

        public void LogError(string message)
        {
            Write("ERROR", message, true);
        }

        private void Write(string level, string message, bool isError)
        {
            string line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] [" + level + "] " + message;

            try
            {
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
            catch
            {
                // если не получилось записать в файл — просто пропускаем
            }

            if (_form != null)
            {
                _form.AppendLog(line, isError);
            }
        }
    }
}
