namespace RayTracing1;

public class Plane : IHittable
{
    public Vector3 Point { get; set; }
    public Vector3 Normal { get; set; }
    
    public Material Mat { get; set; }

    public Plane(Vector3 point, Vector3 normal)
    {
        Point = point;
        normal.Normalize();
        Normal = normal;
    }
    public bool Hit(Ray ray, float tMin, float tMax, out HitInfo hitInfo)
    {
        float denom = Vector3.Dot(Normal, ray.Direction);
        hitInfo = new HitInfo();
        if (MathF.Abs(denom) < 1e-6f)
        {
            return false;
        }
        float t = Vector3.Dot(Point - ray.Origin, Normal) / denom;
        if (t <= tMin || t >= tMax)
        {
            return false;
        }

        hitInfo.T = t;
        hitInfo.Position = ray.At(t);
        hitInfo.SetFaceNormal(ray, Normal);
        hitInfo.Mat = Mat;
        return true;
    }
    
    public Plane(Vector3 point, Vector3 normal, Material mat)
    {
        Point = point;
        normal.Normalize();
        Normal = normal;
        Mat = mat;
    }
}