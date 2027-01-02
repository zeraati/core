using Common.Extension;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Common.Entity;

public class ModifiedAtInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken)
    {
        UpdateModifiedAt(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private static void UpdateModifiedAt(DbContext? context)
    {
        if (context == null) return;

        var now = DateTime.IranNow;
        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                entry.Property(x => x.ModifiedAt).CurrentValue = now;
        }
    }
}
