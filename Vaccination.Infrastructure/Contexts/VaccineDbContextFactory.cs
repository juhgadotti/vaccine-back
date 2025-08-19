using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Infrastructure.Contexts
{
    public class VaccineDbContextFactory : IDesignTimeDbContextFactory<VaccineContext>
    {
        public VaccineContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<VaccineContext>();

            optionsBuilder.UseNpgsql("Host=db.cftsuujkncythpasfuia.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=testpassswordwillbechangedlater;SSL Mode=Disable;Trust Server Certificate=true");

            return new VaccineContext(optionsBuilder.Options);
        }
    }
}
