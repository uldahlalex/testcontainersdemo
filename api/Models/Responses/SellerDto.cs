namespace MyEntityFrameworkScaffoldingDemo;

public class SellerDto
{
    public SellerDto(Seller s)
    {
        Id = s.Id;
        Name = s.Name;
        Description = s.Description;
        Pets = s.Pets.Select(s => new PetDto(s)).ToList();
    }
    
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<PetDto> Pets { get; set; } = new List<PetDto>();
}