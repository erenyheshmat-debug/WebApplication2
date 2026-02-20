using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class ChildModel
    {
        [Key]
        public int ChildId { get; set; } // PK

        [ForeignKey("Parent")]
        public string ParentId { get; set; } // FK
        public User Parent { get; set; }

        [Required] public string FirstName { get; set; }
        [Required] public string LastName { get; set; }
        public string? MotherName { get; set; }
        public DateTime Birth_date { get; set; }
        public string? Birth_place { get; set; }
        public string? Gender { get; set; }
        public string? National_id { get; set; }
        public string? Health_card_number { get; set; }
        public float? CurrentWeight { get; set; }
        public float? CurrentHeight { get; set; }

        // 👇 Navigation Property لجدول التطعيمات
        public ICollection<ChildVaccineScheduleModel> VaccineSchedules { get; set; }
        public ICollection<MeasurementsModel> Measurements { get; set; }
    }

}

