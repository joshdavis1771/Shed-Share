using ShedShare.Core.Entities;
namespace ShedShare.Core.Repositories;
public interface IGroupRepository
{
Task<IReadOnlyList<Group>> GetForUserAsync(string userId);
Task<Group?> GetByIdAsync(int id);
Task<Group?> GetByInviteCodeAsync(string inviteCode);
Task<bool> InviteCodeExistsAsync(string inviteCode);
Task AddAsync(Group group);
}
