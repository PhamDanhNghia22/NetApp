using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("InvoiceDetails")]
public class InvoiceDetails
{
    public int Id { get; set; }
    public Guid InvoiceId { get; set; }

    public string ProductName { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;

    public short Quantity { get; set; }
    public decimal Price { get; set; }

    public Invoice? Invoice { get; set; }

}