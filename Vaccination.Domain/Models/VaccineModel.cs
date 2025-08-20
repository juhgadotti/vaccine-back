using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Models
{
    public class VaccineModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Doses { get; set; }
    }
}
