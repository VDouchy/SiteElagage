
using Site_Elagage.Model;

namespace Site_Elagage.Interfaces
{
    public interface IContactRepository
    {
        Task SaveFormAsync(ContactFormModel model);
    }
}
