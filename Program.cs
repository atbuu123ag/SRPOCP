using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
            Console.WriteLine($"Area of the circle with radius {5}: {shape.Area()}");
            IShape square = new Square(4);
            Console.WriteLine($"Area of the square with side {4}: {square.Area()}");
            IShape triangle = new Triangle(3, 6);
            Console.WriteLine($"Area of the triangle with base {3} and height {6}: {triangle.Area()}");
            IShape rectangle = new Retangle(4, 5);
            Console.WriteLine($"Area of the rectangle with width {4} and height {5}: {rectangle.Area()}");
            Console.WriteLine("-------------------------------");
            ILogger filelogger = new FileLogger();
            Logger logger = new Logger(filelogger);
            logger.Log("This is a log message to file.");

            ILogger logger1 = new DatabaseLogger();
            Logger dbLogger = new Logger(logger1);
            dbLogger.Log("This is a log message to database.");
            Console.WriteLine("-------------------------------");

            IPaymentProcessor momoPayment = new MomoPayment();
            PaymentGateway momoGateway = new PaymentGateway(momoPayment);
            momoGateway.ProcessPayment(100.00m);
            IPaymentProcessor paypalPayment = new PayPalPayment();
            PaymentGateway paypalGateway = new PaymentGateway(paypalPayment);
            paypalGateway.ProcessPayment(250.00m);
        }
    }
}
