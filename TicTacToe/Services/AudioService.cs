
using System.Text.Json;
using Plugin.Maui.Audio;
using TicTacToe.Models;
using TicTacToe.Services;
using TicTacToe.Views;

namespace TicTacToe.Services;

public class AudioService : IDisposable
{
    private readonly IAudioManager _audioManager;
    private IAudioPlayer? _player;
    private Stream? _currentStream;
    private readonly Random _random = new();

    public List<Track> Tracks { get; private set; } = [];
    public Track? CurrentTrack { get; private set; }

    public bool IsPlaying => _player?.IsPlaying ?? false;
    public double Volume
    {
        get => _player?.Volume ?? 0.5;
        set
        {
            if (_player is not null)
                _player.Volume = Math.Clamp(value, 0, 1);
        }
    }

    public double CurrentPosition => _player?.CurrentPosition ?? 0;
    public double Duration => _player?.Duration ?? 0;
    public bool CanSeek => _player?.CanSeek ?? false;

    public event EventHandler? StateChanged;

    public AudioService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public async Task InitializeAsync()
    {
        if (Tracks.Count > 0)
            return;

        await using var stream =
            await FileSystem.OpenAppPackageFileAsync("Audio/tracks.json");

        Tracks = await JsonSerializer.DeserializeAsync<List<Track>>(stream)
            ?? [];
    }

    public async Task PlayTrackAsync(Track track)
    {
        await InitializeAsync();

        _player?.Stop();
        _player?.Dispose();
        _player = null;

        if (_currentStream is not null)
        {
            await _currentStream.DisposeAsync();
            _currentStream = null;
        }

        _currentStream =
            await FileSystem.OpenAppPackageFileAsync(track.AssetPath);

        _player = _audioManager.CreatePlayer(_currentStream);
        _player.Volume = 0.5;
        _player.PlaybackEnded += OnPlaybackEnded;

        CurrentTrack = track;
        _player.Play();

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task PlayRandomAsync(string category)
    {
        await InitializeAsync();

        var categoryTracks = Tracks
            .Where(track => track.Category.Equals(
                category,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (categoryTracks.Count == 0)
            return;

        var track = categoryTracks[_random.Next(categoryTracks.Count)];
        await PlayTrackAsync(track);
    }

    public void TogglePlayback()
    {
        if (_player is null)
            return;

        if (_player.IsPlaying)
            _player.Pause();
        else
            _player.Play();

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task NextAsync()
    {
        if (Tracks.Count == 0)
            await InitializeAsync();

        if (Tracks.Count == 0)
            return;

        var index = CurrentTrack is null
            ? -1
            : Tracks.IndexOf(CurrentTrack);

        var nextIndex = (index + 1) % Tracks.Count;
        await PlayTrackAsync(Tracks[nextIndex]);
    }

    public async Task PreviousAsync()
    {
        if (Tracks.Count == 0)
            await InitializeAsync();

        if (Tracks.Count == 0)
            return;

        var index = CurrentTrack is null
            ? 0
            : Tracks.IndexOf(CurrentTrack);

        var previousIndex = (index - 1 + Tracks.Count) % Tracks.Count;
        await PlayTrackAsync(Tracks[previousIndex]);
    }

    public void Seek(double position)
    {
        if (_player?.CanSeek == true)
            _player.Seek(Math.Clamp(position, 0, Duration));
    }

    public void Stop()
    {
        _player?.Stop();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnPlaybackEnded(object? sender, EventArgs e)
    {
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        if (_player is not null)
        {
            _player.PlaybackEnded -= OnPlaybackEnded;
            _player.Dispose();
            _player = null;
        }

        _currentStream?.Dispose();
        _currentStream = null;
    }
}
