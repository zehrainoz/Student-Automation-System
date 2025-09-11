namespace StudentAutomationSystem.Api.Dtos
{
    public class RegisterRequest
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;  
        public string? Branch { get; set; }             
        public string? StudentNumber { get; set; }      
    }
}