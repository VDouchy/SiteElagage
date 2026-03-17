using Site_Elagage.Model;

namespace Site_Elagage.Interfaces
{
    public interface IEmailService
    {
        Task SendContactEmailAsync(ContactFormModel model);
    }
}
