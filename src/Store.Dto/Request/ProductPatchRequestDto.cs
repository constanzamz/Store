namespace Store.Dto.Request;

public class ProductPatchRequestDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }

    
}