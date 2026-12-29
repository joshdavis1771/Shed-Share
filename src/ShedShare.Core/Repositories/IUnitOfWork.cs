namespace ShedShare.Core.Repositories;

public interface IUnitOfWork
{
  // Runs the work in one serializable transaction, so two people can't both
  // pass the availability check and then both save.
  Task<T> InSerializableTransactionAsync<T>(Func<Task<T>> work);
}
