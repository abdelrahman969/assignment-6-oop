

//--------------------------------Question #01----------------------------------

//using System;
//public class Point3D : ICloneable
//{
//    private double x;
//    private double y;
//    private double z;

//    public double X
//    {
//        get => x;
//        set => x = value;
//    }

//    public double Y
//    {
//        get => y;
//        set => y = value;
//    }

//    public double Z
//    {
//        get => z;
//        set => z = value;
//    }

//    public Point3D() : this(0, 0, 0)
//    {
//    }

//    public Point3D(double x) : this(x, 0, 0)
//    {
//    }

//    public Point3D(double x, double y) : this(x, y, 0)
//    {
//    }

//    public Point3D(double x, double y, double z)
//    {
//        X = x;
//        Y = y;
//        Z = z;
//    }

//    public override string ToString()
//    {
//        return $"Point Coordinates: ({X}, {Y}, {Z})";
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj == null || GetType() != obj.GetType())
//            return false;

//        Point3D other = (Point3D)obj;
//        return X == other.X && Y == other.Y && Z == other.Y;
//    }

//    public override int GetHashCode()
//    {
//        return HashCode.Combine(X, Y, Z);
//    }

//    public static bool operator ==(Point3D p1, Point3D p2)
//    {
//        if (ReferenceEquals(p1, null) && ReferenceEquals(p2, null))
//            return true;
//        if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null))
//            return false;
//        return p1.Equals(p2);
//    }

//    public static bool operator !=(Point3D p1, Point3D p2)
//    {
//        return !(p1 == p2);
//    }

//    public object Clone()
//    {
//        return new Point3D(X, Y, Z);
//    }
//}

//class Program
//{
//    private static double ReadCoordinate(string prompt)
//    {
//        double value;
//        Console.Write(prompt);
//        while (!double.TryParse(Console.ReadLine(), out value))
//        {
//            Console.Write($"Invalid input. {prompt}");
//        }
//        return value;
//    }

//    static void Main()
//    {
//        try
//        {
//            Console.WriteLine("=== 3D Point Project Demo ===");

//            Console.WriteLine("\nEnter coordinates for Point P1:");
//            double x1 = ReadCoordinate("X: ");
//            double y1 = ReadCoordinate("Y: ");
//            double z1 = ReadCoordinate("Z: ");
//            Point3D p1 = new Point3D(x1, y1, z1);

//            Console.WriteLine("\nEnter coordinates for Point P2:");
//            double x2 = ReadCoordinate("X: ");
//            double y2 = ReadCoordinate("Y: ");
//            double z2 = ReadCoordinate("Z: ");
//            Point3D p2 = new Point3D(x2, y2, z2);

//            Console.WriteLine("\nPoint P1: " + p1.ToString());
//            Console.WriteLine("Point P2: " + p2.ToString());

//            Console.WriteLine($"\nP1 == P2: {p1 == p2}");
//            Console.WriteLine($"P1 != P2: {p1 != p2}");

//            Point3D[] points = new Point3D[]
//            {
//                (Point3D)p1.Clone(),
//                (Point3D)p2.Clone(),
//                new Point3D(5, 5, 5), 
//                new Point3D(2, 8, 3)
//            };

//            Console.WriteLine("\nOriginal Point Array:");
//            foreach (var point in points)
//            {
//                Console.WriteLine(point.ToString());
//            }

//            Array.Sort(points, (p1, p2) =>
//            {
//                int compareX = p1.X.CompareTo(p2.X);
//                if (compareX != 0)
//                    return compareX;
//                return p1.Y.CompareTo(p2.Y);
//            });

//            Console.WriteLine("\nSorted Point Array (by X then Y):");
//            foreach (var point in points)
//            {
//                Console.WriteLine(point.ToString());
//            }

//            Console.WriteLine("\nCloning Demo:");
//            Point3D clonedPoint = (Point3D)p1.Clone();
//            Console.WriteLine("Original P1: " + p1.ToString());
//            Console.WriteLine("Cloned Point: " + clonedPoint.ToString());
//            Console.WriteLine($"Original P1 == Cloned Point: {p1 == clonedPoint}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//    }
//}


//--------------------------------Question #02----------------------------------


//using System;
//public class Maths
//{
//    public static double Add(double a, double b)
//    {
//        return a + b;
//    }

//    public static double Subtract(double a, double b)
//    {
//        return a - b;
//    }

//    public static double Multiply(double a, double b)
//    {
//        return a * b;
//    }

//    public static double Divide(double a, double b)
//    {
//        if (b == 0)
//            throw new DivideByZeroException("Cannot divide by zero");
//        return a / b;
//    }
//}

//class Program
//{
//    private static double ReadNumber(string prompt)
//    {
//        double value;
//        Console.Write(prompt);
//        while (!double.TryParse(Console.ReadLine(), out value))
//        {
//            Console.Write($"Invalid input. {prompt}");
//        }
//        return value;
//    }

//    static void Main()
//    {
//        try
//        {
//            Console.WriteLine("=== Maths Operations Demo ===");

//            Console.WriteLine("\nEnter two numbers:");
//            double num1 = ReadNumber("First number: ");
//            double num2 = ReadNumber("Second number: ");

//            Console.WriteLine("\nResults:");
//            Console.WriteLine($"Add({num1}, {num2}) = {Maths.Add(num1, num2):F2}");
//            Console.WriteLine($"Subtract({num1}, {num2}) = {Maths.Subtract(num1, num2):F2}");
//            Console.WriteLine($"Multiply({num1}, {num2}) = {Maths.Multiply(num1, num2):F2}");

//            try
//            {
//                Console.WriteLine($"Divide({num1}, {num2}) = {Maths.Divide(num1, num2):F2}");
//            }
//            catch (DivideByZeroException ex)
//            {
//                Console.WriteLine($"Divide({num1}, {num2}) Error: {ex.Message}");
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//    }
//}

