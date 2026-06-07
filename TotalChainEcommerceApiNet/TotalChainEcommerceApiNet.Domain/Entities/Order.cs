namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Order
{
    public int IdOrder { get; set; }
    public DateTime OrderDate { get; set; }
    public string PaymentMethod { get; set; } = null!;
    public decimal Total { get; set; }
    public string UserEmail { get; set; } = null!;
    public User User { get; set; } = null!;
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public DateTime? PaidAt { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
