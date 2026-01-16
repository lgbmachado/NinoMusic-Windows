using System;
using System.Drawing;
using System.Windows.Forms;
using NinoMusicServer.ViewModels;

namespace NinoMusicServer.Views
{
    public class LibraryControl : UserControl
    {
        private readonly LibraryViewModel _viewModel;
        private readonly MusicsViewModel _musicsViewModel;

        private Button btnSelectDirectory;
        private Button btnScan;
        private Button btnClear;
        private TextBox txtDirectory;
        private Label lblMusicCount;
        private ProgressBar progressBar;

        public LibraryControl(LibraryViewModel viewModel, MusicsViewModel musicsViewModel)
        {
            _viewModel = viewModel;
            _musicsViewModel = musicsViewModel;
            InitializeComponent();
            BindEvents();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Gerenciar Biblioteca",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var lblDirLabel = new Label
            {
                Text = "Diretório de Músicas:",
                Location = new Point(20, 70),
                AutoSize = true
            };

            txtDirectory = new TextBox
            {
                Location = new Point(20, 95),
                Size = new Size(500, 25),
                ReadOnly = true
            };

            btnSelectDirectory = new Button
            {
                Text = "Selecionar...",
                Location = new Point(530, 93),
                Size = new Size(100, 27)
            };

            btnScan = new Button
            {
                Text = "Escanear Diretório",
                Location = new Point(20, 140),
                Size = new Size(150, 35)
            };

            btnClear = new Button
            {
                Text = "Limpar Biblioteca",
                Location = new Point(180, 140),
                Size = new Size(150, 35),
                BackColor = Color.IndianRed,
                ForeColor = Color.White
            };

            lblMusicCount = new Label
            {
                Text = "Total de músicas: 0",
                Location = new Point(20, 190),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            progressBar = new ProgressBar
            {
                Location = new Point(20, 220),
                Size = new Size(610, 25),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            var lblInfo = new Label
            {
                Text = "Selecione um diretório contendo arquivos MP3 ou M4A para adicionar à biblioteca.\n" +
                       "O escaneamento lerá as tags ID3 de cada arquivo automaticamente.",
                Location = new Point(20, 260),
                Size = new Size(610, 60),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDirLabel);
            this.Controls.Add(txtDirectory);
            this.Controls.Add(btnSelectDirectory);
            this.Controls.Add(btnScan);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblMusicCount);
            this.Controls.Add(progressBar);
            this.Controls.Add(lblInfo);

            UpdateMusicCount();
        }

        private void BindEvents()
        {
            btnSelectDirectory.Click += BtnSelectDirectory_Click;
            btnScan.Click += BtnScan_Click;
            btnClear.Click += BtnClear_Click;
            
            _viewModel.LibraryChanged += (s, e) => UpdateMusicCount();
            _viewModel.StatusChanged += (s, status) =>
            {
                if (InvokeRequired)
                {
                    Invoke(new Action<object, string>(OnStatusChanged), s, status);
                }
                else
                {
                    OnStatusChanged(s, status);
                }
            };
        }

        private void OnStatusChanged(object? sender, string status)
        {
            progressBar.Visible = status.Contains("Processando") || status.Contains("Escaneando");
            
            if (status.Contains("concluído"))
            {
                progressBar.Visible = false;
                _musicsViewModel.ReloadMusics();
                UpdateMusicCount();
            }
        }

        private void BtnSelectDirectory_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Selecione o diretório contendo suas músicas"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtDirectory.Text = dialog.SelectedPath;
            }
        }

        private void BtnScan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDirectory.Text))
            {
                MessageBox.Show("Selecione um diretório primeiro!", "Atenção", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnScan.Enabled = false;
            progressBar.Visible = true;

            System.Threading.Tasks.Task.Run(() =>
            {
                _viewModel.ScanDirectory(txtDirectory.Text);
                Invoke(new Action(() => btnScan.Enabled = true));
            });
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Tem certeza que deseja limpar toda a biblioteca?\nEsta ação não pode ser desfeita!",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _viewModel.ClearLibrary();
                _musicsViewModel.ReloadMusics();
                UpdateMusicCount();
            }
        }

        private void UpdateMusicCount()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateMusicCount));
                return;
            }
            lblMusicCount.Text = $"Total de músicas: {_viewModel.GetMusicCount()}";
        }
    }
}
