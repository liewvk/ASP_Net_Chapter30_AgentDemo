using System.ComponentModel.DataAnnotations;

namespace AgentDemo.Models;

public class AgentInput
{
    [Required(ErrorMessage = "Enter a question.")]
    [StringLength(1000)]
    public string Question { get; set; } = "";
}

public class AgentPage : AgentInput
{
    public string? Answer { get; set; }
    public string? Evidence { get; set; }
}

public record ProductInfo(
    string Name, string Category,
    decimal PriceRM, int Stock);

public record AgentResult(string Answer, string Evidence);

