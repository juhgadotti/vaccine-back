using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Entities
{
    public class VaccinationDTO : DTOBase
    {
        public long VaccineId { get; set; }
        public long UserId { get; set; }
        public int Dose { get; set; }
        public DateTime DateApplied { get; set; }

        public UserDTO User { get; set; }
        public VaccineDTO Vaccine { get; set; }

    }
}
