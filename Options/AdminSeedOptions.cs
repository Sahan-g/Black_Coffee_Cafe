namespace Black_Coffee_Cafe.Options
{
    public class AdminSeedOptions
    {
        public const string SectionName = "AdminSeed";

        public string Email { get; set; } = "admin@admin.com";
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = "Admin";
        public string LastName { get; set; } = "Admin";
    }
}
