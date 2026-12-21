using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace DTOs
{
    public record FromOrderDTO(DateOnly Date, decimal OrderSum, int UserId, ICollection<FromOrderItemDTO> OrderItems);
    public record ToOrderDTO(int Id, DateOnly Date, decimal OrderSum, int UserId, ICollection<ToOrderItemDTO> OrderItems);
}
