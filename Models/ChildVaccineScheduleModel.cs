using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public enum VaccineStatus
    {
        NotTaken = 0,
        Taken = 1
    }
    public class ChildVaccineScheduleModel
    {
        
            [Key]
            public int ScheduleId { get; set; }

            // FK → Child
            public int ChildId { get; set; }
            public ChildModel Child { get; set; }

            // FK → Vaccine
            public int VaccineId { get; set; }
            [Required]
            public VaccinesModel Vaccine { get; set; }

            public int DoseNumber { get; set; }

            public DateTime DueDate { get; set; }

            public VaccineStatus Status { get; set; } // Taken / NotTaken

            public int? TakenByHealthUnitId { get; set; }
            public HealthUnitModel HealthUnit { get; set; }
        }
 }

