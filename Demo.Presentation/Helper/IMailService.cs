using Demo.Presentation.Utilities;

namespace Demo.Presentation.Helper
{
    public interface IMailService
    {
        Task Send(Email email);
    }
}
