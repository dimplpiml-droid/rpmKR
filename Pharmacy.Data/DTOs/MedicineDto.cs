namespace Pharmacy.Data.DTOs;

public class MedicineDto
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Veshchestvo { get; set; } = string.Empty;

    public int Price { get; set; }

    public int Ostatok { get; set; }

    public bool PoReceptu { get; set; }
}

public class CreateMedicineDto
{
    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Veshchestvo { get; set; } = string.Empty;

    public int Price { get; set; }

    public int Ostatok { get; set; }

    public bool PoReceptu { get; set; }
}