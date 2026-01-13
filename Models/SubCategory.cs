using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("SubCategory")]
public class SubCategory
{
    [Column("SubCategoryId")]
    public int Id { get; set; }

    [Column("CategoryId")]
    public short CategoryId { get; set; }
    
    [Column("SubCategoryName")]
    public string Name { get; set; } = null!;



    public Category? Category { get; set; }

    public List<Product>? Products { get; set; }

}