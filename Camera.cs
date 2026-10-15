namespace RayTracing1;

public class Camera
{
    private float _fov = 90.0f; // Private field with default value
    public float Fov 
    { 
        get => _fov; 
        set 
        { 
            _fov = value; 
            Recalculate(); // Recalculate other parameters on change
        } 
    }

    private float _aspectRatio = (16.0f / 9.0f);
    public float AspectRatio
    {
        get => _aspectRatio;
        set
        {
            _aspectRatio = value;
            Recalculate();
        }
    }

    private int _imageWidth = 1280;
    public int ImageWidth
    {
        get => _imageWidth;
        set
        {
            _imageWidth = value;
            Recalculate();
        }
    }

    private Vector3 _position = new Vector3(0, 0, 0);
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            Recalculate();
        }
    }

    private Vector3 _target = new Vector3(0, 0, -1);
    public Vector3 Target
    {
        get => _target;
        set
        {
            _target = value;
            Recalculate();
        }
    }

    private int _imageHeight;
    private Vector3 _pixelDu;
    private Vector3 _pixelDv;
    private Vector3 _viewportCorner;

    public Camera()
    {
        Recalculate();
    }

    private void Recalculate()
    {
        _imageHeight = (int)(ImageWidth / AspectRatio);
        float theta = Fov * MathF.PI / 180.0f;
        float h = MathF.Tan(theta / 2.0f);
        float distanceToViewport = (Position - Target).Length();
        float viewportHeight = 2.0f * h * distanceToViewport;
        float viewportWidth = viewportHeight * AspectRatio;
        Vector3 w = Position - Target;
        w.Normalize();
        Vector3 u = Vector3.Cross(new Vector3(0, 1, 0), w);
        u.Normalize();
        Vector3 v = Vector3.Cross(w, u);
        Vector3 viewportU = u * viewportWidth;
        Vector3 viewportV = -v * viewportHeight;
        _pixelDu = viewportU / ImageWidth;
        _pixelDv = viewportV / _imageHeight;
        _viewportCorner = Position - (w * distanceToViewport) - viewportU / 2.0f - viewportV / 2.0f;
        _viewportCorner += (_pixelDu + _pixelDv) * 0.5f;
    }

    private Vector3 RayColor(Ray ray, int depth, IHittable world)
    {
        if(depth <= 0) 
            return new Vector3(0, 0, 0);
        if (!world.Hit(ray, 0.001f, float.PositiveInfinity, out HitInfo hitInfo))
            return new Vector3(0, 0, 0);
        Vector3 emitted = hitInfo.Mat.Emit();
        if(hitInfo.Mat.Scatter( in ray, ref hitInfo, out Vector3 attenuation, out Ray scattered))
            return emitted + attenuation * RayColor(scattered, depth - 1, world);
        return emitted;
    }
    public Image Render(IHittable world)
    {
        Image image = new Image(ImageWidth, _imageHeight);
        for (int i = 0; i < ImageWidth; i++)
        {
            for (int j = 0; j < _imageHeight; j++)
            {
                Vector3 pixelCenter = _viewportCorner + (_pixelDu * i) + (_pixelDv * j);
                Vector3 rayDirection = pixelCenter - Position;
                Ray ray = new Ray(Position, rayDirection);
                image[i, j] = RayColor(ray, MaxDepth, world);
            }
        }
        return image;
    }

    public int MaxDepth { get; set; } = 50;
    public int SamplesPerPixel { get; set; } = 100;
    
    /*public Image Render(IHittable world)
    {
        Image image = new Image(ImageWidth, _imageHeight);

        for (int i = 0; i < ImageWidth; i++)
        {
            for (int j = 0; j < _imageHeight; j++)
            {
                Vector3 colorSum = new Vector3(0, 0, 0);

                for (int s = 0; s < SamplesPerPixel; s++)
                {
                    float offsetX = (float)(Random.Shared.NextDouble() - 0.5);
                    float offsetY = (float)(Random.Shared.NextDouble() - 0.5);

                    Vector3 pixelCenter = _viewportCorner
                                          + _pixelDu * (i + offsetX)
                                          + _pixelDv * (j + offsetY);

                    Vector3 rayDirection = pixelCenter - Position;
                    Ray ray = new Ray(Position, rayDirection);

                    colorSum += RayColor(ray, MaxDepth, world);
                }

                image[i, j] = colorSum / SamplesPerPixel;
            }
        }

        return image;
    }*/

}