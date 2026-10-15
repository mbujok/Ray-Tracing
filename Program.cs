 using RayTracing1;
 
 Image image = new Image(1920,1080);
 for (int i = 0; i < image.Height; i++)
 {
     for (int j = 0; j < image.Width; j++)
     {
         float r = (float)i / image.Width;
         float g = (float)j / image.Height;
         float b = 0.05f;
         image[j, i] = new Vector3(r, g, b);
     }
 }
 Console.WriteLine(image);
 Scene scene = new Scene();
 Sphere sphere = new Sphere(new Vector3(0f, 0f, -1f),0.5f);
 Plane plane = new Plane(new Vector3(0f, -0.5f, 0f),new Vector3(0, 1, 0));
 scene.Add(sphere);
 scene.Add(plane);
 Camera camera = new Camera();
 camera.Position=new Vector3(0, 0, 1);
 camera.Target = new Vector3(0, 0, -1);
 IHittable world = scene;
 camera.Render(world);
 Console.Write(image);