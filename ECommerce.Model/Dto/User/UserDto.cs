namespace ECommerce.Model.Dto;

public record UserDto
{
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? UserName { get; set; }
    public IEnumerable<string>? Roles { get; set; }
}
