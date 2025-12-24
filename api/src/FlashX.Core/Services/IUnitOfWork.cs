namespace FlashX.Core.Services;

public interface IUnitOfWork
{
    Task<int> Save();
}
