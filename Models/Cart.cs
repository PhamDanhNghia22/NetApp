using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("Cart")]
public class Cart
{
    [Column("CartId")]
    public int Id { get; set; }
    [Column("CartCode")]
    public string? CartCode { get; set; }
    
    [Column("UserId")]
    public string? UserId { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }
    public short Quantity { get; set; }

    
    public Product? product{ get; set; }
}