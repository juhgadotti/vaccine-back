using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Vaccination.Domain.Entities;
using Vaccination.Domain.Interfaces;
using Vaccination.Infrastructure.Contexts;

namespace Vaccination.Infrastructure
{
    public class Repository(VaccineContext context) : IRepository
    {
        public DbSet<T> Query<T>() where T : class 
        {
            return context.Set<T>();
        }

        public async Task Save<T>(T item) where T : class 
        {
            context.Set<T>().Add(item);
            await SaveChangesAsync();
        }        

        public async Task Update<T>(T item) where T : class
        {
            context.Set<T>().Update(item);
            await SaveChangesAsync();
        }

        public async Task Delete<T>(T item) where T : class
        {
            context.Set<T>().Remove(item);
            await SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
