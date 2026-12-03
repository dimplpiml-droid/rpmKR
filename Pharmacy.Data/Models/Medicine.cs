using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Medicine
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("CategoryId")]
    public Guid CategoryId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Veshchestvo { get; set; } = string.Empty;

    public int Price { get; set; } = 0;

    public int Ostatok { get; set; } = 0;

    public bool PoReceptu { get; set; } = false; 

    [JsonIgnore]
    public Category? Category { get; set; }

    [JsonIgnore]
    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    [JsonIgnore]
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    [JsonIgnore]
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}