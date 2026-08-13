using System.ComponentModel.DataAnnotations;

namespace AppNorthwind.Web.Models;

public class TicketInsertModel
{
    [Required, MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(3)]
    public string Description { get; set; } = string.Empty;

    [Range(1,5)]
    public int Priority { get; set; } = 5;
}