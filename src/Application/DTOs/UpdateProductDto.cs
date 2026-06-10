using System.Collections.Generic;

namespace Application.DTOs;

public class UpdateProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public List<UpdateItemDto> Items { get; set; } = new List<UpdateItemDto>();
}

public class UpdateItemDto
{
    public int? Id { get; set; } // Null if it is a new item
    public int Quantity { get; set; }
}
