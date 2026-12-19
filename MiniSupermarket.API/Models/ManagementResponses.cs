namespace MiniSupermarket.API.Models;

public sealed record UserView(int UserId, string Username, string FullName, string Role, bool IsActive);
