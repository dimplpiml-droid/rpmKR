using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Pharmacy.Data.Models;

public class Customer
{
    [Key]
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool HasDiscountCard { get; set; } = false;
    
    [JsonIgnore]
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    [JsonIgnore]
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}