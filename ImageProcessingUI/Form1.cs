using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Dapper;

namespace ImageProcessingUI
{
    public partial class Form1 : Form
    {
        string inputPath = "test.jpg";
        string outputPath = "output.jpg";

        // Sharpening level (increases with each press)
        private float sharpenLevel = 0f;

        // Darkening level (increases with each press, 0.0 = original, 1.0 = full black)
        private float darkenLevel = 0f;

        // Memory leak list
        private List<byte[]> memoryLeakList = new List<byte[]>();

        // Database connection string for Dapper
        private string connectionString = "Data Source=process_logs.db";

        public Form1()
        {
            InitializeComponent();
        }

        // Runs when the form first loads
        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize Database Table for Logs
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    string createTableSql = @"
                        CREATE TABLE IF NOT EXISTS ProcessLogs (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Operation TEXT,
                            DurationMs INTEGER,
                            LevelValue REAL,
                            ProcessDate DATETIME
                        )";
                    connection.Execute(createTableSql);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message);
            }

            if (System.IO.File.Exists(inputPath))
            {
                pictureBox1.ImageLocation = inputPath;
            }
            else
            {
                MessageBox.Show("Error: test.jpg not found! Please copy the image.");
            }
        }

        // =============================================
        // SHARPENING BUTTONS
        // =============================================

        // Rapid Sharpen (Fast) - sharpness increases with each press
        private void btnSharpenRapid_Click(object sender, EventArgs e)
        {
            sharpenLevel += 3f;
            lblSharpenRapidTime.Text = "⚡ Sharpen Rapid:\n   Processing...";
            Application.DoEvents();

            var stopwatch = Stopwatch.StartNew();

            using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputPath))
            {
                // FAST METHOD - ImageSharp built-in GaussianSharpen
                image.Mutate(x => x.GaussianSharpen(sharpenLevel));
                image.Save(outputPath);
            }

            stopwatch.Stop();

            // Dapper Logging
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Execute(
                    "INSERT INTO ProcessLogs (Operation, DurationMs, LevelValue, ProcessDate) VALUES (@Op, @Duration, @Level, @Date)",
                    new { Op = "Sharpen Rapid", Duration = stopwatch.ElapsedMilliseconds, Level = sharpenLevel, Date = DateTime.Now });
            }

            pictureBox1.ImageLocation = null;
            pictureBox1.ImageLocation = outputPath;
            lblSharpenRapidTime.Text = $"⚡ Sharpen Rapid:\n   {stopwatch.ElapsedMilliseconds} ms  (Level: {sharpenLevel:F0})";
        }

        // Slow Sharpen - sharpness increases with each press but uses slow method
        private void btnSharpenSlow_Click(object sender, EventArgs e)
        {
            sharpenLevel += 3f;
            lblSharpenSlowTime.Text = "🐢 Sharpen Slow:\n   Processing...";
            Application.DoEvents();

            var stopwatch = Stopwatch.StartNew();

            using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputPath))
            {
                // SLOW METHOD - Pixel by pixel sharpening
                int width = image.Width;
                int height = image.Height;
                float factor = 1f + (sharpenLevel * 0.1f);

                for (int y = 0; y < height; y++)
                {
                    // Memory Leak Injection: allocate 100KB per row and keep the reference
                    memoryLeakList.Add(new byte[1024 * 100]);

                    for (int x = 0; x < width; x++)
                    {
                        var pixel = image[x, y];
                        byte r = (byte)Math.Clamp((pixel.R * factor), 0, 255);
                        byte g = (byte)Math.Clamp((pixel.G * factor), 0, 255);
                        byte b = (byte)Math.Clamp((pixel.B * factor), 0, 255);

                        // CPU-heavy section (to slow it down intentionally)
                        double dummyMath = 0;
                        for (int i = 0; i < 50; i++) { dummyMath += Math.Sqrt(r + g + b); }

                        image[x, y] = new Rgba32(r, g, b, pixel.A);
                    }
                }

                image.Save(outputPath);
            }

            stopwatch.Stop();

            pictureBox1.ImageLocation = null;
            pictureBox1.ImageLocation = outputPath;
            lblSharpenSlowTime.Text = $"🐢 Sharpen Slow:\n   {stopwatch.ElapsedMilliseconds} ms  (Level: {sharpenLevel:F0})";
        }

        // =============================================
        // DARKENING BUTTONS
        // =============================================

        // Rapid Darken (Fast)
        private void btnDarkenRapid_Click(object sender, EventArgs e)
        {
            darkenLevel += 0.05f;
            if (darkenLevel > 1f) darkenLevel = 1f;
            lblDarkenRapidTime.Text = "⚡ Darken Rapid:\n   Processing...";
            Application.DoEvents();

            var stopwatch = Stopwatch.StartNew();

            using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputPath))
            {
                float multiplier = 1f - darkenLevel;
                // FAST METHOD - ImageSharp Brightness
                image.Mutate(x => x.Brightness(multiplier));
                image.Save(outputPath);
            }

            stopwatch.Stop();

            // Dapper Logging
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Execute(
                    "INSERT INTO ProcessLogs (Operation, DurationMs, LevelValue, ProcessDate) VALUES (@Op, @Duration, @Level, @Date)",
                    new { Op = "Darken Rapid", Duration = stopwatch.ElapsedMilliseconds, Level = darkenLevel, Date = DateTime.Now });
            }

            pictureBox1.ImageLocation = null;
            pictureBox1.ImageLocation = outputPath;
            lblDarkenRapidTime.Text = $"⚡ Darken Rapid:\n   {stopwatch.ElapsedMilliseconds} ms  (Darkness: {darkenLevel * 100:F0}%)";
        }

        // Slow Darken
        private void btnDarkenSlow_Click(object sender, EventArgs e)
        {
            darkenLevel += 0.05f;
            if (darkenLevel > 1f) darkenLevel = 1f;
            lblDarkenSlowTime.Text = "🐢 Darken Slow:\n   Processing...";
            Application.DoEvents();

            var stopwatch = Stopwatch.StartNew();

            using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputPath))
            {
                float multiplier = 1f - darkenLevel;
                int width = image.Width;
                int height = image.Height;

                // SLOW METHOD - Pixel by pixel darkening
                for (int y = 0; y < height; y++)
                {
                    // Memory Leak Injection: allocate 100KB per row and keep the reference
                    memoryLeakList.Add(new byte[1024 * 100]);

                    for (int x = 0; x < width; x++)
                    {
                        var pixel = image[x, y];
                        byte r = (byte)Math.Clamp(pixel.R * multiplier, 0, 255);
                        byte g = (byte)Math.Clamp(pixel.G * multiplier, 0, 255);
                        byte b = (byte)Math.Clamp(pixel.B * multiplier, 0, 255);

                        // CPU-heavy section (to slow it down intentionally)
                        double dummyMath = 0;
                        for (int i = 0; i < 50; i++) { dummyMath += Math.Sqrt(r + g + b); }

                        image[x, y] = new Rgba32(r, g, b, pixel.A);
                    }
                }

                image.Save(outputPath);
            }

            stopwatch.Stop();

            pictureBox1.ImageLocation = null;
            pictureBox1.ImageLocation = outputPath;
            lblDarkenSlowTime.Text = $"🐢 Darken Slow:\n   {stopwatch.ElapsedMilliseconds} ms  (Darkness: {darkenLevel * 100:F0}%)";
        }

        // =============================================
        // RESET BUTTON
        // =============================================
        private void btnReset_Click(object sender, EventArgs e)
        {
            sharpenLevel = 0f;
            darkenLevel = 0f;
            memoryLeakList.Clear(); // Optionally clear the leak on reset
            GC.Collect();

            pictureBox1.ImageLocation = inputPath;
            lblSharpenRapidTime.Text = "⚡ Sharpen Rapid:\n   --- ms";
            lblSharpenSlowTime.Text = "🐢 Sharpen Slow:\n   --- ms";
            lblDarkenRapidTime.Text = "⚡ Darken Rapid:\n   --- ms";
            lblDarkenSlowTime.Text = "🐢 Darken Slow:\n   --- ms";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string[] fıleNames = ofd.FileNames;
            }   


        }
    }
}