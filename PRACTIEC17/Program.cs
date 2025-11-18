class Program
{
    static void Main()
    {
        Console.WriteLine("\n");
        var c1 = new Color(228, 14, 0);
        var c2 = c1;
        c2.R = 100;
        Console.WriteLine(c1);
        Console.WriteLine(c2);


        Console.WriteLine("\n");
        var order1 = new Order { Id = 1771, Total = 1300.50m };
        var order2 = order1;
        order2.Total = 2000.00m;
        Console.WriteLine(order1.Total);

        Console.WriteLine("\n");
        var f = new File { Permissions = FileAccess.Read | FileAccess.Write };
        Console.WriteLine(f.CanRead());
        Console.WriteLine(f.CanWrite());

        Console.WriteLine("\n");
        var w1 = new Weather { City = "Париш", Temperature = 18.7 };
        var w2 = new Weather { City = "Прага", Temperature = null };
        Console.WriteLine(w1);
        Console.WriteLine(w2);
        Console.WriteLine(w2.Temperature ?? -666);

        Console.WriteLine("\n");
        var emp = new Employee
        {
            Name = "аббабаббвбавбавбабвавабвбаваббвабавбва",
            HireDate = new DateTime(2020, 3, 15),
            Status = EmploymentStatus.Active
        };
        Console.WriteLine(emp.GetYearsWorked());
        emp.HireDate = null;
        Console.WriteLine(emp.GetYearsWorked());
        Console.WriteLine(emp);
    }
}