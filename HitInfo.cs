namespace RayTracing1;

public struct HitInfo
{
    public Vector3 Position;
    public Vector3 Normal;
    public float T;
    public bool FrontFace;
    public Material Mat;

    public void SetFaceNormal(Ray r, Vector3 outwardNormal)
    {
        float dot_product = Vector3.Dot(r.Direction, outwardNormal);
        if (dot_product < 0)
        {
            FrontFace = true;
            Normal = outwardNormal;
        }
        else
        {
            FrontFace = false;
            Normal = -outwardNormal;
        }
    }
}