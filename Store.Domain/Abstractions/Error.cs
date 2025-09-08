namespace Store.Domain.Abstractions;

public record Error(string Code, string Message)
{
	public static Error None = new("Error.None", string.Empty);

	public static Error NullValue = new("Error.NullValue", $"A null value was provided where it is not allowed.");

	public static Error NotFound = new("Error.NotFound", "The requested entity was not found.");
}
