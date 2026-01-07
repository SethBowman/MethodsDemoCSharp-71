namespace MethodsDemoCSharp_71;

class Program
{
    //Create methods here
    
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        string userInput = Console.ReadLine();
        Console.WriteLine(userInput);
        
        //Call your method (using it)
        Console.WriteLine("Please give me your name:");
        // string userName = Console.ReadLine();
        // GetUserName(userName);
        GetUserName("John");

        int sum = AddInts(2, 2);
        Console.WriteLine(sum);
    }
    
    //Create methods here
    
    //Method definition
    //access modifier - return type - method name (PascalCasing) - parameter list - scope/body
    public static void GetUserName(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    public static int AddInts(int numOne, int numTwo)
    {
       //int sum = numOne + numTwo;
       return numOne + numTwo;
    }
}