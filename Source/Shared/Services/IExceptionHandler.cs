namespace SchoolOS.Shared.Services;

public interface IExceptionHandler : IService
{
    void Handle(Exception exception, string operation);
}
