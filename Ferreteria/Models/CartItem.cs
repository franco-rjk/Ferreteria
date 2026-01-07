using System.ComponentModel.DataAnnotations;

namespace Ferreteria.Models;

public class CartItem
{
    [Key]
    public int ProductId { get; set; }
    required public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
};
