using ChatApp.BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ChatApp.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _ctx;

        public UnitOfWork(
            AppDbContext ctx,
            IBaseRepository<Conversation> conversationRepo,
            IBaseRepository<ConversationMember> conversationMemberRepo,
            IBaseRepository<GroupActivityLog> groupActivityLogRepo,
            IBaseRepository<User> userRepo,
            IBaseRepository<UserBlock> userBlockRepo,
            IBaseRepository<RefreshToken> refreshTokenRepo

        )
        {
            _ctx = ctx;
            ConversationRepository = conversationRepo;
            ConversationMemberRepository = conversationMemberRepo;
            GroupActivityLogRepository = groupActivityLogRepo;
            UserRepository = userRepo;
            UserBlockRepository = userBlockRepo;
            RefreshTokenRepository = refreshTokenRepo;
        }


        public IBaseRepository<Conversation> ConversationRepository { get; }

        public IBaseRepository<ConversationMember> ConversationMemberRepository { get; }

        public IBaseRepository<GroupActivityLog> GroupActivityLogRepository { get; }

        public IBaseRepository<User> UserRepository { get; }

        public IBaseRepository<UserBlock> UserBlockRepository { get; }
        public IBaseRepository<RefreshToken> RefreshTokenRepository { get; }

        public DbContext Context => _ctx;
        public ValueTask DisposeAsync() => _ctx.DisposeAsync();

        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
        public Task CommitAsync() => _ctx.Database.CommitTransactionAsync();
        public Task RollbackAsync() => _ctx.Database.RollbackTransactionAsync();

        public Task BeginTransactionAsync() => _ctx.Database.BeginTransactionAsync();
    }
}
