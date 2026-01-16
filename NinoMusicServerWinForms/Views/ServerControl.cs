using System;
using System.Drawing;
using System.Windows.Forms;
using NinoMusicServer.ViewModels;

namespace NinoMusicServer.Views
{
    public class ServerControl : UserControl
    {
        private readonly ServerViewModel _viewModel;

        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private Label lblUrl;
        private ListBox listLogs;

        public ServerControl(ServerViewModel viewModel)
        {
            _viewModel = viewModel;
            InitializeComponent();
            BindEvents();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Servidor HTTP",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            lblStatus = new Label
            {
                Text = "Status: Parado",
                Location = new Point(20, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Red
            };

            lblUrl = new Label
            {
                Text = "URL: http://localhost:8080",
                Location = new Point(20, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            btnStart = new Button
            {
                Text = "Iniciar Servidor",
                Location = new Point(20, 140),
                Size = new Size(140, 40),
                BackColor = Color.LightGreen
            };

            btnStop = new Button
            {
                Text = "Parar Servidor",
                Location = new Point(170, 140),
                Size = new Size(140, 40),
                BackColor = Color.LightCoral,
                Enabled = false
            };

            var lblLogsTitle = new Label
            {
                Text = "Logs do Servidor:",
                Location = new Point(20, 200),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            listLogs = new ListBox
            {
                Location = new Point(20, 230),
                Size = new Size(760, 330),
                Font = new Font("Consolas", 9)
            };

            var lblInfo = new Label
            {
                Text = "O servidor HTTP permite que outros dispositivos na rede acessem suas músicas.\n" +
                       "Certifique-se de que a porta 8080 está liberada no firewall.",
                Location = new Point(340, 145),
                Size = new Size(440, 40),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblUrl);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnStop);
            this.Controls.Add(lblLogsTitle);
            this.Controls.Add(listLogs);
            this.Controls.Add(lblInfo);
        }

        private void BindEvents()
        {
            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            
            _viewModel.LogAdded += OnLogAdded;
            _viewModel.ServerStatusChanged += OnServerStatusChanged;
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            try
            {
                _viewModel.StartMusicServer();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao iniciar servidor: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _viewModel.StopServer();
        }

        private void OnLogAdded(object? sender, Models.ServerLog log)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object?, Models.ServerLog>(OnLogAdded), sender, log);
                return;
            }

            var logText = $"[{log.DateTime:HH:mm:ss}] [{log.Type}] {log.Description}";
            listLogs.Items.Insert(0, logText);

            if (listLogs.Items.Count > 1000)
            {
                listLogs.Items.RemoveAt(listLogs.Items.Count - 1);
            }
        }

        private void OnServerStatusChanged(object? sender, bool isRunning)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object?, bool>(OnServerStatusChanged), sender, isRunning);
                return;
            }

            btnStart.Enabled = !isRunning;
            btnStop.Enabled = isRunning;
            lblStatus.Text = isRunning ? "Status: Rodando" : "Status: Parado";
            lblStatus.ForeColor = isRunning ? Color.Green : Color.Red;
        }
    }
}
