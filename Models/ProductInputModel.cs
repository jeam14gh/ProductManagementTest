using System.ComponentModel.DataAnnotations;

namespace ProductManagementTest.Models;

public sealed class ProductInputModel
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    [Display(Name = "Price")]
    public decimal Price { get; set; }
}
