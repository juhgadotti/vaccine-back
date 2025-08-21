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

            optionsBuilder.UseNpgsql("");

            return new VaccineContext(optionsBuilder.Options);
        }
    }
}
