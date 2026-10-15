namespace RayTracing1;

public class EmissiveMaterial : Material
{
    public Vector3 Color { get; set; }

    public EmissiveMaterial(Vector3 color) : base()
    {
        Color = color;
    }
    public override bool Scatter(in Ray rIn, ref HitInfo hitInfo, out Vector3 attenuation, out Ray scattered)
    {
        attenuation = default;
        scattered = default;
        return false;
    }
    public override Vector3 Emit()
    {
        return Color;
    }
}