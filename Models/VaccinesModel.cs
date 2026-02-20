using System.ComponentModel.DataAnnotations;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebApplication2.Models
{
    public class VaccinesModel
    {
        [Key]
        public int VaccineId { get; set; }   // PK

        [Required]
        public string VaccineName { get; set; }

        public string Description { get; set; }

        public int DosesCount { get; set; }

        public string SideEffects { get; set; }

        public int MaxDelayDays { get; set; }

        public int Age { get; set; }
        public int CurrentStock { get; set; }

        public int MinimumRequired { get; set; }

        public DateTime ExpiryDate { get; set; }
        [NotMapped]
        public string Status
        {
            get
            {
                if (CurrentStock <= MinimumRequired)
                    return "Low Stock";

                return "Adequate";
            }
        }



        // Navigation Property
        public ICollection<ChildVaccineScheduleModel>? VaccineSchedules { get; set; }
    }
} 




