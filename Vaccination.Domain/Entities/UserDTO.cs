using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Entities
{
    public class UserDTO : DTOBase
    {
        public string Name { get; set; }

        public List<VaccinationDTO> Vaccinations { get; set; } = new List<VaccinationDTO>();
    }
}