namespace Domain.Entities;

public class TransactionTag
{
    public Guid TransactionId { get; set; }
    public Guid TagId { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public Transaction Transaction { get; set; } = null!;
    public Tag Tag { get; set; } = null!;

    public static TransactionTag Create(Guid transactionId, Guid tagId)
    {
        return new TransactionTag
        {
            TransactionId = transactionId,
            TagId = tagId,
            CreatedAt = DateTime.UtcNow
        };
    }
}