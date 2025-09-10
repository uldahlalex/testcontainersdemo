using System.ComponentModel.DataAnnotations;

public record CreateSellerDto()
{
    [MinLength(2)]
    [Required]
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

}