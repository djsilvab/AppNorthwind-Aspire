using System;

namespace AppNorthwind.ApiService;

public class TicketModel
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? DateCompleted { get; set; }
    public int Priority { get; set; }
}
