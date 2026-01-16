using System;
using System.Drawing;
using System.Windows.Forms;
using NinoMusicServer.ViewModels;

namespace NinoMusicServer.Views
{
    public class AlbumsControl : UserControl
    {
        private readonly AlbumsViewModel _viewModel;
        private DataGridView gridAlbums;

        public AlbumsControl(AlbumsViewModel viewModel)
        {
            _viewModel = viewModel;
            InitializeComponent();
            BindEvents();
            LoadAlbums();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Álbuns",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            gridAlbums = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(760, 510),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            gridAlbums.Columns.Add(new DataGridViewTextBoxColumn { Name = "Artist", HeaderText = "Artista", DataPropertyName = "Artist" });
            gridAlbums.Columns.Add(new DataGridViewTextBoxColumn { Name = "AlbumName", HeaderText = "Álbum", DataPropertyName = "AlbumName" });
            gridAlbums.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", HeaderText = "Ano", DataPropertyName = "Year", Width = 80 });
            gridAlbums.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre", HeaderText = "Gênero", DataPropertyName = "Genre" });
            gridAlbums.Columns.Add(new DataGridViewTextBoxColumn { Name = "MusicCount", HeaderText = "Músicas", Width = 80 });

            this.Controls.Add(lblTitle);
            this.Controls.Add(gridAlbums);
        }

        private void BindEvents()
        {
            _viewModel.AlbumsChanged += (s, e) => LoadAlbums();
        }

        private void LoadAlbums()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(LoadAlbums));
                return;
            }

            gridAlbums.Rows.Clear();

            foreach (var album in _viewModel.Albums)
            {
                gridAlbums.Rows.Add(
                    album.Artist,
                    album.AlbumName,
                    album.Year,
                    album.Genre,
                    album.Musics.Count
                );
            }
        }
    }
}
