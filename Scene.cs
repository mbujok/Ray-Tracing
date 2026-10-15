namespace RayTracing1;
using System.Collections.Generic;

public class Scene : IHittable
{
    public List<IHittable> Objects { get; } = new List<IHittable>();
    public void Add(IHittable obj) => Objects.Add(obj);
    public bool Hit(Ray ray, float tMin, float tMax, out HitInfo hitInfo)
    {
        hitInfo = new HitInfo();
        bool hitAnything = false;
        foreach (IHittable obj in (Objects))
        {
            if (obj.Hit(ray, tMin, tMax, out HitInfo tempInfo))
            {
                hitAnything = true;
                tMax = tempInfo.T;
                hitInfo = tempInfo;
            }  
        }
        return hitAnything;
    }
}