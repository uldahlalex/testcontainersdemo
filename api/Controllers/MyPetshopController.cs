using Microsoft.AspNetCore.Mvc;
using MyEntityFrameworkScaffoldingDemo;


public class MyPetshopController(IPetshopService service) : ControllerBase
{

    [HttpPost(nameof(CreateSeller))]
    public SellerDto CreateSeller([FromBody]CreateSellerDto dto)
    {
        var result = service.CreateSeller(dto);
        return result;
    }
    
    
    
}