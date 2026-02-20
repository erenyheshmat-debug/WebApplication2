using System.ComponentModel.DataAnnotations;
namespace WebApplication2.Models
{
    public class MeasurementsModel
    {
        [Key]
        public int MeasurementId { get; set; } // PK

        public int ChildId { get; set; } // FK
        public ChildModel Child { get; set; }

        public DateTime Date { get; set; }

        public decimal Weight { get; set; }
        public decimal Height { get; set; }
    }

}
