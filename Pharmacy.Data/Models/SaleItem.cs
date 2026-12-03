using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class SaleItem
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("SaleId")]
    public Guid SaleId { get; set; } = Guid.Empty;

    [ForeignKey("MedicineId")]
    public Guid MedicineId { get; set; } = Guid.Empty;

    public int Count { get; set; } = 1;

    public int Price { get; set; } = 0;

    [JsonIgnore]
    public Sale? Sale { get; set; }

    [JsonIgnore]
    public Medicine? Medicine { get; set; }
}