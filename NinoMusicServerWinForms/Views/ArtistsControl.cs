using System;
using System.Drawing;
using System.Windows.Forms;
using NinoMusicServer.ViewModels;

namespace NinoMusicServer.Views
{
    public class ArtistsControl : UserControl
    {
        private readonly ArtistsViewModel _viewModel;
        private TreeView treeArtists;

        public ArtistsControl(ArtistsViewModel viewModel)
        {
            _viewModel = viewModel;
            InitializeComponent();
            BindEvents();
            LoadArtists();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Artistas",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            treeArtists = new TreeView
            {
                Location = new Point(20, 70),
                Size = new Size(760, 510),
                Font = new Font("Segoe UI", 10)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(treeArtists);
        }

        private void BindEvents()
        {
            _viewModel.ArtistsChanged += (s, e) => LoadArtists();
        }

        private void LoadArtists()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(LoadArtists));
                return;
            }

            treeArtists.Nodes.Clear();

            foreach (var artist in _viewModel.Artists)
            {
                var artistNode = new TreeNode($"🎤 {artist.ArtistName} ({artist.Albums.Count} álbuns)");
                
                foreach (var album in artist.Albums)
                {
                    var albumNode = new TreeNode($"💿 {album.Album} ({album.Year}) - {album.Musics.Count} músicas");
                    
                    foreach (var music in album.Musics)
                    {
                        albumNode.Nodes.Add($"♪ {music.Track:D2}. {music.MusicTitle}");
                    }
                    
                    artistNode.Nodes.Add(albumNode);
                }
                
                treeArtists.Nodes.Add(artistNode);
            }
        }
    }
}
