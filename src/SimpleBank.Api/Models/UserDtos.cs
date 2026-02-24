namespace SimpleBank.Api.Models;

public record CreateUserRequest(string Username, string Password);

public record UserResponse(long Id, string Username, DateTimeOffset CreatedAt);

public record CreateUserResponse(long Id, string Username, DateTimeOffset CreatedAt, long AccountId, string CardNumber);
