using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Supply
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("SupplierId")]
    public Guid SupplierId { get; set; } = Guid.Empty;

    [ForeignKey("MedicineId")]
    public Guid MedicineId { get; set; } = Guid.Empty;

    public DateTime DataPostavki { get; set; } = DateTime.UtcNow; 

    public int Count { get; set; } = 0; 

    public int ZakupPrice { get; set; } = 0; 

    [JsonIgnore]
    public Supplier? Supplier { get; set; }

    [JsonIgnore]
    public Medicine? Medicine { get; set; }
}