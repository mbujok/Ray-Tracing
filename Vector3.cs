namespace RayTracing1;

public struct Vector3
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }

    public Vector3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override string ToString()
    {
        return $"{X} {Y} {Z}";
    }

    public static Vector3 operator -(Vector3 u) => new Vector3(-u.X, -u.Y, -u.Z);
    public static Vector3 operator +(Vector3 u, Vector3 v) => new Vector3(u.X + v.X, u.Y + v.Y, u.Z + v.Z);
    public static Vector3 operator -(Vector3 u, Vector3 v) => new Vector3(u.X - v.X, u.Y - v.Y, u.Z - v.Z);
    public static Vector3 operator *(Vector3 u, float scalar) => new Vector3(u.X * scalar, u.Y * scalar, u.Z * scalar);

    public static Vector3 operator /(Vector3 u, float scalar)
    {
        if (scalar == 0f)
            throw new DivideByZeroException("Cannot divide by 0");
        return u * (1 / scalar);
    }

    public static Vector3 operator *(Vector3 u, Vector3 v) => new Vector3(u.X * v.X, u.Y * v.Y, u.Z * v.Z);

    public float LengthSquared()
    {
        return X * X + Y * Y + Z * Z;
    }

    public float Length()
    {
        return MathF.Sqrt(LengthSquared());
    }

    public static float Dot(Vector3 u, Vector3 v)
    {
        return (u.X * v.X) + (u.Y * v.Y) + (u.Z * v.Z);
    }

    public static Vector3 Cross(Vector3 u, Vector3 v)
    {
        return new Vector3(u.Y * v.Z - u.Z * v.Y, u.Z - v.X - u.X * v.Z, u.X * v.Y - u.Y * v.X);
    }

    public void Normalize()
    {
        this = this / Length();
    }

    public bool NearZero()
    {
        if (MathF.Abs(X) < 1e-8f && MathF.Abs(Y) < 1e-8f && MathF.Abs(Z) < 1e-8f)
            return true;
        return false;
    }

    public static Vector3 RandomInUnitSphere()
    {
        while (true)
        {
            float x = (float)(Random.Shared.NextDouble() * 2 - 1);
            float y = (float)(Random.Shared.NextDouble() * 2 - 1);
            float z = (float)(Random.Shared.NextDouble() * 2 - 1);
            Vector3 v = new Vector3(x, y, z);
            if (v.LengthSquared() < 1f)
                return v;
        }
    }

    public static Vector3 RandomUnitVector()
    {
        while (true)
        {
            Vector3 v = RandomInUnitSphere();
            if (!v.NearZero())
            {
                v.Normalize();
                return v;
            }
        }
    }
}