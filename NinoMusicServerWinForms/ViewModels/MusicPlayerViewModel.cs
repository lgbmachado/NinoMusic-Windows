using System;
using NAudio.Wave;
using NinoMusicServer.Models;

namespace NinoMusicServer.ViewModels
{
    public class MusicPlayerViewModel : IDisposable
    {
        public event EventHandler? PlaybackStateChanged;
        public event EventHandler<TimeSpan>? PositionChanged;

        private IWavePlayer? _wavePlayer;
        private AudioFileReader? _audioFileReader;
        private Music? _currentMusic;
        private System.Threading.Timer? _positionTimer;

        public Music? CurrentMusic => _currentMusic;
        public bool IsPlaying => _wavePlayer?.PlaybackState == PlaybackState.Playing;
        public TimeSpan CurrentPosition => _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
        public TimeSpan TotalDuration => _audioFileReader?.TotalTime ?? TimeSpan.Zero;

        public void PlayMusic(Music music)
        {
            Stop();

            try
            {
                _currentMusic = music;
                _audioFileReader = new AudioFileReader(music.FilePath);
                _wavePlayer = new WaveOutEvent();
                _wavePlayer.Init(_audioFileReader);
                _wavePlayer.Play();

                StartPositionTimer();
                PlaybackStateChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao tocar música: {ex.Message}");
            }
        }

        public void Pause()
        {
            _wavePlayer?.Pause();
            StopPositionTimer();
            PlaybackStateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Resume()
        {
            _wavePlayer?.Play();
            StartPositionTimer();
            PlaybackStateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Stop()
        {
            StopPositionTimer();
            _wavePlayer?.Stop();
            _wavePlayer?.Dispose();
            _audioFileReader?.Dispose();
            _wavePlayer = null;
            _audioFileReader = null;
            PlaybackStateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetVolume(float volume)
        {
            if (_wavePlayer != null)
            {
                _wavePlayer.Volume = Math.Clamp(volume, 0f, 1f);
            }
        }

        public void Seek(TimeSpan position)
        {
            if (_audioFileReader != null)
            {
                _audioFileReader.CurrentTime = position;
                PositionChanged?.Invoke(this, position);
            }
        }

        private void StartPositionTimer()
        {
            _positionTimer = new System.Threading.Timer(_ =>
            {
                PositionChanged?.Invoke(this, CurrentPosition);
            }, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(100));
        }

        private void StopPositionTimer()
        {
            _positionTimer?.Dispose();
            _positionTimer = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
