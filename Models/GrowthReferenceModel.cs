using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class GrowthReferenceModel
    {
        [Key]
        public int GrowthId { get; set; }   // PK
        public string Gender { get; set; }

        // العمر بالأيام
        public int AgePerDays { get; set; }

        // الوزن والطول الطبيعيين
        public float StandardWeight { get; set; }
        public float StandardHeight { get; set; }
    }
}
