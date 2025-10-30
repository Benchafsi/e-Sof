namespace E_Sof_Api.Models.Base;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string CreatedBy { get; set; } = "System";

    public DateTime UpdatedAt { get; set; }

    public string UpdatedBy { get; set; } = "System";
}
