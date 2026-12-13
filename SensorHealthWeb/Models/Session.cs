namespace SensorHealthWeb.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int PatientId { get; set; }

        // Your DB values:
        public double HeartRate { get; set; }
        public double PeakPressure { get; set; }
        public double ContactArea { get; set; }
        public int FrameCount { get; set; }

        // UploadedAt = text in DB, MUST be nullable
        public string? UploadedAt { get; set; } = string.Empty;
    }
}
