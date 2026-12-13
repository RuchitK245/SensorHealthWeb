using Microsoft.AspNetCore.Mvc;
using ScottPlot;
using SensorHealthWeb.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SensorHealthWeb.Controllers
{
    public class ClinicianController : Controller
    {
        // CSV file location
        private string CsvPath =>
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "de0e9b2c_20251012.csv");

        // ---------------------------
        // LOAD FRAMES (32x32)
        // ---------------------------
        public List<int[,]> LoadFrames(string csvPath)
        {
            var lines = System.IO.File.ReadAllLines(csvPath);

            int width = 32;
            int height = 32;

            int totalFrames = lines.Length / height;

            List<int[,]> frames = new();

            for (int f = 0; f < totalFrames; f++)
            {
                int[,] frame = new int[height, width];

                for (int i = 0; i < height; i++)
                {
                    var rowValues = lines[f * height + i]
                        .Split(',')
                        .Select(int.Parse)
                        .ToArray();

                    for (int j = 0; j < width; j++)
                        frame[i, j] = rowValues[j];
                }

                frames.Add(frame);
            }

            return frames;
        }

        private double[,] ConvertToDouble(int[,] input)
        {
            int h = input.GetLength(0);
            int w = input.GetLength(1);

            double[,] output = new double[h, w];

            for (int r = 0; r < h; r++)
                for (int c = 0; c < w; c++)
                    output[r, c] = input[r, c];

            return output;
        }

        private int GetPeak(int[,] frame)
        {
            int max = 0;
            foreach (int v in frame)
                if (v > max) max = v;
            return max;
        }

        private double GetArea(int[,] frame, int threshold = 10)
        {
            int count = frame.Cast<int>().Where(v => v > threshold).Count();
            return (count / 1024.0) * 100.0;
        }

        // ---------------------------
        // DASHBOARD
        // ---------------------------
        public IActionResult Dashboard()
        {
            var frames = LoadFrames(CsvPath);
            var latest = frames.Last();

            ViewBag.PeakPressure = GetPeak(latest);
            ViewBag.ContactArea = GetArea(latest).ToString("0.0");
            ViewBag.TotalFrames = frames.Count;

            ViewBag.Patients = Database.GetPatients();
            ViewBag.Feedback = Database.GetAllPatientFeedback();

            return View();
        }

        // ---------------------------
        // HEATMAP (MAIN)
        // ---------------------------
        public IActionResult Heatmap(int index = -1)
        {
            var frames = LoadFrames(CsvPath);

            if (index < 0) index = frames.Count - 1;
            if (index >= frames.Count) index = frames.Count - 1;

            int[,] frame = frames[index];
            double[,] heatmap = ConvertToDouble(frame);

            var plt = new ScottPlot.Plot();

            var hm = plt.Add.Heatmap(heatmap);
            hm.Colormap = new ScottPlot.Colormaps.Turbo();

            plt.Title($"Heatmap Frame {index}");

            byte[] img = plt.GetImageBytes(400, 400);
            return File(img, "image/png");
        }


        // ---------------------------
        // PRESSURE GRAPH
        // ---------------------------
        public IActionResult PeakPressureGraph()
        {
            var frames = LoadFrames(CsvPath);
            var peaks = frames.Select(f => GetPeak(f)).ToArray();

            var plt = new ScottPlot.Plot();
            plt.Add.Signal(peaks);
            plt.Title("Peak Pressure Over Time");

            byte[] img = plt.GetImageBytes(800, 300);
            return File(img, "image/png");
        }
    }
}