//--------------------------------Question #03---------------------------------------------------


//using System;

//// Part 1: Abstract Discount Class
//public abstract class Discount
//{
//    public string Name { get; set; }

//    protected Discount(string name)
//    {
//        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Discount name cannot be empty") : name;
//    }

//    public abstract decimal CalculateDiscount(decimal price, int quantity);
//}

//// Part 2: Specific Discount Classes
//public class PercentageDiscount : Discount
//{
//    private readonly decimal percentage;

//    public PercentageDiscount(decimal percentage) : base("Percentage Discount")
//    {
//        if (percentage < 0 || percentage > 100)
//            throw new ArgumentException("Percentage must be between 0 and 100");
//        this.percentage = percentage;
//    }

//    public override decimal CalculateDiscount(decimal price, int quantity)
//    {
//        if (price < 0)
//            throw new ArgumentException("Price cannot be negative");
//        if (quantity < 0)
//            throw new ArgumentException("Quantity cannot be negative");
//        return price * quantity * (percentage / 100);
//    }
//}

//public class FlatDiscount : Discount
//{
//    private readonly decimal flatAmount;

//    public FlatDiscount(decimal flatAmount) : base("Flat Discount")
//    {
//        if (flatAmount < 0)
//            throw new ArgumentException("Flat amount cannot be negative");
//        this.flatAmount = flatAmount;
//    }

//    public override decimal CalculateDiscount(decimal price, int quantity)
//    {
//        if (price < 0)
//            throw new ArgumentException("Price cannot be negative");
//        if (quantity < 0)
//            throw new ArgumentException("Quantity cannot be negative");
//        return flatAmount * Math.Min(quantity, 1);
//    }
//}

//public class BuyOneGetOneDiscount : Discount
//{
//    public BuyOneGetOneDiscount() : base("Buy One Get One Discount")
//    {
//    }

//    public override decimal CalculateDiscount(decimal price, int quantity)
//    {
//        if (price < 0)
//            throw new ArgumentException("Price cannot be negative");
//        if (quantity < 0)
//            throw new ArgumentException("Quantity cannot be negative");
//        return (price / 2) * (quantity / 2);
//    }
//}

//// Part 3: Abstract User Class and Specific User Types
//public abstract class User
//{
//    public string Name { get; set; }

//    protected User(string name)
//    {
//        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("User name cannot be empty") : name;
//    }

//    public abstract Discount GetDiscount();
//}

//public class RegularUser : User
//{
//    public RegularUser(string name) : base(name)
//    {
//    }

//    public override Discount GetDiscount()
//    {
//        return new PercentageDiscount(5);
//    }
//}

//public class PremiumUser : User
//{
//    public PremiumUser(string name) : base(name)
//    {
//    }

//    public override Discount GetDiscount()
//    {
//        return new FlatDiscount(100);
//    }
//}

//public class GuestUser : User
//{
//    public GuestUser(string name) : base(name)
//    {
//    }

//    public override Discount GetDiscount()
//    {
//        return null; 
//    }
//}

//// Part 4: Main Program
//class Program
//{

//    private static decimal ReadDecimal(string prompt)
//    {
//        decimal value;
//        Console.Write(prompt);
//        while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0)
//        {
//            Console.Write($"Invalid input. {prompt}");
//        }
//        return value;
//    }


//    private static int ReadInteger(string prompt)
//    {
//        int value;
//        Console.Write(prompt);
//        while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
//        {
//            Console.Write($"Invalid input. {prompt}");
//        }
//        return value;
//    }


//    private static User ReadUserType()
//    {
//        Console.Write("Enter user type (0=Regular, 1=Premium, 2=Guest): ");
//        int userType;
//        while (!int.TryParse(Console.ReadLine(), out userType) || userType < 0 || userType > 2)
//        {
//            Console.Write("Invalid input. Enter user type (0=Regular, 1=Premium, 2=Guest): ");
//        }

//        Console.Write("Enter user name: ");
//        string name = Console.ReadLine();
//        while (string.IsNullOrWhiteSpace(name))
//        {
//            Console.Write("Invalid input. Enter a non-empty user name: ");
//            name = Console.ReadLine();
//        }

//        return userType switch
//        {
//            0 => new RegularUser(name),
//            1 => new PremiumUser(name),
//            2 => new GuestUser(name),
//            _ => throw new InvalidOperationException("Invalid user type")
//        };
//    }

//    static void Main()
//    {
//        try
//        {
//            Console.WriteLine("=== E-Commerce Discount System Demo ===");

//            Console.WriteLine("\nEnter user details:");
//            User user = ReadUserType();

//            Console.WriteLine("\nEnter product details:");
//            decimal price = ReadDecimal("Price: ");
//            int quantity = ReadInteger("Quantity: ");

//            decimal totalCost = price * quantity;
//            Discount discount = user.GetDiscount();
//            decimal discountAmount = 0;

//            if (discount != null)
//            {
//                discountAmount = discount.CalculateDiscount(price, quantity);
//                Console.WriteLine($"\nDiscount Applied: {discount.Name}");
//                Console.WriteLine($"Discount Amount: {discountAmount:C}");
//            }
//            else
//            {
//                Console.WriteLine("\nNo discount applied (Guest User)");
//            }

//            decimal finalPrice = totalCost - discountAmount;

//            Console.WriteLine($"\nSummary for {user.Name}:");
//            Console.WriteLine($"Original Price: {price:C} x {quantity} = {totalCost:C}");
//            Console.WriteLine($"Total Discount: {discountAmount:C}");
//            Console.WriteLine($"Final Price: {finalPrice:C}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//    }
//}