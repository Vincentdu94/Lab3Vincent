namespace Lab3Vincent;

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car("Toyota", "Supra");
        Car car2 = new Car("BMW", "M3");

        car1.ShowInfo();
        Console.WriteLine();
        car2.ShowInfo();
    }
}