using Microsoft.AspNetCore.Mvc;
using Store.Dto.Request;
using Store.Services;
namespace Store.Api.Controllers;

[ApiController]
[Route("api/[controller]")]


public class ProductsController : ControllerBase
{
    private readonly ProductService service;
    public ProductsController(ProductService service)
    {
        this.service = service;
    }




    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await service.GetAll();

        if (response.Data != null)
        {            
            return Ok(response);
        }
        return NotFound("No hay productos disponibles");

    }

    [HttpGet("{id:int}")]

    public async Task<IActionResult> GetById(int id)
    {
        var response = await service.GetById(id);

        if (response.Data != null)
        {
            return Ok(response);
        }
        return NotFound("El producto no se encuentra disponible");
    }

    [HttpPost]

    public async Task<IActionResult> Add(ProductRequestDto product)
    {
        var response = await service.Add(product);

        return response.Success ? Ok(response) : BadRequest(response);

    }


    [HttpPut]

    public async Task<IActionResult> Update(ProductRequestDto product)
    {
        var response = await service.Update(product);
        return response.Success ? Ok(response) : BadRequest(response);

    }

    [HttpPatch]

    public async Task<IActionResult> Patch(string SKU, ProductPatchRequestDto request)
    {
        var response = await service.Patch(SKU, request);
        return response.Success ? Ok(response) : BadRequest(response);

    }

    [HttpDelete]

    public async Task<IActionResult> Delete (string SKU)
    {
        var response = await service.Delete(SKU);
        return response.Success ? Ok(response) : NotFound(response);
    }

}

