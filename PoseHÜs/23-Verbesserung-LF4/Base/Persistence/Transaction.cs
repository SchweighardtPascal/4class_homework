namespace Base.Persistence;

using System;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Microsoft.EntityFrameworkCore.Storage;

public class Transaction(IBaseUnitOfWork unitOfWork, IDbContextTransaction dbTran) : ITransaction
{
    public IBaseUnitOfWork UnitOfWork { get; } = unitOfWork;

    #region dispose

    public void Dispose()
    {
        if (InTransaction)
            // if commit is not called, rollback transaction now
            RollbackTransaction();
    }

    #endregion

    #region Transaction

    private IDbContextTransaction? _dbTran = dbTran;

    public bool InTransaction => _dbTran != null;

    private void CheckInTransaction()
    {
        if (!InTransaction) throw new ArgumentException("A transaction was not started.");
    }

    public async Task SaveChangesAsync()
    {
        CheckInTransaction();
        await UnitOfWork.SaveChangesAsync();
    }

    public async Task CommitTransactionAsync()
    {
        await SaveChangesAsync();
        await _dbTran!.CommitAsync();
        _dbTran = null;
    }

    public void RollbackTransaction()
    {
        CheckInTransaction();

        _dbTran!.Rollback();
        _dbTran = null;
    }

    #endregion
}