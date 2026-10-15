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
}