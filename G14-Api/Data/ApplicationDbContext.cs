using G14_Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace G14_Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ProductModel> Products { get; set; }
    }
}
