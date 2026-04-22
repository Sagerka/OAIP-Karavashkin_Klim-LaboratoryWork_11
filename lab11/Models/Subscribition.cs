using System;

public class Subscription
{
    public int Id { get; set; }
    public string Type { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
}