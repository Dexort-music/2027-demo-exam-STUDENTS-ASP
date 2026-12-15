using System.ComponentModel.DataAnnotations;

namespace ShoePractice.Models;

public class ProductInput
{
    [Required(ErrorMessage = "Введите название.")]
    [StringLength(150, ErrorMessage = "Название должно быть короче 151 символа.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Введите производство.")]
    [StringLength(100)]
    public string Manufacturer { get; set; } = "";

    [StringLength(1000)]
    public string Description { get; set; } = "";

    [Range(typeof(decimal), "0.01", "10000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Цена должна быть от 0.01 до 10000000.")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию.")]
    public int CategoryId { get; set; }

    public void ApplyTo(Product product)
    {
        product.Name = Name.Trim();
        product.Manufacturer = Manufacturer.Trim();
        product.Description = Description?.Trim() ?? "";
        product.Price = decimal.Round(Price, 2, MidpointRounding.AwayFromZero);
        product.CategoryId = CategoryId;
    }
}
