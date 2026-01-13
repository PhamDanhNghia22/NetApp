
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("Product")]
public class Product
{
    [Column("ProductId")]
    public int Id { get; set; }

    [Column("ProductName")]
    public string Name { get; set; } = null!;

    [Column("ProductImage")]
    public string? ImageUrl { get; set; }
    
    public decimal Price { get; set; }

    public int Quantity { get; set; }
    [Column("SubCategoryId")]
    public int subCategoryId { get; set; }
    
    public string Description { get; set; } = null!;
   
    
    
    public SubCategory? SubCategory { get; set; }
}