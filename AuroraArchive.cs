using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

[assembly: System.Reflection.AssemblyTitle("Aurora Archive")]
[assembly: System.Reflection.AssemblyProduct("Aurora Archive")]
[assembly: System.Reflection.AssemblyCopyright("Copyright © 2026 Md-Saim")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace AuroraArchive
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            if (args.Length > 0)
            {
                string command = args[0];
                string targetPath = args.Length > 1 ? args[1] : "";
                
                if (command == "--extract" && !string.IsNullOrEmpty(targetPath))
                {
                    Application.Run(new MainForm(true, targetPath, false, "extract_folder"));
                    return;
                }
                else if (command == "--extract-here" && !string.IsNullOrEmpty(targetPath))
                {
                    Application.Run(new MainForm(true, targetPath, false, "extract_here"));
                    return;
                }
                else if (command == "--test" && !string.IsNullOrEmpty(targetPath))
                {
                    Application.Run(new MainForm(true, targetPath, false, "test"));
                    return;
                }
                else if (command == "--add-7z" && !string.IsNullOrEmpty(targetPath))
                {
                    Application.Run(new MainForm(false, targetPath, true, "add_7z"));
                    return;
                }
                else if (command == "--add-zip" && !string.IsNullOrEmpty(targetPath))
                {
                    Application.Run(new MainForm(false, targetPath, true, "add_zip"));
                    return;
                }
            }
            
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private ListView fileList;
        private Button btnExtract;
        private Button btnAdd;
        private ProgressBar progressBar;
        private Label statusLabel;
        private LinkLabel githubLink;
        
        private string currentArchivePath = "";
        private bool isCliMode = false;

        public MainForm(bool autoExtract = false, string targetPath = "", bool autoAdd = false, string cliAction = "")
        {
            isCliMode = autoExtract || autoAdd;
            InitializeComponent();
            
            if (isCliMode)
            {
                // Auto hide the form for CLI operations
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
            }

            if (autoExtract) {
                currentArchivePath = targetPath;
                if (cliAction == "extract_folder")
                {
                    string destFolder = Path.Combine(Path.GetDirectoryName(targetPath), Path.GetFileNameWithoutExtension(targetPath));
                    Run7zProcess(string.Format("x \"{0}\" -o\"{1}\" -y", targetPath, destFolder));
                }
                else if (cliAction == "extract_here")
                {
                    string destFolder = Path.GetDirectoryName(targetPath);
                    Run7zProcess(string.Format("x \"{0}\" -o\"{1}\" -y", targetPath, destFolder));
                }
                else if (cliAction == "test")
                {
                    Run7zProcess(string.Format("t \"{0}\"", targetPath));
                }
            } else if (autoAdd) {
                if (cliAction == "add_7z")
                {
                    string archiveName = targetPath + ".7z";
                    Run7zProcess(string.Format("a \"{0}\" \"{1}\" -mx=9", archiveName, targetPath));
                }
                else if (cliAction == "add_zip")
                {
                    string archiveName = targetPath + ".zip";
                    Run7zProcess(string.Format("a \"{0}\" \"{1}\" -tzip -mx=9", archiveName, targetPath));
                }
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Aurora Archive";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            // Toolbar Panel
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 40;
            topPanel.BackColor = SystemColors.ControlLight;

            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(10, 8);
            btnAdd.Size = new Size(75, 24);
            btnAdd.Click += BtnAdd_Click;

            btnExtract = new Button();
            btnExtract.Text = "Extract";
            btnExtract.Location = new Point(90, 8);
            btnExtract.Size = new Size(75, 24);
            btnExtract.Click += BtnExtract_Click;

            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnExtract);
            
            // File List
            fileList = new ListView();
            fileList.Dock = DockStyle.Fill;
            fileList.View = View.Details;
            fileList.Columns.Add("Name", 300);
            fileList.Columns.Add("Size", 100);
            fileList.Columns.Add("Date", 150);
            fileList.GridLines = true;
            fileList.FullRowSelect = true;

            // Bottom Panel
            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 30;

            statusLabel = new Label();
            statusLabel.Text = "Ready";
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(5, 8);

            progressBar = new ProgressBar();
            progressBar.Size = new Size(150, 15);
            progressBar.Location = new Point(100, 8);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Visible = false;

            githubLink = new LinkLabel();
            githubLink.Text = "Made by Md-Saim";
            githubLink.AutoSize = true;
            githubLink.Location = new Point(this.ClientSize.Width - 110, 8);
            githubLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            githubLink.LinkClicked += (s, e) => Process.Start("https://github.com/Md-Saim");

            bottomPanel.Controls.Add(statusLabel);
            bottomPanel.Controls.Add(progressBar);
            bottomPanel.Controls.Add(githubLink);

            this.Controls.Add(fileList);
            this.Controls.Add(topPanel);
            this.Controls.Add(bottomPanel);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string targetPath = ofd.FileNames[0];
                    string archiveName = targetPath + ".7z";
                    Run7zProcess(string.Format("a \"{0}\" \"{1}\" -mx=9", archiveName, targetPath));
                }
            }
        }

        private void BtnExtract_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archives|*.zip;*.7z;*.rar;*.tar;*.gz|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string archivePath = ofd.FileName;
                    string destFolder = Path.Combine(Path.GetDirectoryName(archivePath), Path.GetFileNameWithoutExtension(archivePath));
                    Run7zProcess(string.Format("x \"{0}\" -o\"{1}\" -y", archivePath, destFolder));
                }
            }
        }

        private void Run7zProcess(string arguments)
        {
            string enginePath = Path.Combine(Application.StartupPath, "7za.exe");
            if (!File.Exists(enginePath))
            {
                MessageBox.Show("Engine 7za.exe not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (isCliMode) Application.Exit();
                return;
            }
            
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            statusLabel.Text = "Processing...";

            Process process = new Process();
            process.StartInfo.FileName = enginePath;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.EnableRaisingEvents = true;
            process.Exited += (s, e) => {
                this.Invoke(new Action(() => {
                    progressBar.Visible = false;
                    statusLabel.Text = "Completed successfully!";
                    if (!isCliMode)
                    {
                        MessageBox.Show("Operation Completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else 
                    {
                        Application.Exit();
                    }
                }));
            };
            process.Start();
        }
    }
}
