using System;
using System.Collections.Generic;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Goal { get; set; } = null!;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
}