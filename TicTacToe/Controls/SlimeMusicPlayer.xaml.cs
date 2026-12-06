
using Microsoft.Maui.Graphics;

namespace TicTacToe.Controls;

public partial class SlimeMusicPlayer : ContentView
{
    private readonly SlimeDrawable _drawable = new();
    private double _startX;
    private double _startY;
    private bool _isDragging;

    public SlimeMusicPlayer()
    {
        InitializeComponent();

        BlobCanvas.Drawable = _drawable;

        var panGesture = new PanGestureRecognizer();
        panGesture.PanUpdated += OnPanUpdated;
        BlobCanvas.GestureRecognizers.Add(panGesture);

        HorizontalOptions = LayoutOptions.End;
        VerticalOptions = LayoutOptions.Center;
        Margin = new Thickness(0, 0, 18, 0);

        Dispatcher.StartTimer(
            TimeSpan.FromMilliseconds(33),
            () =>
            {
                if (!_isDragging)
                {
                    _drawable.Pulse += 0.045f;
                    BlobCanvas.Invalidate();
                }

                return true;
            });
    }

    private void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _isDragging = true;
                _startX = TranslationX;
                _startY = TranslationY;
                _drawable.StretchX = 0;
                _drawable.StretchY = 0;
                BlobCanvas.ScaleTo(1.12, 100, Easing.CubicOut);
                break;

            case GestureStatus.Running:
                double maxX = Parent is VisualElement parent
                    ? Math.Max(0, parent.Width - Width - 36)
                    : 500;

                double maxY = Parent is VisualElement parentY
                    ? Math.Max(0, parentY.Height / 2 - Height)
                    : 300;

                TranslationX = Math.Clamp(
                    _startX + e.TotalX,
                    -maxX,
                    0);

                TranslationY = Math.Clamp(
                    _startY + e.TotalY,
                    -maxY,
                    maxY);

                _drawable.StretchX = (float)Math.Clamp(e.TotalX / 100, -1, 1);
                _drawable.StretchY = (float)Math.Clamp(e.TotalY / 100, -1, 1);

                BlobCanvas.Invalidate();
                break;

            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                _isDragging = false;
                _drawable.StretchX = 0;
                _drawable.StretchY = 0;

                BlobCanvas.ScaleTo(1, 450, Easing.SpringOut);
                BlobCanvas.Invalidate();
                break;
        }
    }
}

public sealed class SlimeDrawable : IDrawable
{
    public float StretchX { get; set; }
    public float StretchY { get; set; }
    public float Pulse { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float centerX = dirtyRect.Width / 2;
        float centerY = dirtyRect.Height / 2;
        float radius = Math.Min(dirtyRect.Width, dirtyRect.Height) * 0.37f;

        float stretchLength = MathF.Sqrt(
            StretchX * StretchX + StretchY * StretchY);

        float directionX = stretchLength > 0.01f
            ? StretchX / stretchLength
            : 0;

        float directionY = stretchLength > 0.01f
            ? StretchY / stretchLength
            : 0;

        float strength = Math.Clamp(stretchLength, 0, 1);

        PathF path = new();

        const int segments = 72;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * MathF.PI * 2 / segments;

            float dx = MathF.Cos(angle);
            float dy = MathF.Sin(angle);

            float directionalStretch =
                dx * directionX + dy * directionY;

            float organic =
                1
                + 0.035f * MathF.Sin(angle * 3 + Pulse)
                + 0.018f * MathF.Cos(angle * 5 - Pulse * 0.7f);

            float deformation =
                1 + directionalStretch * strength * 0.34f;

            float crossSquash =
                1 - strength * 0.12f;

            float x = centerX + dx * radius * organic * deformation;
            float y = centerY + dy * radius * organic * deformation * crossSquash;

            if (i == 0)
                path.MoveTo(x, y);
            else
                path.LineTo(x, y);
        }

        path.Close();

        canvas.FillColor = Color.FromArgb("#123C68");
        canvas.FillEllipse(
            centerX - radius * 0.88f,
            centerY - radius * 0.72f + 5,
            radius * 1.9f,
            radius * 1.8f);

        canvas.FillColor = Color.FromArgb("#36BDEB");
        canvas.FillPath(path);

        canvas.StrokeColor = Color.FromArgb("#A8F0FF");
        canvas.StrokeSize = 1.5f;
        canvas.DrawPath(path);

        canvas.FillColor = Color.FromArgb("#8CEBFF");
        canvas.FillEllipse(
            centerX - radius * 0.55f,
            centerY - radius * 0.55f,
            radius * 1.15f,
            radius * 0.78f);

        canvas.FillColor = Color.FromArgb("#DFFFFFFF");
        canvas.FillEllipse(
            centerX - radius * 0.43f,
            centerY - radius * 0.49f,
            radius * 0.48f,
            radius * 0.22f);

        canvas.FillColor = Color.FromArgb("#70FFFFFF");
        canvas.FillEllipse(
            centerX + radius * 0.32f,
            centerY + radius * 0.22f,
            radius * 0.2f,
            radius * 0.12f);
    }
}
