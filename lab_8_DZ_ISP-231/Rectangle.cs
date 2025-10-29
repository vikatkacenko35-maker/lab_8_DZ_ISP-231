using System.Drawing;

public struct Point
{
     public int X {  get; set; } 
     public int Y { get; set; }
     public Point(int x, int y) { X = x; Y = y; }
        
}
internal class Rectangle
{
    int Width { get; set; }
    int Height { get; set; }
    Point Position { get; set; }
    public Rectangle(int width, int height, Point position)
    {
        Width = width;
        Height = height;
        Position = position;
    }

    public void CalculateArea()
    {
        Console.WriteLine($"S = {Width * Height}");
    }
    public void CalculatePerimeter()
    {
        Console.WriteLine($"P = {(Width + Height)*2}");
    }
    public void ContainsPoint(Point point)
    {
        if( point.X >= Position.X &&
              point.X <= Position.X + Width &&
              point.Y >= Position.Y &&
              point.Y <= Position.Y + Height)
        {
            Console.WriteLine("Inside - True");
        }
        else { Console.WriteLine("False"); }
    }
}

