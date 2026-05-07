using Dio_and_Ioc.Logging;
using Dio_and_Ioc.Services;
using Microsoft.Extensions.DependencyInjection;


namespace Dio_and_Ioc
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Настраиваем IoC-контейнер
            ServiceCollection services = new ServiceCollection();

            // Регистрируем логгер. Singleton — значит, на всё приложение один экземпляр.
            services.AddSingleton<FileLogger>();
            services.AddSingleton<ILogger, FileLogger>();

            // Регистрируем сервисы уведомлений
            services.AddSingleton<EmailService>();
            services.AddSingleton<SmsService>();
            services.AddSingleton<PushNotificationService>();

            // Регистрируем список сервисов, который получит форма.
            
            List<INotificationService> notificationList = new List<INotificationService>();
            services.AddSingleton<List<INotificationService>>(notificationList);

            services.AddSingleton<MainForm>();

            ServiceProvider provider = services.BuildServiceProvider();

            // Заполняем список сервисов уже после построения контейнера
            notificationList.Add(provider.GetRequiredService<EmailService>());
            notificationList.Add(provider.GetRequiredService<SmsService>());
            notificationList.Add(provider.GetRequiredService<PushNotificationService>());

            MainForm mainForm = provider.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }
    }
}