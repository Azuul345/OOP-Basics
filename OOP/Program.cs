namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car audi = new Car("A3", "Audi", false);
            Car bmw = new Car("i7", "BMW", true);

            //Console.WriteLine($"Brand is {audi.Brand}");
            //Console.WriteLine($"Brand is {bmw.Brand}");


            Customer earl = new Customer("Earl");
            Customer frank = new Customer("Frank", "Sesame street", "07071254");
            Customer c = new Customer();

            c.SetDetails("Luffy", "New world", "0751981");
            Console.WriteLine($"Custumer name: {c.Name}, Adress: {c.Address}");

            Customer z = new Customer();
            z.SetDetails("Zorro", "New world");
            //audi.Drive();
            //bmw.Drive();

            Console.WriteLine($"Total cars: {Car.NumberOfCars}");

            earl.GetDetails();
            frank.GetDetails();
            c.GetDetails();
            z.GetDetails();

            //int cid = c.Id;
            Console.WriteLine($"{c.Name} ID is: {c.Id}");
            Console.ReadKey();
        }
    }
}
