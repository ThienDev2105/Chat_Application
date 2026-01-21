using ChatApp.BusinessObjects;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Repositories
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        public IBaseRepository<Conversation> ConversationRepository { get; }
        public IBaseRepository<ConversationMember> ConversationMemberRepository { get; }
        public IBaseRepository<GroupActivityLog> GroupActivityLogRepository { get; }
        public IBaseRepository<User> UserRepository { get; }
        public IBaseRepository<UserBlock> UserBlockRepository { get; }
        public IBaseRepository<RefreshToken> RefreshTokenRepository { get; }

        DbContext Context { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
