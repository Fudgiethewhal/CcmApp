namespace CcmApp.Models;

public record User(
    int UserId,
    string Email,
    string PasswordHash,
    string FullName,
    string Role,
    bool IsActive
);
