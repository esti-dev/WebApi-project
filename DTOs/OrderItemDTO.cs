using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record FromOrderItemDTO(int ProductId, int Quantity);
    public record ToOrderItemDTO(string ProductName, int Quantity, decimal Price);
}
