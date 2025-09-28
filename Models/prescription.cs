using System.ComponentModel.DataAnnotations;

namespace PrescriptionList.Models
{
    public class Prescription
    {
        // EF Core will configure the database to generate this value
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Please enter a name.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a Status.")]
        [RegularExpression("New|Filled|Pending", ErrorMessage = "Status must be New, Filled, or Pending.")]
        public string FillStatus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a Cost.")]
        [Range(0.01, float.MaxValue, ErrorMessage = "Cost must be greater than 0.")]
        public float Cost { get; set; }

        [Required(ErrorMessage = "Please enter the request time.")]
        public DateTime RequestTime { get; set; }= DateTime.Now;

    }
}
