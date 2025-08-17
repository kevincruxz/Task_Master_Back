namespace TaskManager.Data.DTOs
{
    public class UserResponseDTO
    {
        public required string Message { get; set; }
        public bool Success { get; set; }
        public string? Token { get; set; }
        public UserDTO? User { get; set; }
    }

    public class UserDTO
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
    }
}
