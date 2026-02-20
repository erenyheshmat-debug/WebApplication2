using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class HealthUnitModel
    {
        [Key]
        public int HealthUnitId { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public string UnitName { get; set; }
        public string Governorate { get; set; }
        public string District {  get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string EmailAddress { get; set; }
        public string PasswordHash { get; set; }

        public ICollection<ChildVaccineScheduleModel> VaccineSchedules { get; set; }
    }

}
