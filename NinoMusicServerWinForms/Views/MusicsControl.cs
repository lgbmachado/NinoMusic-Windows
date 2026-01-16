using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NinoMusicServer.Models;
using NinoMusicServer.ViewModels;
using NinoMusicServer.Utils;

namespace NinoMusicServer.Views
{
    public class MusicsControl : UserControl
    {
        private readonly MusicsViewModel _viewModel;
        private readonly MusicPlayerViewModel _playerViewModel;

        private TextBox txtSearch;
        private DataGridView gridMusics;
        private Button btnPlay;
        private Button btnPause;
        private Button btnStop;
        private Label lblNowPlaying;
        private TrackBar volumeTrackBar;

        public MusicsControl(MusicsViewModel viewModel, MusicPlayerViewModel playerViewModel)
        {
            _viewModel = viewModel;
            _playerViewModel = playerViewModel;
            InitializeComponent();
            BindEvents();
            LoadMusics();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Músicas",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            var lblSearch = new Label
            {
                Text = "Pesquisar:",
                Location = new Point(20, 65),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(90, 63),
                Size = new Size(300, 25)
            };

            gridMusics = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(760, 350),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "Artist", HeaderText = "Artista", DataPropertyName = "Artist" });
            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "Album", HeaderText = "Álbum", DataPropertyName = "Album" });
            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "Track", HeaderText = "#", DataPropertyName = "Track", Width = 40 });
            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "MusicTitle", HeaderText = "Título", DataPropertyName = "MusicTitle" });
            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre", HeaderText = "Gênero", DataPropertyName = "Genre" });
            gridMusics.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", HeaderText = "Ano", DataPropertyName = "Year", Width = 60 });

            btnPlay = new Button
            {
                Text = "▶ Play",
                Location = new Point(20, 470),
                Size = new Size(80, 35)
            };

            btnPause = new Button
            {
                Text = "⏸ Pause",
                Location = new Point(110, 470),
                Size = new Size(80, 35),
                Enabled = false
            };

            btnStop = new Button
            {
                Text = "⏹ Stop",
                Location = new Point(200, 470),
                Size = new Size(80, 35),
                Enabled = false
            };

            lblNowPlaying = new Label
            {
                Text = "Nenhuma música tocando",
                Location = new Point(300, 475),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Italic)
            };

            var lblVolume = new Label
            {
                Text = "Volume:",
                Location = new Point(20, 520),
                AutoSize = true
            };

            volumeTrackBar = new TrackBar
            {
                Location = new Point(80, 515),
                Size = new Size(200, 45),
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                TickFrequency = 10
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(gridMusics);
            this.Controls.Add(btnPlay);
            this.Controls.Add(btnPause);
            this.Controls.Add(btnStop);
            this.Controls.Add(lblNowPlaying);
            this.Controls.Add(lblVolume);
            this.Controls.Add(volumeTrackBar);
        }

        private void BindEvents()
        {
            txtSearch.TextChanged += TxtSearch_TextChanged;
            btnPlay.Click += BtnPlay_Click;
            btnPause.Click += BtnPause_Click;
            btnStop.Click += BtnStop_Click;
            volumeTrackBar.ValueChanged += VolumeTrackBar_ValueChanged;
            gridMusics.CellDoubleClick += GridMusics_CellDoubleClick;

            _viewModel.MusicsChanged += (s, e) => LoadMusics();
            _playerViewModel.PlaybackStateChanged += (s, e) => UpdatePlaybackButtons();
        }

        private void LoadMusics()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(LoadMusics));
                return;
            }

            gridMusics.DataSource = null;
            gridMusics.DataSource = _viewModel.Musics;
            gridMusics.Refresh();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                gridMusics.DataSource = _viewModel.Musics;
            }
            else
            {
                gridMusics.DataSource = _viewModel.SearchMusics(txtSearch.Text);
            }
        }

        private void BtnPlay_Click(object? sender, EventArgs e)
        {
            if (_playerViewModel.IsPlaying)
            {
                _playerViewModel.Resume();
            }
            else if (gridMusics.SelectedRows.Count > 0)
            {
                var music = (Music)gridMusics.SelectedRows[0].DataBoundItem;
                _playerViewModel.PlayMusic(music);
                lblNowPlaying.Text = $"Tocando: {music.Artist} - {music.MusicTitle}";
            }
        }

        private void BtnPause_Click(object? sender, EventArgs e)
        {
            _playerViewModel.Pause();
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _playerViewModel.Stop();
            lblNowPlaying.Text = "Nenhuma música tocando";
        }

        private void VolumeTrackBar_ValueChanged(object? sender, EventArgs e)
        {
            _playerViewModel.SetVolume(volumeTrackBar.Value / 100f);
        }

        private void GridMusics_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && gridMusics.Rows[e.RowIndex].DataBoundItem is Music music)
            {
                _playerViewModel.PlayMusic(music);
                lblNowPlaying.Text = $"Tocando: {music.Artist} - {music.MusicTitle}";
            }
        }

        private void UpdatePlaybackButtons()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdatePlaybackButtons));
                return;
            }

            bool isPlaying = _playerViewModel.IsPlaying;
            btnPlay.Enabled = !isPlaying || _playerViewModel.CurrentMusic != null;
            btnPause.Enabled = isPlaying;
            btnStop.Enabled = _playerViewModel.CurrentMusic != null;
        }
    }
}
