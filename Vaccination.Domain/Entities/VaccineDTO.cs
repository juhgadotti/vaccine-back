namespace Vaccination.Domain.Entities
{
    public class VaccineDTO : DTOBase
    {
        public string Name { get; set; }
        public int Doses { get; set; }
    }
}
