namespace oocak_aspnet.DTOs;

public class CreateUserDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
}

public class UpdateNameDto
{
    public string NewName { get; set; } = string.Empty;
}

public class UpdateRoleDto
{
    public string NewRole { get; set; } = string.Empty;
}