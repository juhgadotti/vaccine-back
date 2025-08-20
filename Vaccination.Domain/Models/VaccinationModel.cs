using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Models
{
    public class VaccinationModel
    {
        public long Id { get; set; }
        public long VaccineId { get; set; }
        public int Dose { get; set; }
        public DateTime DateApplied { get; set; }
        public VaccineModel Vaccine { get; set; }
    }
}
