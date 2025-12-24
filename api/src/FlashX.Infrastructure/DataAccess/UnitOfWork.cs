using FlashX.Core.Services;

namespace FlashX.Infrastructure.DataAccess;

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }

    public async Task<int> Save()
    {
        int affectedRows = await _context.SaveChangesAsync();
        return affectedRows;
    }
}
