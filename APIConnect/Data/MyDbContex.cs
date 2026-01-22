using APIConnect.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIConnect.Data
{
    public class MyDbContex : DbContext
    {
        public MyDbContex(DbContextOptions<MyDbContex>options):base(options) {}
        public DbSet<User> users { get; set; }
    }
}
