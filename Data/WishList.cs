using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSE325_Sevens.Data;

[Table("Wishlist")]
public class Wishlist
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    public int Priority { get; set; }

    public string Item { get; set; } = string.Empty;

    public bool IsReserved { get; set; } = false;

    public string ListName { get; set; } = string.Empty;
}
