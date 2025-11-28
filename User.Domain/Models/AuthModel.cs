namespace User.Domain.Models
{
    public class AuthModel
    {
        public int UserID { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public string? EmailAddr { get; set; }
        public int? IsLoggedIn { get; set; }
        public DateTime? LastLogin { get; set; }
        public int? Disabled { get; set; }
        public bool? IsLocked { get; set; }
        public int? ProviderID { get; set; }
        public string? CellNum { get; set; }
        public string? Roles { get; set; }
        public int? WorkStatus { get; set; }
        public string? Token { get; set; }
        public string? Homepage { get; set; }
        public bool IsAdmin { get; set; }
        public string? Jti { get; set; }
        public DateTime? TokenExpiry { get; set; }
        public int SessionTimeout { get; set; }
    }
}
