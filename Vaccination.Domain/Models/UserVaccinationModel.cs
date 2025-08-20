using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Models
{
    public class UserVaccinationModel
    {
        public string Name { get; set; }
        public long VaccineId { get; set; }
        public int TotalDoses { get; set; }
        public List<VaccinationModel> Doses { get; set; } = new List<VaccinationModel>();
    }
}
