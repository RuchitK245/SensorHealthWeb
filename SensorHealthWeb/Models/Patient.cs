namespace SensorHealthWeb.Models
{
    public class Patient
    {
        public int Id { get; set; }

        // Username shown in dropdown (or could be replaced with email)
        public string Name { get; set; } = string.Empty;

        // Email saved for filtering and feedback linking
        public string Email { get; set; } = string.Empty;
    }
}
