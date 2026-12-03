using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Supplier
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Inn { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}