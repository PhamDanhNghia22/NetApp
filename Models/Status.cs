using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("Status")]
public class Status
{
    [Column("StatusId")]
    public short Id { get; set; }
    public string? StatusName { get; set; }
}