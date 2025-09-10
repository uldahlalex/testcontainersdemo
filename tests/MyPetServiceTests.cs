using System.ComponentModel.DataAnnotations;
using MyEntityFrameworkScaffoldingDemo;

namespace tests;

public class MyPetServiceTests(IPetshopService service, MyDbContext ctx)
{
    [Fact]
    public void CreatePet_ShouldThrowException_WhenDataValidationIsViolated()
    {
        Assert.ThrowsAny<ValidationException>(() => service.CreateSeller(new CreateSellerDto()
        {
            Description = "",
            Name = ""
        }));
    }
    
    //Happy path
    [Fact]
    public void CreatePet_ShouldInsertPet_WhenNoDataViolationsOccur()
    {
        Assert.Equal(0,ctx.Sellers.Count());
        //Arrange
        var dto = new CreateSellerDto()
        {
            Description = "Bobby who likes cats",
            Name = "Bobby"
        };
        
        //Act
        var responseDto = service.CreateSeller(
            dto
        );
        
        //Assert
        Assert.Equal(1,ctx.Sellers.Count());
        Assert.True(responseDto.Id.Length > 10);
    }
}