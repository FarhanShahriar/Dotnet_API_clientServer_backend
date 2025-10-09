namespace Server.DTO.Orders
{
    public class UpdateOrderDTO
    {
        public ICollection<UpdateOrderItemDTO> Items { get; set; } = new List<UpdateOrderItemDTO>();
    }
}
