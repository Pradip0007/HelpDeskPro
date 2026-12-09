using HelpDeskPro.Domain.Common;
using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.Domain.Entities;

public class User : Entity
{
    private User() { Email = DisplayName = PasswordHash = string.Empty; }

    public User(string email, string displayName, UserRole role, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new DomainException("A valid email is required.");
        if (string.IsNullOrWhiteSpace(displayName)) throw new DomainException("Display name is required.");
        Email = email.Trim().ToLowerInvariant();
        DisplayName = displayName.Trim();
        Role = role;
        PasswordHash = passwordHash;
    }

    public string Email { get; private set; }
    public string DisplayName { get; private set; }
    public UserRole Role { get; private set; }
    public string PasswordHash { get; private set; }
}