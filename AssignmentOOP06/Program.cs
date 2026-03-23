using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssignmentOOP06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            //Part 01 : Theoretical Questions
            #region Q01

            /*
             Q1 : What is abstraction in OOP? How is it different from encapsulation?
            Give a real-world example (not from the session) that shows the difference between the two.
            */

            // Answer:

            #region Abstraction
            /*
               Abstraction :  is the concept of hiding complex implementation details and showing only the essential features of an object.
               It focuses on what an object does rather than how it does it.
            */
            #endregion

            #region Encapsulation
            /*
             Encapsulation: on the other hand
            is the concept of wrapping data (fields) and methods into a single unit 
                (class) and restricting direct access to some of the object’s components using access modifiers.
             */
            #endregion

            #region Difference
            //Abstraction hides complexity and exposes only necessary functionality.

            //Encapsulation protects data and controls access to it.
            #endregion

            #region RealWorld Example

            // Car : 

            //Abstraction: The driver uses the steering wheel and pedals without knowing how the engine works.
            //Encapsulation: The engine’s internal parts are hidden and cannot be accessed directly they are controlled through specific interfaces.

            #endregion
            #endregion

            #region Q02
            /*
             Q2 : What is the difference between an abstract class and an interface? Give at least four differences.
            When would you choose one over the other?
             */

            // Answer:

            #region Implementation
            //Abstract class can have both implemented and abstract methods.
            //Interface can only have method signatures(no implementation, except in newer versions).
            #endregion

            #region Fields
            //Abstract class can have fields (variables).
            //Interface cannot have instance fields.
            #endregion

            #region Constructors
            //Abstract class can have constructors.
            //Interface cannot have constructors.
            #endregion

            #region Inheritance
            //A class can inherit from only one abstract class.
            //A class can implement multiple interfaces.
            #endregion

            #region When to use
            //Use an abstract class when classes share common behavior and state.
            //Use an interface when you want to define a contract that multiple unrelated classes can implement.
            #endregion




            #endregion

            #region Q03
            #region Question
            // Look at the following code and answer the questions below:
            /*
             public abstract class Appliance
                {
                    public string Brand { get; set; }

                    protected Appliance(string brand) { Brand = brand; }

                    public abstract double PowerConsumption();

                    public virtual string Status() => "Standby";

                    public string Label() => $"{Brand} - {PowerConsumption()}W";
                }

                public class WashingMachine : Appliance
                {
                    public WashingMachine(string brand) : base(brand) { }
                    public override double PowerConsumption() => 500;
                    public override string Status() => "Washing";
                }

                public class Toaster : Appliance
                {
                    public Toaster(string brand) : base(brand) { }
                    public override double PowerConsumption() => 800;
                }
             */
            #endregion

            #region Answer (A)
            //a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?

            //No cannot write .
            //Because Appliance is an abstract class, and abstract classes cannot be instantiated.

            #endregion

            #region Answer (B)
            /*
             b) What is the difference between the three methods:
            PowerConsumption(),
            Status(),
            and Label()?
            Why did the designer make each one abstract, virtual, or concrete?
             */

            //Answer:

            #region PowerConsumption()
            //PowerConsumption() is an abstract method.

            /*
             It does not have an implementation in the base class and must be implemented by all derived classes.
             The designer made it abstract because each appliance has a different power consumption,
            so it must be defined specifically in each subclass.
             */
            #endregion

            #region Status()
            //Status() is a virtual method.
            /*
             It has a default implementation ("Standby") in the base class, but it can be overridden by derived classes if they need a different behavior.
             The designer used virtual here to provide a common default while still allowing customization.
             */
            #endregion

            #region Label()
            //Label() is a concrete method.
            /*
             It has a full implementation and is not meant to be overridden.
             The designer made it concrete :
             because it provides a standard way to display appliance information using existing properties and methods.
             */
            #endregion

            #endregion

            #region Answer (C)
            //c) If you call Status() on a Toaster object, what will it return? Why?

            //If you call Status() on a Toaster object, it will return: "Standby".

            //Because Toaster did not override the Status() method,
            //so it uses the default implementation from the base class.

            #endregion
            #endregion

            #region Q04

            #region Question
            //Q4 : Look at the following code and answer the questions below:

            /*
             // File: Calculator.cs
                    public partial class Calculator
                    {
                        public double LastResult { get; private set; }
                        partial void OnCalculated(double result);

                        public double Add(double a, double b)
                        {
                            LastResult = a + b;
                            OnCalculated(LastResult);
                            return LastResult;
                        }
                    }

                    // File: Calculator.Logging.cs
                    public partial class Calculator
                    {
                        partial void OnCalculated(double result)
                        {
                            Console.WriteLine($"Log: result = {result}");
                        }
                    }

                    // File: DoubleExtensions.cs
                    public static class DoubleExtensions
                    {
                        public static string ToCurrency(this double value)
                            => $"${value:F2}";
                    }
             */

            #endregion

            #region Answer (A)
            //a) What is a partial class? Why would a developer split Calculator into two files?

            //A partial class is a class that is split across multiple files,
            //but all parts are combined into one class during compilation.

            //Developers use it to:
            //Organize large classes
            //Separate auto-generated code from custom code
            //Allow multiple developers to work on the same class

            #endregion

            #region Answer (B)
            //b) What is a partial method?
            //What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted —
            //will the code still compile? Why?

            //Answer:

            //A partial method is a method that can be declared in one part of a partial class and optionally implemented in another part.
            //If the implementation of OnCalculated() is deleted:
            //The code will still compile . Because partial methods are optional.
            //If not implemented, the compiler removes both the declaration and calls to it.
            #endregion

            #region Answer (C)
            //c) What is an extension method? What are the three rules for writing one?

            //An extension method allows adding new methods to existing types without modifying their source code.

            //Three rules:

            // 1.Must be defined in a static class

            // 2.Must be a static method

            // 3.The first parameter must use the (this) keyword

            #endregion

            #region Answer (D)
            //d) What will the following code print?
            /*
                Calculator calc = new Calculator();
                double result = calc.Add(19.5, 0.5);
                Console.WriteLine(result.ToCurrency());
             */


            //Answer:

            //Log will print => Log: result = 20

            //ToCurrency() formats it to => $20.00



            #endregion
            #endregion
            #endregion
        }
    }
}
