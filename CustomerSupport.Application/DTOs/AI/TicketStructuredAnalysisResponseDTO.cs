using CustomerSupport.Domain.Enums;
namespace CustomerSupport.Application.DTOs.AI
{
    public sealed class TicketStructuredAnalysisResponseDTO
    {
        public int TicketId { get; set; }
        public TicketAnalysisDTO Analysis { get; set; } = null!;
        public int? SuggestedCategoryId { get; set; }
        public TicketPriorityType? SuggestedPriorityId { get; set; }
        public string Provider { get; set; } = string.Empty; // NEW
        public string Model { get; set; } = string.Empty;
        public string ResponseId { get; set; } = string.Empty;
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}