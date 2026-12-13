using System.Drawing;

namespace TacticalGame.WinForms;

public class SpriteAnimation
{
    public Image[] Frames { get; }
    public int CurrentFrame { get; set; }
    public bool IsPlaying { get; set; }

    public SpriteAnimation(Image[] frames)
    {
        Frames = frames;
    }

    public void Start() => IsPlaying = true;
    public void Stop() => IsPlaying = false;

    public void Update()
    {
        if (!IsPlaying || Frames.Length == 0) return;
        CurrentFrame = (CurrentFrame + 1) % Frames.Length;
    }

    // Нарезка одной строки из спрайт-листа
    public static Image[] SliceRow(string filePath, int rowIndex, int frameWidth, int frameHeight, int frameCount)
    {
        using var fullImage = Image.FromFile(filePath);
        var frames = new List<Image>();

        for (int i = 0; i < frameCount; i++)
        {
            int x = i * frameWidth;
            int y = rowIndex * frameHeight;

            if (x + frameWidth > fullImage.Width || y + frameHeight > fullImage.Height) break;

            var rect = new Rectangle(x, y, frameWidth, frameHeight);
            frames.Add(new Bitmap(fullImage).Clone(rect, fullImage.PixelFormat));
        }
        return frames.ToArray();
    }
}