using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace DTOs
{
    public record FromOrderDTO(DateOnly Date, decimal OrderSum, int UserId, Collection<FromOrderItemDTO> OrderItems);
    public record ToOrderDTO(int Id, DateOnly Date, decimal OrderSum, int UserId, Collection<ToOrderItemDTO> OrderItems);
}
