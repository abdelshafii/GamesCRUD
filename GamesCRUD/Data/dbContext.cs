using GamesCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesCRUD.Data
{
    public class dbContext : DbContext
    {
        public dbContext() { }
        public dbContext(DbContextOptions<dbContext> options) : base(options) { }

        public DbSet<Game> Games { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<GameDevice> GameDevices { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasData(new Category[]
                {
                    new Category { Id = 1, Name = "Sports" },
                    new Category { Id = 2, Name = "Action" },
                    new Category { Id = 3, Name = "Adventure" },
                    new Category { Id = 4, Name = "Racing" },
                    new Category { Id = 5, Name = "Fighting" },
                    new Category { Id = 6, Name = "Film" }
                });

            modelBuilder.Entity<Device>()
                .HasData(new Device[]
                {
                    new Device { Id = 1, Name = "Playstation", Icon= "bi bi-playstation" }, 
                    new Device { Id = 2, Name = "xBox", Icon= "bi bi-xbox" }, 
                    new Device { Id = 3, Name = "Nintendo Switch", Icon= "bi bi-nintendo-switch" }, 
                    new Device { Id = 4, Name = "PC", Icon= "bi bi-pc-display" } 
                });


            //API Fluent
            modelBuilder.Entity<GameDevice>()
                .HasKey(e => new { e.DeviceId, e.GameId });
            base.OnModelCreating(modelBuilder);
        }
    }
}
