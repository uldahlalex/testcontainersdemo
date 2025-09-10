using System.ComponentModel.DataAnnotations;

namespace MyEntityFrameworkScaffoldingDemo;

public class PetshopService(MyDbContext ctx) : IPetshopService
{
    public SellerDto CreateSeller(CreateSellerDto dto)
    {
        //step 1: validate data
        Validator.ValidateObject(dto, new ValidationContext(dto), true);
        var doesAnyoneHaveSameNameAsRequestDtoName =
            ctx.Sellers.Any(s => s.Name.ToLower()
                .Equals(dto.Name.ToLower()));
        if(doesAnyoneHaveSameNameAsRequestDtoName)
            throw new ValidationException("Someone already has that name!");
        
        //step 2: map to entity
        var seller = new Seller()
        {
            Description = dto.Description,
            Name = dto.Name,
            Id = Guid.NewGuid().ToString()
        };
        //step 3: Perform query / command
        ctx.Sellers.Add(seller);
        ctx.SaveChanges();
        
        //Map back to response DTO
        return new SellerDto(seller);
    }
}