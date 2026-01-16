using System;
using System.Windows.Forms;
using NinoMusicServer.ViewModels;

namespace NinoMusicServer.Views
{
    public partial class MainForm : Form
    {
        private readonly LibraryViewModel _libraryViewModel;
        private readonly MusicsViewModel _musicsViewModel;
        private readonly ArtistsViewModel _artistsViewModel;
        private readonly AlbumsViewModel _albumsViewModel;
        private readonly ServerViewModel _serverViewModel;
        private readonly MusicPlayerViewModel _playerViewModel;

        private LibraryControl? _libraryControl;
        private MusicsControl? _musicsControl;
        private ArtistsControl? _artistsControl;
        private AlbumsControl? _albumsControl;
        private ServerControl? _serverControl;

        public MainForm()
        {
            InitializeComponent();

            _libraryViewModel = new LibraryViewModel();
            _musicsViewModel = new MusicsViewModel();
            _artistsViewModel = new ArtistsViewModel();
            _albumsViewModel = new AlbumsViewModel();
            _serverViewModel = new ServerViewModel();
            _playerViewModel = new MusicPlayerViewModel();

            InitializeControls();
            LoadData();
        }

        private void InitializeControls()
        {
            // Library tab
            _libraryControl = new LibraryControl(_libraryViewModel, _musicsViewModel);
            _libraryControl.Dock = DockStyle.Fill;
            tabLibrary.Controls.Add(_libraryControl);

            // Musics tab
            _musicsControl = new MusicsControl(_musicsViewModel, _playerViewModel);
            _musicsControl.Dock = DockStyle.Fill;
            tabMusics.Controls.Add(_musicsControl);

            // Artists tab
            _artistsControl = new ArtistsControl(_artistsViewModel);
            _artistsControl.Dock = DockStyle.Fill;
            tabArtists.Controls.Add(_artistsControl);

            // Albums tab
            _albumsControl = new AlbumsControl(_albumsViewModel);
            _albumsControl.Dock = DockStyle.Fill;
            tabAlbums.Controls.Add(_albumsControl);

            // Server tab
            _serverControl = new ServerControl(_serverViewModel);
            _serverControl.Dock = DockStyle.Fill;
            tabServer.Controls.Add(_serverControl);

            // Status
            _libraryViewModel.StatusChanged += (s, status) => UpdateStatus(status);
        }

        private void LoadData()
        {
            _musicsViewModel.ReloadMusics();
            _artistsViewModel.ReloadArtists();
            _albumsViewModel.ReloadAlbums();
        }

        private void UpdateStatus(string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateStatus), status);
                return;
            }
            statusLabel.Text = status;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _serverViewModel.Dispose();
            _playerViewModel.Dispose();
            _musicsViewModel.Dispose();
            _artistsViewModel.Dispose();
            _albumsViewModel.Dispose();
            _libraryViewModel.Dispose();
            base.OnFormClosing(e);
        }
    }
}
