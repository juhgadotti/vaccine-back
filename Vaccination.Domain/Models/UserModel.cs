using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Models
{
    public class UserModel
    {
        public long Id { get; set; }
        public string Name { get; set; }     
        public List<VaccinationModel> Vaccinations { get; set; } = new List<VaccinationModel>();
    }
}
