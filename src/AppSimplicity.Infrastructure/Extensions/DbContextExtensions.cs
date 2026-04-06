using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Extensions
{
    public static class DbContextExtensions
    {
        /// <summary>
        /// Clears all tracked entities
        /// </summary>
        /// <param name="db"></param>
        public static void Rollback(this DbContext db)
        {
            foreach (var entry in db.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified; //Revert changes made to deleted entity.
                        entry.State = EntityState.Unchanged;
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                }
            }
        }
    }
}