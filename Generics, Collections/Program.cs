using System.Collections;

namespace Generics__Collections;

class Program
{
    static void Main(string[] args)
    {
        // Storage<int> intStorage = new Storage<int>();
        // intStorage.SetData(42);
        // System.Console.WriteLine(intStorage.GetData());


        // Storage<string> stringStorage = new Storage<string>();
        // stringStorage.SetData("Hello, Generics!");
        // System.Console.WriteLine(stringStorage.GetData());

        // Storage<bool> boolStorage = new Storage<bool>();
        // boolStorage.SetData(true);

        // boolStorage.Print(12);
        // boolStorage.Print("123");
        // boolStorage.Print(45.67d);
        // boolStorage.Print(true);

        // System.Console.WriteLine(boolStorage.GetData());

        // Student<int, string> student1 = new Student<int, string>(123, null);
        // System.Console.WriteLine($"Student 1: ID = {student1.MyProperty1}, Name = {student1.MyProperty2}");

        // Animal<bool> dog = new Animal<bool>();
        // dog.Name = true;
        // System.Console.WriteLine($"Dog's name is: {dog.GetName()}");
        // dog.Name = "Buddy";
        // System.Console.WriteLine($"Dog's name is: {dog.GetName()}");

        // Factory<Person> personFactory = new Factory<Person>();
        // Person person = personFactory.CreateInstance();
        // person.Name = "Alice";
        // System.Console.WriteLine($"Person's name is: {person.Name}");


        // Garage<Car> carGarage = new Garage<Car>();
        // Garage<Moto> motoGarage = new Garage<Moto>();
        // Garage<int> vehicleGarage = new Garage<int>();
        // Garage<string> vehicleGarage = new Garage<int>();
        // Garage<Exception> vehicleGarage = new Garage<Exception>();

        //Non Generic Collections
        // ArrayList arrayList = new ArrayList();
        // arrayList.Add(1);
        // arrayList.Add("Hello");
        // arrayList.Add(3.14);
        // arrayList.Add(true);

        // foreach (var item in arrayList)
        // {
        //     System.Console.WriteLine(item);
        // }


        // Hashtable hashtable = new Hashtable();
        // hashtable.Add(1, "One");
        // hashtable.Add("Two", 2);
        // hashtable.Add(3.0, true);
        // hashtable.Add(true, "Three");
        // foreach (DictionaryEntry item in hashtable)
        // {
        //     System.Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
        // }

        // Stack stack = new Stack();
        // stack.Push(1);
        // stack.Push("Hello");
        // stack.Push(3.14);
        // stack.Push(true);
        // stack.Pop();

        // foreach (var item in stack)
        // {
        //     System.Console.WriteLine(item);
        // }


        // Queue queue = new Queue();
        // queue.Enqueue("Rashad");
        // queue.Enqueue("Aysel");

        // Console.WriteLine(queue.Dequeue()); // Rashad


        //Generic Collections
        // List<int> numbers = new List<int>();
        // numbers.Add(1);
        // numbers.Add(2);
        // numbers.Add(3);
        // numbers.Add(3);
        // numbers.Add(3);
        // numbers.Add(6);
        // numbers.RemoveAt(numbers.Count - 1);
        // numbers.Remove(numbers.LastIndexOf(3));
        // System.Console.WriteLine(numbers.Contains(2));
        // System.Console.WriteLine(numbers.Contains(10));
        // // numbers.Add("4"); // This line will cause a compile-time error


        // foreach (var number in numbers)
        // {
        //     System.Console.WriteLine(number);
        // }


        // Dictionary<string, int> ages = new Dictionary<string, int>();


        // ages.Add("Nihad", 60);
        // ages.Add("Aysel", 55);
        // ages["Rashad"] = 65; // Using indexer to add a new
        // // ages.Clear(); // Remove all entries
        // foreach (var item in ages)
        // {
        //     System.Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
        // }



        // SortedList<int, string> sorted = new SortedList<int, string>();
        // sorted.Add(2, "B");
        // sorted.Add(2, "A");
        // sorted.Add(2, "D");
        // sorted.Add(3, "C");

        // foreach (var item in sorted)
        //     Console.WriteLine($"{item.Key} - {item.Value}");


    }
}
