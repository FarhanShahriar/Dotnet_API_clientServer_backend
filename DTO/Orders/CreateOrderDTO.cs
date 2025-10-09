namespace Server.DTO.Orders
{
    public class CreateOrderDTO
    {
        public ICollection<CreateOrderItemDTO> Items { get; set; } = new List<CreateOrderItemDTO>();
    }
}
