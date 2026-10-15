namespace RayTracing1;

public abstract class Material
{
    //abstract
    public abstract bool Scatter(in Ray rIn, ref HitInfo hitInfo, out Vector3 attenuation, out Ray scattered);

    //virtual,default return
    public virtual Vector3 Emit()
    {
        return new Vector3(0, 0, 0);
    }
}