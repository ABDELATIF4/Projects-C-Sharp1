using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Video_Timer_App;
using MediaInfo;
using System.Diagnostics;

namespace Note
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string folderPath = fbd.SelectedPath;
                    listBox1.Items.Clear();
                    label1.Text = "Calculating... Please wait.";

                    TimeSpan totalDuration = TimeSpan.Zero;

                    await Task.Run(() =>
                    {
                        string[] extensions = { ".mp4", ".mkv", ".avi", ".ts", ".wmv", ".mov", ".webm", ".flv" };
                        var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                                             .Where(s => extensions.Contains(Path.GetExtension(s).ToLower())).ToArray();

                        foreach (string file in files)
                        {
                            try
                            {
                                // استخدام ffprobe بدلاً من Shell Application لضمان قراءة .ts
                                TimeSpan duration = GetDurationWithFFmpeg(file);

                                if (duration != TimeSpan.Zero)
                                {
                                    totalDuration += duration;

                                    this.Invoke(new Action(() =>
                                    {
                                        listBox1.Items.Add($"{Path.GetFileName(file)} -> {duration:hh\\:mm\\:ss}");
                                    }));
                                }
                                else
                                {
                                    // محاولة أخيرة باستخدام الطريقة القديمة إذا فشل ffprobe
                                    // (اختياري ولكن يفضل الاعتماد على ffprobe فقط)
                                }
                            }
                            catch { /* تخطي الملفات التي لا تفتح */ }
                        }
                    });

                    // عرض النتيجة النهائية باللغة الإنجليزية
                    label1.Text = $"Total Time: {(int)totalDuration.TotalHours}h {totalDuration.Minutes:D2}m {totalDuration.Seconds:D2}s";
                }
            }
        }
        
       

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private TimeSpan GetDurationWithFFmpeg(string filePath)
        {
            try
            {
                // 1. Force the path to the application folder
                string ffprobePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffprobe.exe");

                // DEBUG: If file doesn't exist, show message on label
                if (!File.Exists(ffprobePath))
                {
                    this.Invoke(new Action(() => { label1.Text = "Missing: ffprobe.exe in bin folder!"; }));
                    return TimeSpan.Zero;
                }

                Process process = new Process();
                process.StartInfo.FileName = ffprobePath;
                // The '-v error' hides extra text, '-show_entries' gets only duration
                process.StartInfo.Arguments = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{filePath}\"";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true; // Use Output for this specific command
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                // Read the numeric result (seconds)
                string output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(output))
                {
                    // Handle decimal dots/commas based on your Windows language
                    output = output.Replace(".", System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                    output = output.Replace(",", System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

                    if (double.TryParse(output, out double seconds))
                    {
                        return TimeSpan.FromSeconds(seconds);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() => { label1.Text = "Error: " + ex.Message; }));
            }
            return TimeSpan.Zero;
        }
    }
}
    


