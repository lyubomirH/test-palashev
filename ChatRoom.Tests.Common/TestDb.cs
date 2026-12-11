using System;
using System.Linq;
using ChatRoom.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Tests.Common
{
    public class TestDb
    {
        private readonly string uniqueDbName;

        public TestDb()
        {
            this.uniqueDbName = $"ChatRoom-TestDb-{Guid.NewGuid()}";
            this.SeedDatabase();
        }

        public ChatUser GuestUser { get; private set; } = null!;
        public ChatUser GuestUserTwo { get; private set; } = null!;
        public ChatUser UserMaria { get; private set; } = null!;
        public Data.ChatRoom LondonChatRoom { get; private set; } = null!;
        public Data.ChatRoom UniChatRoom { get; private set; } = null!;

        public ApplicationDbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseInMemoryDatabase(this.uniqueDbName);

            return new ApplicationDbContext(optionsBuilder.Options, false);
        }

        private void SeedDatabase()
        {
            using var dbContext = this.CreateDbContext();

            var userStore = new UserStore<ChatUser>(dbContext);
            var hasher = new PasswordHasher<ChatUser>();
            var normalizer = new UpperInvariantLookupNormalizer();
            var errors = new IdentityErrorDescriber();

            // В .NET 10 конструкторът има 9 параметъра. 
            // 8-ми е IServiceProvider, 9-ти е ILogger.
            var userManager = new UserManager<ChatUser>(
                userStore,
                null!, // IOptions<IdentityOptions>
                hasher,
                null!, // IEnumerable<IUserValidator<ChatUser>>
                null!, // IEnumerable<IPasswordValidator<ChatUser>>
                normalizer,
                errors,
                null!, // IServiceProvider
                null!  // ILogger<UserManager<ChatUser>>
            );

            // GuestUser
            this.GuestUser = new ChatUser
            {
                UserName = $"guest_{Guid.NewGuid():N}",
                Email = "guest@mail.com",
            };
            var guestResult = userManager.CreateAsync(this.GuestUser, "guest123").GetAwaiter().GetResult();
            if (!guestResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to create GuestUser: " +
                    string.Join(", ", guestResult.Errors.Select(e => e.Description)));
            }

            // GuestUserTwo
            this.GuestUserTwo = new ChatUser
            {
                UserName = $"guestTwo_{Guid.NewGuid():N}",
                Email = "guestTwo@mail.com",
            };
            var guestTwoResult = userManager.CreateAsync(this.GuestUserTwo, "guest123").GetAwaiter().GetResult();
            if (!guestTwoResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to create GuestUserTwo: " +
                    string.Join(", ", guestTwoResult.Errors.Select(e => e.Description)));
            }

            // UserMaria
            this.UserMaria = new ChatUser
            {
                UserName = $"maria_{Guid.NewGuid():N}",
                Email = "maria@mail.com",
            };
            var mariaResult = userManager.CreateAsync(this.UserMaria, "maria123").GetAwaiter().GetResult();
            if (!mariaResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to create UserMaria: " +
                    string.Join(", ", mariaResult.Errors.Select(e => e.Description)));
            }

            // Chat Rooms
            this.LondonChatRoom = new Data.ChatRoom
            {
                Id = 1,
                Name = "Our Journey to London",
                OwnerId = this.GuestUser.Id,
            };
            dbContext.ChatRooms.Add(this.LondonChatRoom);

            this.UniChatRoom = new Data.ChatRoom
            {
                Id = 2,
                Name = "Informatics University Group",
                OwnerId = this.GuestUserTwo.Id,
            };
            dbContext.ChatRooms.Add(this.UniChatRoom);

            dbContext.ChatRoomsUsers.AddRange(
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.LondonChatRoom.Id, ChatUserId = this.GuestUserTwo.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUser.Id },
                new ChatRoomUser { ChatRoomId = this.UniChatRoom.Id, ChatUserId = this.GuestUserTwo.Id }
            );

            dbContext.SaveChanges();
        }
    }
}