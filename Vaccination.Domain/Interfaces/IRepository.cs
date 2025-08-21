using Microsoft.EntityFrameworkCore;

namespace Vaccination.Domain.Interfaces
{
    public interface IRepository
    {
        public DbSet<T> Query<T>() where T : class;
        public Task Save<T>(T item) where T : class;
        public Task Update<T>(T item) where T : class;
        public Task Delete<T>(T item) where T : class;
        public Task SaveChangesAsync();
    }
}
