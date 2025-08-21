using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Domain.Models
{
    public class UserViewModel 
    {
        public long Id { get; set; }
        public string Name { get; set; }
        //public string Email { get; set; }
        public int TotalDoses { get; set; }
        public DateTime? LastVaccination { get; set; }
    }
}
