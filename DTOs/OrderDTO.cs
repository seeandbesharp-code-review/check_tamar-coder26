using System;
using System.Collections.Generic;
using System.Text;
namespace DTOs
{
        public record OrderRequestDTO(int Id, int UserId, DateTime? Date, int? Sum, ICollection<OrderItemRequestDTO> OrderItems);
        public record OrderResponseDTO(DateTime? Date,int? Sum, ICollection<OrderItemResponseDTO> OrderItems);
}

