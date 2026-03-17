using Site_Elagage.DbManager;
using Site_Elagage.Interfaces;
using Site_Elagage.Model;

namespace Site_Elagage.Repository
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveFormAsync(ContactFormModel model)
        {
            _context.Form.Add(model);
            await _context.SaveChangesAsync();

        }
    }
}
