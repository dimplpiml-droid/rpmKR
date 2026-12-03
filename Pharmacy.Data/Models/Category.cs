using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Category
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
}