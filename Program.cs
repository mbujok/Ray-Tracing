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