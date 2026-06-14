using System;
using System.ComponentModel.DataAnnotations;

namespace AppNorthwind.Web.Models;

public class TicketUpdateModel
{
    public int Id { get; set; }

    [Required, MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string Description { get; set; } = string.Empty;
    
    public DateTime? DateCompleted { get; set; }

    [Range(1, 5)]
    public int Priority { get; set; }
}
