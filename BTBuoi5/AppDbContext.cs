using Microsoft.EntityFrameworkCore;

namespace BTBuoi5
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;" +
                "Database=QuanLySinhVienCRUD;" +
                "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
