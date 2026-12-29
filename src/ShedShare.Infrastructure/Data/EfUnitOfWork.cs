using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data;

public class EfUnitOfWork(ShedShareDbContext db) : IUnitOfWork
{
  private const int DeadlockErrorNumber = 1205;

  public async Task<T> InSerializableTransactionAsync<T>(Func<Task<T>> work)
  {
    // The execution strategy lets EF retry the whole block if retries are turned on (Stage 8)
    var strategy = db.Database.CreateExecutionStrategy();

    try
    {
      return await strategy.ExecuteAsync(async () =>
      {
        db.ChangeTracker.Clear(); // each attempt starts clean

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var result = await work();
        await transaction.CommitAsync();
        return result;
      });
    }
    catch (Exception ex) when (IsDeadlock(ex))
    {
      // Two people raced for the same days. SQL Server picked one as the loser.
      throw ShedShareException.Conflict("Someone else booked those days at the same moment. Please pick again.");
    }
  }
  // EF wraps the SqlException, sometimes more than once, so look all the way down
  private static bool IsDeadlock(Exception? ex)
  {
    for (; ex is not null; ex = ex.InnerException)
    {
      if (ex is SqlException { Number: DeadlockErrorNumber }) return true;
    }
    return false;
  }
}
