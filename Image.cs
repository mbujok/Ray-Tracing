using System.Text;
namespace RayTracing1;

public class Image
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    private Vector3[,] Pixels;

    public Image(int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = new Vector3[Width, Height];
    }
    public Vector3 this[int x, int y]
    {
        get
        {
            return Pixels[x, y];
        }
        set
        {
            Pixels[x, y] = value;
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("P3");
        sb.AppendLine($"{Width} {Height}");
        sb.AppendLine("255");
        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                Vector3 pixel = this[j, i];
                int r = (int)Math.Clamp(pixel.X * 255f, 0f, 255f);
                int g = (int)Math.Clamp(pixel.Y * 255f, 0f, 255f);
                int b = (int)Math.Clamp(pixel.Z * 255f, 0f, 255f);
                sb.Append($"{r} {g} {b} ");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}