using E_Sof_Api.Models.Base;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace E_Sof_Api.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category : BaseEntity
{
    [Required]
    public string Name { get; set; }
}