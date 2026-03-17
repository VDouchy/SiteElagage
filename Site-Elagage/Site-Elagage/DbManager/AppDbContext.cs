using Microsoft.EntityFrameworkCore;
using Site_Elagage.Model;


namespace Site_Elagage.DbManager
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions option) : base(option)
        {
        }
        public DbSet<ContactFormModel> Form { get; set; }

    }




}

