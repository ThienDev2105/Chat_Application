using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ChatApp.BusinessObjects
{
    public class AppDbContext : DbContext
    {
        //public DbSet<BaseEntity<TKey>> BaseEntities { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationMember> ConversationMembers { get; set; }

        public DbSet<GroupActivityLog> GroupActivityLogs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserBlock> UserBlocks { get; set; }
        //public DbSet<RefreshToken> RefreshTokens { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public AppDbContext() { }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer(GetConnectionString());
        //    }
        //}

        //string GetConnectionString()
        //{
        //    IConfiguration config = new ConfigurationBuilder()
        //        .SetBasePath(Directory.GetCurrentDirectory())
        //        .AddJsonFile("appsettings.json").Build();
        //    return config["ConnectionStrings:ChatDB"]
        //        ?? throw new InvalidOperationException("Connection string not found.");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GroupActivityLog>()
                .Property(x => x.Action)
                .HasConversion<string>();

            modelBuilder.Entity<Conversation>()
                .Property(x => x.Type)
                .HasConversion<string>();

            //modelBuilder.Entity<RefreshToken>()
            //    .Property(r => r.Id)
            //    .HasDefaultValueSql("NEWID()");

            //modelBuilder.Entity<RefreshToken>()
            //    .Property(r => r.Token)
            //    .HasMaxLength(200);

            //modelBuilder.Entity<RefreshToken>()
            //    .HasIndex(r => r.Token)
            //    .IsUnique();

            // ===== SEED USER =====
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1, // từ BaseEntity<int>
                    Username = "admin",
                    Email = "admin@gmail.com",
                    PasswordHash = "123",
                    AvatarUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRbTu4diIJv94P-8WTWuUSn3zhn5oU5flJmQA&s",
                    Status = "Offline",
                    Role = (int)User.UserRole.Admin,
                    CreateAt = new DateTime(2026, 1, 1),
                    UpdateAt = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}
