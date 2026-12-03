using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Data.DTOs;

public class CreateSaleDto
{
    public Guid CustomerId { get; set; }

    [RegularExpression("^(Cash|Card)$", ErrorMessage = "Способ оплаты может быть только Cash или Card")]
    public string PaymentType { get; set; } = "Card";
}