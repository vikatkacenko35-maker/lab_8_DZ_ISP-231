using MyApp.Models;

namespace lab_8_DZ_ISP_231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Car car = new Car("BMW", "TUTU", 1990, 120);
            car.PrintInfo();
            Car car1 = new Car("fgh", "tytg", 4567, 23);
            car1.PrintInfo();
            //2
            User user = new User("Vika", "email", true);
            user.PrintInfo();
            //3
            ValueChecker checker = new ValueChecker();
            checker.CheckType(5);
            checker.CheckType("fgjhg");
            //4
            //System.Console.WriteLine("Hello"); Проблема возникает из-за конфликта имен между созданным классом System и пространством имен System 
            global::System.Console.WriteLine("hello");
            //5
            Point point = new Point(10,10);
            Point point1 = new Point(15,15);
            Point point2 = new Point(5,5);
            Rectangle rectangle = new(20, 15, point);
            rectangle.CalculatePerimeter();
            rectangle.CalculateArea();
            rectangle.ContainsPoint(point1);
            rectangle.ContainsPoint(point2);
        }
    }
}
