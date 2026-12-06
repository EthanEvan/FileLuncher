using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FileLauncher
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
                // 个别环境不支持时忽略，按系统默认缩放运行
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    /// <summary>中英文界面文案</summary>
    internal static class L
    {
        public static bool En
        {
            get { return Config.Language == "en"; }
        }

        public static string Start { get { return En ? "Launch" : "启动"; } }
        public static string Exit { get { return En ? "Exit" : "退出"; } }
        public static string Settings { get { return En ? "Settings" : "设置"; } }
        public static string SettingsTitle { get { return En ? "Settings" : "设置"; } }

        public static string FilePathLabel { get { return En ? "File path:" : "文件路径："; } }
        public static string WindowTitleLabel { get { return En ? "Window title:" : "窗口标题："; } }
        public static string IconLabel { get { return En ? "App icon (.ico path):" : "应用图标（.ico 路径）："; } }
        public static string RunAsAdminText
        {
            get { return En ? "Run the selected file as administrator" : "以管理员身份启动所选文件"; }
        }
        public static string LanguageLabel { get { return En ? "Language" : "语言"; } }

        public static string Browse { get { return En ? "Browse..." : "浏览..."; } }
        public static string Apply { get { return En ? "Apply" : "应用"; } }
        public static string Ok { get { return En ? "OK" : "确定"; } }
        public static string Cancel { get { return En ? "Cancel" : "取消"; } }
        public static string About { get { return En ? "About" : "关于"; } }

        public static string AboutTitle { get { return En ? "About" : "关于"; } }
        public static string Version { get { return En ? "Version V1.0.1" : "版本 V1.0.1"; } }
        public static string GitHubLabel { get { return En ? "GitHub:" : "GitHub："; } }
        public static string LicenseText
        {
            get { return En ? "This software is licensed under GPL 3.0" : "本软件使用 GPL 3.0 许可"; }
        }
        public const string GitHubUrl = "https://github.com/EthanEvan/FileLuncher";
        public static string AboutDesc
        {
            get
            {
                return En
                    ? "Pick any file, then click Launch to open it. You can also choose to run it as administrator."
                    : "指定任意文件，点击启动即可打开；也可以选择以管理员身份运行。";
            }
        }

        public static string NoFile
        {
            get { return En ? "Please select a file to launch in Settings first." : "请先在设置中指定要启动的文件。"; }
        }
        public static string Notice { get { return En ? "Notice" : "提示"; } }
        public static string InvalidPath { get { return En ? "Invalid path" : "路径无效"; } }
        public static string FileNotFound { get { return En ? "File not found:\n" : "找不到文件：\n"; } }
        public static string EmptyPath { get { return En ? "Please select a file to launch." : "请选择要启动的文件。"; } }
        public static string IconNotValid
        {
            get { return En ? "This file is not a valid .ico icon:\n" : "这个文件不是有效的 .ico 图标：\n"; }
        }
        public static string IconNotFound { get { return En ? "Icon file not found:\n" : "找不到图标文件：\n"; } }
        public static string StartFail { get { return En ? "Failed to start: " : "启动失败："; } }
        public static string SaveFail { get { return En ? "Failed to save settings: " : "设置保存失败："; } }
        public static string CheckPath { get { return En ? "Please check and try again." : "请检查后重试。"; } }
    }

    /// <summary>配置读写：%APPDATA%\FileLauncher\settings.ini</summary>
    internal static class Config
    {
        private static readonly string ConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FileLauncher");

        private static readonly string ConfigFile = Path.Combine(ConfigDir, "settings.ini");

        private static Dictionary<string, string> data;

        public static string DefaultTitle
        {
            get { return Language == "en" ? "File Launcher" : "文件启动器"; }
        }

        private static Dictionary<string, string> Data
        {
            get
            {
                if (data == null)
                {
                    data = Load();
                }
                return data;
            }
        }

        private static Dictionary<string, string> Load()
        {
            Dictionary<string, string> result =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                if (File.Exists(ConfigFile))
                {
                    foreach (string raw in File.ReadAllLines(ConfigFile))
                    {
                        string line = raw.Trim();
                        if (line.Length == 0)
                        {
                            continue;
                        }

                        int pos = line.IndexOf('=');
                        if (pos > 0)
                        {
                            result[line.Substring(0, pos).Trim()] = line.Substring(pos + 1).Trim();
                        }
                        else
                        {
                            // 兼容更早版本只有一行路径的配置
                            result["FilePath"] = line;
                        }
                    }
                }
            }
            catch
            {
                // 配置文件读不出来就用默认值
            }

            if (!result.ContainsKey("FilePath") && result.ContainsKey("CmdPath"))
            {
                result["FilePath"] = result["CmdPath"];
            }

            return result;
        }

        public static string FilePath
        {
            get
            {
                string value;
                if (Data.TryGetValue("FilePath", out value) && value.Length > 0)
                {
                    return value;
                }
                return string.Empty;
            }
            set { Data["FilePath"] = value; }
        }

        public static string WindowTitle
        {
            get
            {
                string value;
                if (Data.TryGetValue("WindowTitle", out value) && value.Trim().Length > 0)
                {
                    return value.Trim();
                }
                return DefaultTitle;
            }
            set { Data["WindowTitle"] = value.Trim(); }
        }

        public static string IconPath
        {
            get
            {
                string value;
                if (Data.TryGetValue("IconPath", out value))
                {
                    return value;
                }
                return string.Empty;
            }
            set { Data["IconPath"] = value; }
        }

        public static bool RunAsAdmin
        {
            get
            {
                string value;
                return Data.TryGetValue("RunAsAdmin", out value) && value == "1";
            }
            set { Data["RunAsAdmin"] = value ? "1" : "0"; }
        }

        public static string Language
        {
            get
            {
                string value;
                if (Data.TryGetValue("Language", out value) && value.Length > 0)
                {
                    return value == "en" ? "en" : "zh";
                }
                return "zh";
            }
            set { Data["Language"] = value == "en" ? "en" : "zh"; }
        }

        public static void Save()
        {
            try
            {
                if (!Directory.Exists(ConfigDir))
                {
                    Directory.CreateDirectory(ConfigDir);
                }

                using (StreamWriter writer = new StreamWriter(ConfigFile, false, Encoding.UTF8))
                {
                    writer.WriteLine("FilePath=" + FilePath);
                    writer.WriteLine("WindowTitle=" + WindowTitle);
                    writer.WriteLine("IconPath=" + IconPath);
                    writer.WriteLine("RunAsAdmin=" + (RunAsAdmin ? "1" : "0"));
                    writer.WriteLine("Language=" + Language);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(L.SaveFail + ex.Message, L.Notice,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    internal class MainForm : Form
    {
        private const int Gap = 14;
        private const int ButtonHeight = 40;
        private const int StartButtonWidth = 140;
        private const int ExitButtonWidth = 140;
        private const int SettingsButtonWidth = 44;

        private readonly Button startButton;
        private readonly Button exitButton;
        private readonly Button settingsButton;
        private readonly Icon defaultIcon;

        public MainForm()
        {
            ClientSize = new Size(
                Gap * 4 + StartButtonWidth + ExitButtonWidth + SettingsButtonWidth,
                ButtonHeight + Gap * 2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular);

            defaultIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            int top = Gap;
            startButton = MakeButton(Gap, top, StartButtonWidth);
            exitButton = MakeButton(Gap + StartButtonWidth + Gap, top, ExitButtonWidth);
            settingsButton = MakeButton(Gap + (StartButtonWidth + Gap) * 2, top, SettingsButtonWidth);
            settingsButton.AccessibleName = "Settings";
            settingsButton.Paint += OnSettingsButtonPaint;

            startButton.Click += OnStartClick;
            exitButton.Click += OnExitClick;
            settingsButton.Click += OnSettingsClick;

            Controls.Add(startButton);
            Controls.Add(exitButton);
            Controls.Add(settingsButton);

            ApplyAppearance();
        }

        private static Button MakeButton(int x, int y, int width)
        {
            Button button = new Button();
            button.Location = new Point(x, y);
            button.Size = new Size(width, ButtonHeight);
            return button;
        }

        /// <summary>设置按钮：用三道平行横线表示</summary>
        private void OnSettingsButtonPaint(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            const int lineWidth = 18;
            const int lineHeight = 2;
            const int lineSpace = 5;

            int totalHeight = lineHeight * 3 + lineSpace * 2;
            int x = (button.ClientSize.Width - lineWidth) / 2;
            int y = (button.ClientSize.Height - totalHeight) / 2;

            using (Pen pen = new Pen(SystemColors.ControlText, lineHeight))
            {
                for (int i = 0; i < 3; i++)
                {
                    int lineY = y + i * (lineHeight + lineSpace);
                    e.Graphics.DrawLine(pen, x, lineY, x + lineWidth, lineY);
                }
            }
        }

        private void ApplyAppearance()
        {
            Text = Config.WindowTitle;
            startButton.Text = L.Start;
            exitButton.Text = L.Exit;
            settingsButton.AccessibleName = L.Settings;

            string iconPath = Config.IconPath;
            Icon icon = null;

            if (!string.IsNullOrEmpty(iconPath) && File.Exists(iconPath))
            {
                try
                {
                    icon = new Icon(iconPath);
                }
                catch
                {
                    icon = null;
                }
            }

            Icon = icon ?? (defaultIcon != null ? (Icon)defaultIcon.Clone() : null);
        }

        private void OnStartClick(object sender, EventArgs e)
        {
            string filePath = Config.FilePath;

            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show(this, L.NoFile, L.Notice,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show(this, L.FileNotFound + filePath + "\n\n" + L.CheckPath, L.InvalidPath,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(filePath);
                psi.UseShellExecute = true;
                if (Config.RunAsAdmin)
                {
                    psi.Verb = "runas";
                }
                Process.Start(psi);
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode == 1223)
                {
                    // 用户取消了 UAC 提权，静默返回
                    return;
                }
                MessageBox.Show(this, L.StartFail + ex.Message, L.InvalidPath,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, L.StartFail + ex.Message, L.InvalidPath,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnSettingsClick(object sender, EventArgs e)
        {
            using (SettingsForm dialog = new SettingsForm())
            {
                dialog.Applied += delegate { ApplyAppearance(); };
                dialog.ShowDialog(this);
            }
        }

        private void OnExitClick(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

    internal class SettingsForm : Form
    {
        private readonly Label fileLabel;
        private readonly Label titleLabel;
        private readonly Label iconLabel;
        private readonly Label languageLabel;
        private readonly TextBox pathBox;
        private readonly TextBox titleBox;
        private readonly TextBox iconPathBox;
        private readonly CheckBox adminBox;
        private readonly ComboBox languageBox;
        private readonly Button browsePath;
        private readonly Button browseIcon;
        private readonly Button applyButton;
        private readonly Button okButton;
        private readonly Button cancelButton;
        private readonly Button aboutButton;

        public event EventHandler Applied;

        public SettingsForm()
        {
            ClientSize = new Size(480, 324);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;

            fileLabel = MakeLabel(12, 14);
            pathBox = MakeTextBox(12, 36, 338);
            pathBox.Text = Config.FilePath;
            browsePath = MakeBrowseButton(360, 34);
            browsePath.Click += OnBrowsePathClick;

            titleLabel = MakeLabel(12, 76);
            titleBox = MakeTextBox(12, 98, 436);
            titleBox.Text = Config.WindowTitle;

            iconLabel = MakeLabel(12, 138);
            iconPathBox = MakeTextBox(12, 160, 338);
            iconPathBox.Text = Config.IconPath;
            browseIcon = MakeBrowseButton(360, 158);
            browseIcon.Click += OnBrowseIconClick;

            adminBox = new CheckBox();
            adminBox.Location = new Point(12, 198);
            adminBox.Size = new Size(430, 22);
            adminBox.Checked = Config.RunAsAdmin;

            languageLabel = MakeLabel(12, 234);
            languageBox = new ComboBox();
            languageBox.DropDownStyle = ComboBoxStyle.DropDownList;
            languageBox.Location = new Point(80, 230);
            languageBox.Size = new Size(140, 23);
            languageBox.Items.Add("中文");
            languageBox.Items.Add("English");
            languageBox.SelectedIndex = Config.Language == "en" ? 1 : 0;

            aboutButton = MakeDialogButton(12, 282, 78);
            aboutButton.Click += OnAboutClick;

            applyButton = MakeDialogButton(210, 282, 78);
            applyButton.Click += OnApplyClick;

            okButton = MakeDialogButton(296, 282, 78);
            okButton.Click += OnOkClick;

            cancelButton = MakeDialogButton(382, 282, 78);
            cancelButton.DialogResult = DialogResult.Cancel;

            AcceptButton = okButton;
            CancelButton = cancelButton;

            Controls.Add(fileLabel);
            Controls.Add(pathBox);
            Controls.Add(browsePath);
            Controls.Add(titleLabel);
            Controls.Add(titleBox);
            Controls.Add(iconLabel);
            Controls.Add(iconPathBox);
            Controls.Add(browseIcon);
            Controls.Add(adminBox);
            Controls.Add(languageLabel);
            Controls.Add(languageBox);
            Controls.Add(aboutButton);
            Controls.Add(applyButton);
            Controls.Add(okButton);
            Controls.Add(cancelButton);

            RefreshTexts();

            Shown += delegate { pathBox.Focus(); pathBox.SelectAll(); };
        }

        private static Label MakeLabel(int x, int y)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Location = new Point(x, y);
            return label;
        }

        private static TextBox MakeTextBox(int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(width, 23);
            return box;
        }

        private static Button MakeBrowseButton(int x, int y)
        {
            Button button = new Button();
            button.Location = new Point(x, y);
            button.Size = new Size(88, 27);
            return button;
        }

        private static Button MakeDialogButton(int x, int y, int width)
        {
            Button button = new Button();
            button.Location = new Point(x, y);
            button.Size = new Size(width, 28);
            return button;
        }

        private void RefreshTexts()
        {
            Text = L.SettingsTitle;
            fileLabel.Text = L.FilePathLabel;
            titleLabel.Text = L.WindowTitleLabel;
            iconLabel.Text = L.IconLabel;
            adminBox.Text = L.RunAsAdminText;
            languageLabel.Text = L.LanguageLabel;
            languageBox.Left = languageLabel.Right + 8;
            browsePath.Text = L.Browse;
            browseIcon.Text = L.Browse;
            aboutButton.Text = L.About;
            applyButton.Text = L.Apply;
            okButton.Text = L.Ok;
            cancelButton.Text = L.Cancel;
        }

        private void OnBrowsePathClick(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = L.FilePathLabel;
                dialog.Filter = L.En ? "All files (*.*)|*.*" : "所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;

                string current = pathBox.Text.Trim().Trim('"');
                if (current.Length > 0 && File.Exists(current))
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(current);
                    dialog.FileName = Path.GetFileName(current);
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    pathBox.Text = dialog.FileName;
                }
            }
        }

        private void OnBrowseIconClick(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = L.IconLabel;
                dialog.Filter = L.En
                    ? "Icon files (*.ico)|*.ico|All files (*.*)|*.*"
                    : "图标文件 (*.ico)|*.ico|所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;

                string current = iconPathBox.Text.Trim().Trim('"');
                if (current.Length > 0 && File.Exists(current))
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(current);
                    dialog.FileName = Path.GetFileName(current);
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    iconPathBox.Text = dialog.FileName;
                }
            }
        }

        private void OnAboutClick(object sender, EventArgs e)
        {
            using (AboutForm dialog = new AboutForm())
            {
                dialog.ShowDialog(this);
            }
        }

        private void OnApplyClick(object sender, EventArgs e)
        {
            ApplySettings();
        }

        private void OnOkClick(object sender, EventArgs e)
        {
            if (!ApplySettings())
            {
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>校验并保存设置，然后通知主窗口刷新</summary>
        private bool ApplySettings()
        {
            string filePath = pathBox.Text.Trim().Trim('"');
            string iconPath = iconPathBox.Text.Trim().Trim('"');

            if (filePath.Length > 0 && !File.Exists(filePath))
            {
                MessageBox.Show(this, L.FileNotFound + filePath + "\n\n" + L.CheckPath, L.InvalidPath,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                pathBox.Focus();
                pathBox.SelectAll();
                return false;
            }

            if (iconPath.Length > 0 && !File.Exists(iconPath))
            {
                MessageBox.Show(this, L.IconNotFound + iconPath, L.InvalidPath,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                iconPathBox.Focus();
                return false;
            }

            if (iconPath.Length > 0)
            {
                try
                {
                    using (Icon test = new Icon(iconPath))
                    {
                    }
                }
                catch
                {
                    MessageBox.Show(this, L.IconNotValid + iconPath, L.InvalidPath,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    iconPathBox.Focus();
                    return false;
                }
            }

            string title = titleBox.Text.Trim();
            if (title.Length == 0)
            {
                title = Config.DefaultTitle;
                titleBox.Text = title;
            }

            Config.Language = languageBox.SelectedIndex == 1 ? "en" : "zh";
            Config.FilePath = filePath;
            Config.WindowTitle = title;
            Config.IconPath = iconPath;
            Config.RunAsAdmin = adminBox.Checked;
            Config.Save();

            RefreshTexts();

            if (Applied != null)
            {
                Applied(this, EventArgs.Empty);
            }

            return true;
        }
    }

    internal class AboutForm : Form
    {
        public AboutForm()
        {
            ClientSize = new Size(440, 286);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;

            Label nameLabel = new Label();
            nameLabel.Text = Config.DefaultTitle;
            nameLabel.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(16, 16);

            Label versionLabel = new Label();
            versionLabel.Text = L.Version;
            versionLabel.AutoSize = true;
            versionLabel.Location = new Point(18, 52);

            Label descLabel = new Label();
            descLabel.Text = L.AboutDesc;
            descLabel.Location = new Point(18, 80);
            descLabel.Size = new Size(404, 60);

            Label githubLabel = new Label();
            githubLabel.Text = L.GitHubLabel;
            githubLabel.AutoSize = true;
            githubLabel.Location = new Point(18, 148);

            LinkLabel githubLink = new LinkLabel();
            githubLink.Text = L.GitHubUrl;
            githubLink.AutoSize = true;
            githubLink.Location = new Point(18, 172);
            githubLink.LinkClicked += OnGitHubClick;

            Label licenseLabel = new Label();
            licenseLabel.Text = L.LicenseText;
            licenseLabel.AutoSize = true;
            licenseLabel.Location = new Point(18, 202);

            Button okButton = new Button();
            okButton.Text = L.Ok;
            okButton.Location = new Point(176, 232);
            okButton.Size = new Size(88, 28);
            okButton.DialogResult = DialogResult.OK;

            AcceptButton = okButton;
            CancelButton = okButton;

            Controls.Add(nameLabel);
            Controls.Add(versionLabel);
            Controls.Add(descLabel);
            Controls.Add(githubLabel);
            Controls.Add(githubLink);
            Controls.Add(licenseLabel);
            Controls.Add(okButton);

            Text = L.AboutTitle;
        }

        private static void OnGitHubClick(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(L.GitHubUrl);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch
            {
                // 打不开浏览器时忽略
            }
        }
    }
}
