using Microsoft.AspNetCore.Mvc;
using ScottPlot;
using ScottPlot.Plottables;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SensorHealthWeb.Controllers
{
    public class PatientController : Controller
    {
        private string CsvPath =>
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "de0e9b2c_20251012.csv");

        // ----------------------------------------------------
        // LOAD FRAMES (32x32 matrices)
        // ----------------------------------------------------
        public List<int[,]> LoadFrames()
        {
            var lines = System.IO.File.ReadAllLines(CsvPath);
            int width = 32, height = 32;

            int totalFrames = lines.Length / height;
            List<int[,]> frames = new();

            for (int f = 0; f < totalFrames; f++)
            {
                int[,] frame = new int[height, width];

                for (int i = 0; i < height; i++)
                {
                    var row = lines[f * height + i].Split(',').Select(int.Parse).ToArray();

                    for (int j = 0; j < width; j++)
                        frame[i, j] = row[j];
                }

                frames.Add(frame);
            }

            return frames;
        }

        private double[,] ConvertToDouble(int[,] input)
        {
            int h = input.GetLength(0);
            int w = input.GetLength(1);

            double[,] d = new double[h, w];
            for (int i = 0; i < h; i++)
                for (int j = 0; j < w; j++)
                    d[i, j] = input[i, j];

            return d;
        }

        private double GetContactArea(int[,] frame, int threshold = 10)
        {
            int total = 32 * 32;
            int active = 0;

            for (int r = 0; r < 32; r++)
                for (int c = 0; c < 32; c++)
                    if (frame[r, c] > threshold)
                        active++;

            return (active / (double)total) * 100.0;
        }




        // ----------------------------------------------------
        // DASHBOARD
        // ----------------------------------------------------
        public IActionResult Dashboard()
        {
            var frames = LoadFrames();
            var latest = frames.Last();

            ViewBag.PeakPressure = latest.Cast<int>().Max();
            ViewBag.ContactArea = GetContactArea(latest).ToString("0.0");
            ViewBag.TotalFrames = frames.Count;

            return View();
        }




        // ----------------------------------------------------
        // HEATMAP 
        // ----------------------------------------------------
        public IActionResult Heatmap(int index = -1)
        {
            var frames = LoadFrames();

            if (frames.Count == 0)
                return Content("No frames loaded.");

            if (index < 0) index = frames.Count - 1;
            if (index >= frames.Count) index = frames.Count - 1;

            int[,] frame = frames[index];

            double[,] heatmapData = ConvertToDouble(frame);

            var plt = new ScottPlot.Plot();
            var hm = plt.Add.Heatmap(heatmapData);

            plt.Title($"Heatmap Frame {index}");

            var img = plt.GetImageBytes(400, 400);
            return File(img, "image/png");
        }





        // ----------------------------------------------------
        // PEAK PRESSURE GRAPH (ScottPlot 5)
        // ----------------------------------------------------
        public IActionResult PeakPressureGraph()
        {
            var frames = LoadFrames();
            var peaks = frames.Select(f => f.Cast<int>().Max()).ToArray();

            var plt = new Plot();
            plt.Add.Signal(peaks);
            plt.Title("Peak Pressure Over Time");

            var img = plt.GetImageBytes(800, 300);
            return File(img, "image/png");
        }
    }
}
