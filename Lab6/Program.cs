namespace Lab6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Nullable types
            //Task1
            int? number = null;
            Console.WriteLine(number.HasValue ? number.Value.ToString():"value");


            //Task2
            Console.WriteLine(NullableHelper.Sum(0, 5));


             //Task3
            Console.WriteLine(ExamHelper.CheckResult(null));
            Console.WriteLine(ExamHelper.CheckResult(80));
            Console.WriteLine(ExamHelper.CheckResult(100));


            //Task4
            List<Customer> customers = new List<Customer>
            {
                new Customer("Mark", "Brown", 25),
                new Customer("Jane", "Swift", 30),
                new Customer("Alex", "Johnson",34),
                new Customer("David", "Malan", 40),
                new Customer("Jeniffer", "Swift", 22),

            };

            var knownAge = customers.Where(c=> c.Age.HasValue);
            Console.WriteLine("KnownAge Count" + knownAge.Count());
            Console.WriteLine("Null age count"+customers.Count(c=>!c.Age.HasValue));
            Console.WriteLine("Average of age" + knownAge.Average(c => c.Age));


            //Exception Handling 
            //Task1
            Console.WriteLine("Enter first number");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number");
            int num2 = int.Parse(Console.ReadLine());
            try
            {
                Console.WriteLine(number / 0);
            }
            catch
            {
                throw new DivideByZeroException();
            }

            //Task2
            Console.WriteLine("Enter a number");
            try
            {
                int age = int.Parse("abc");
            }
            catch
            {
                throw new FormatException();
                Console.WriteLine("Format texception");
            }
            finally
            {
                Console.WriteLine("Done");
            }

            //Task3


            
    }
}
