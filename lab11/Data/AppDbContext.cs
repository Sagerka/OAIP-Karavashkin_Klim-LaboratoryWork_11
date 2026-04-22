using Microsoft.EntityFrameworkCore;
namespace lab11
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Training> Trainings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=FitnessClubDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedOnAdd();
                entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Surname).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.Email).IsUnique();
                entity.Property(c => c.Password).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Goal).HasMaxLength(200);
            });

            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Id).ValueGeneratedOnAdd();
                entity.Property(s => s.Type).IsRequired().HasMaxLength(50);
                entity.Property(s => s.Price).IsRequired().HasPrecision(18, 2);
                entity.HasOne(s => s.Client).WithMany(c => c.Subscriptions).HasForeignKey(s => s.ClientId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Training>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Id).ValueGeneratedOnAdd();
                entity.Property(t => t.Type).IsRequired().HasMaxLength(50);
                entity.Property(t => t.TrainerName).IsRequired().HasMaxLength(100);
                entity.HasOne(t => t.Client).WithMany(c => c.Trainings).HasForeignKey(t => t.ClientId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}