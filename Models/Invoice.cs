using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("Invoice")]
public class Invoice
{
    [Column("InvoiceId")]
    public Guid Id { get; set; }

    public string UserId { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateTime InvoiceDate { get; set; }

    public short StatusId { get; set; }

    [NotMapped]
    public decimal Amount{ get; set; }
    
    public Status? Status { get; set; }
    public IEnumerable<InvoiceDetails>? InvoiceDetails { get; set; }


}