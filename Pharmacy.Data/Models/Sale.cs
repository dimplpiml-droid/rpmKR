using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Sale
{
    [Key]
    public Guid Id { get; set; }

    [ForeignKey("CustomerId")]
    public Guid CustomerId { get; set; } = Guid.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public int TotalPrice { get; set; } = 0;

    public string PaymentType { get; set; } = string.Empty;

    [JsonIgnore]
    public Customer? Customer { get; set; }

    [JsonIgnore]
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}