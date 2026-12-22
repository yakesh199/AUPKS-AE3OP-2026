using System.ComponentModel.DataAnnotations;

namespace Frontend.Web.Models;

public class Product
{
    public int ProductID { get; set; }

    [Required]
    [Display(Name = "Product name")]
    public string ProductName { get; set; } = "";

    [Required]
    public string Category { get; set; } = "";

    [Display(Name = "Unit price")]
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Units in stock")]
    [Range(0, int.MaxValue)]
    public int UnitsInStock { get; set; }

    public bool Discontinued { get; set; }
}
