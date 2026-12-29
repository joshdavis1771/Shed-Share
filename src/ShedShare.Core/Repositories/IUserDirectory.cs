namespace ShedShare.Core.Repositories;

// Core never sees AppUser; it only needs names to show
public interface IUserDirectory
{
  Task<IReadOnlyDictionary<string, string>> GetDisplayNamesAsync(IEnumerable<string> userIds);
}
