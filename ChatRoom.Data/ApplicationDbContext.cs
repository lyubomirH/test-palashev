using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ChatUser>
    {
        private bool seedDb = true;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, bool seedDb = true)
            : base(options)
        {
            this.seedDb = seedDb;
            // ПРЕМАХНИ this.Database.EnsureCreated(); 
            // Това пречи на тестовете с InMemory и на миграциите.
        }

        public DbSet<ChatRoom> ChatRooms { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<ChatRoomUser> ChatRoomsUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Коригиран ключ за Many-to-Many таблицата
            builder.Entity<ChatRoomUser>()
                .HasKey(cu => new { cu.ChatRoomId, cu.ChatUserId });

            builder
                .Entity<ChatRoom>()
                .HasOne(r => r.Owner)
                .WithMany(u => u.IsOwnerOf)
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Message>()
                .HasOne(t => t.ChatRoom)
                .WithMany(b => b.Messages)
                .HasForeignKey(t => t.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            if (seedDb)
            {
                ChatRoomSeed.SeedDatabase(builder);
            }

            base.OnModelCreating(builder);
        }
    }
}