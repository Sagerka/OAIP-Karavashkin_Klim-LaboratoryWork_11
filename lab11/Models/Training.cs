using System;

public class Training
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = null!; 
    public string TrainerName { get; set; } = null!; 

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
}