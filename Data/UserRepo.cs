using Dapper;
using System.Data;
using CcmApp.Models;

public class UserRepo
{
  private readonly IDbConnection _db;
  public UserRepo(IDbConnection db) => _db = db;

  public Task<User?> ByEmail(string email) =>
    _db.QuerySingleOrDefaultAsync<User>(
      "SELECT UserId, Email, PasswordHash, FullName, Role, IsActive FROM Users WHERE Email=@email",
      new { email });

  public Task<int> Create(string email, string password, string fullName, string role)
  {
    var hash = BCrypt.Net.BCrypt.HashPassword(password);
    return _db.ExecuteScalarAsync<int>(@"
      INSERT INTO Users (Email, PasswordHash, FullName, Role)
      VALUES (@email, @hash, @fullName, @role);
      SELECT CAST(SCOPE_IDENTITY() as int);",
      new { email, hash, fullName, role });
  }
}
