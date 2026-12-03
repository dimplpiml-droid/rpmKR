using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Prescription
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("CustomerId")]
    public Guid CustomerId { get; set; } = Guid.Empty;

    [ForeignKey("MedicineId")]
    public Guid MedicineId { get; set; } = Guid.Empty;

    public string DoctorName { get; set; } = string.Empty;

    public DateTime DataVidachi { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public Customer? Customer { get; set; }

    [JsonIgnore]
    public Medicine? Medicine { get; set; }
}