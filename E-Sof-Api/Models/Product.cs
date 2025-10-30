using E_Sof_Api.Models.Base;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace E_Sof_Api.Models;

[Index(nameof(Name))]
public class Product : BaseEntity
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string Code { get; set; }

    public string Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public List<string> ImageUrls { get; set; }

    public List<string> Colors { get; set; }

    public List<string> Tags { get; set; }

    public List<Category> Categories { get; set; }
}
