namespace Ordering.Domain.Models;

public class ContactSubmission
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTime SubmittedAt { get; private set; }

    private ContactSubmission() { } // Required for EF Core

    public ContactSubmission(string name, string email, string message)
    {
        this.Id = Guid.NewGuid();
        this.Name = name;
        this.Email = email;
        this.Message = message;
        this.SubmittedAt = DateTime.UtcNow;
    }
}