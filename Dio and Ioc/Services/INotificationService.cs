namespace Dio_and_Ioc.Services
{
    public interface INotificationService
    {
        string ServiceName { get; }

        void Send(string message);
    }
}
