namespace task_1_advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class Generic Q1,Q2
            //A generic class is a class that is written with a type parameter
            //type safe || code reusability|| better performance|| code cleaner
            Container<int> container01 = new Container<int>();
            container01.Add(10);
            container01.Add(50);
            Console.WriteLine(container01.Get(1));
            Container<string> container02 = new Container<string>();
            container02.Add("Ahmed Nazeh");
            container02.Add("youns ");
            Console.WriteLine(container02.Get(0));
            #endregion

            #region multiple type parameters Q3
            //A generic class can have more than one type parameter
            Pair<string, int> pair01 = new Pair<string, int>("Ahmed ", 120);
            pair01.Print();
            Pair<double, string> pair02 = new Pair<double, string>(1, "Ahmed");
            pair02.Print();
            #endregion

            #region Generic method Q4
            //A generic method is a method that has its own type parameter (like <T>) declared after the method name
            int a = 5; int b = 10;
            Swap(ref a, ref b);
            Console.WriteLine($"a={a},b={b}");
            #endregion

            #region Q5
            int[] num = [5, 9, 7, 3, 4, 8, 15];
            string[] str = { "ahmed", "mohamed", "younes", "eslam" };
            double[] weight = [2.5, 3.5, 9.5, 7.5, 12.5];
            Console.WriteLine(FindMax(num));
            Console.WriteLine(FindMax(str));
            Console.WriteLine(FindMax(weight));
            #endregion

            #region  Generic interface Q6
            //a generic interface is an interface declared with one or more type parameters
            //IRepository<T>;
            #endregion

            #region struct constraint Q7
            //Constraints inform the compiler about the capabilities a type argument must have
            //The type argument must be a non-nullable value type
            //where T : struct
            Address<int> address01 = new Address<int>();
            // Address<string> address02 = new Address<string>(); عشان دا كلاس 
            #endregion

            #region class constraint Q8
            //The type argument must be a reference type
            //where T: class
            Reference<string> reference01 = new Reference<string>();
            // Reference<int> reference02=new Reference<int>();// value type not work with Class constraint
            #endregion

            #region new()constraint Q9
            //The type argument must have a public parameterless constructor
            // where T: new()
            New<int> @new01 = new New<int>();
            // if class New have parameterless constructor => Compile error 
            #endregion

            #region interface constraint Q10
            //The type argument must be or implement the specified interface
            //ShapeProcessor<int> shape01 = new ShapeProcessor<int>();//Compile error int do not IShape
            ShapeProcessor<IShape> shape02 = new ShapeProcessor<IShape>();
            shape02.Add(new Circle(3));
            shape02.Add(new Rectangle(4, 5));
            shape02.PrintAreas();
            #endregion

            #region base class constraint Q11
            //The type argument must be or derive from the specified base class
            // MangeSystem<int> mangeSystem01=new MangeSystem<int> ();// Compile error int no person class
            MangeSystem<Person> mangeSystem02 = new MangeSystem<Person>();
            MangeSystem<Manger> mangeSystem03 = new MangeSystem<Manger>();
            // MangeSystem<Employee> mangeSystem03= new MangeSystem<Employee>();// employee is not Person

            #endregion

            #region Q12
            //class MyClass<T> where T : class, IComparable<T>, new() 
            //class or struct must be first
            // new() must come last 
            // any thing else come between first and last
            #endregion

            #region Q13
            // in generic class or method we do not know T is refernce or value type to put null or 0 or empty .default key word solve this problem .produces the default value for whatever T turns out to be
            #endregion

            #region Q14
            SafeList<int> safeList01 = new SafeList<int>();
            safeList01.Add(12);
            safeList01.Add(13);
            Console.WriteLine(safeList01.Get(1));
            Console.WriteLine(safeList01.Get(3));
            SafeList<string> safeList02 = new SafeList<string>();
            safeList02.Add("Ahmed");
            Console.WriteLine(safeList02.Get(5));
            Console.WriteLine(safeList02.Get(0));
            #endregion

            #region Q15,Q16,Q17
            //15-Covariance and the out keyword:
            //Covariance lets you use a more derived type argument where a less derived one is expected
            //The out keyword marks a type parameter as output only
            //16-Contravariance and the in keyword
            //Contravariance is the reverse: it lets you use a less derived type argument where a more derived one is expected
            //The in keyword marks a type parameter as input only
            //17- 
            //           Covariance            Contravariance
            // Keyword     out	               in
            //           Return type (output)	Parameter (input)
            //           Derived → base 	    Base → derived 

            #endregion

            #region Static Q18
            new Counter<int>();
            new Counter<int>();
            new Counter<int>();
            new Counter<string>();
            new Counter<string>();
            new Counter<double>();
            new Counter<double>();
            new Counter<double>();
            new Counter<double>();
            Counter<int>.Print();
            Counter<string>.Print();
            Counter<double>.Print();// every date type count only 
            #endregion

            #region inherit from a generic class Q19
            //parent Generic inherit to child(generic ,non generic,extra type parameters)
            //class Name<T> 
            // class Child01 :Name<T or any data type>
            // class Name<T> where T:class
            //class Child02<T> :Name<T> where T :class
            //class Name<T>
            //class Child03<T,K> :Name<T>

            #endregion

            #region Q20
            Cache<int, string> cache = new Cache<int, string>(TimeSpan.FromSeconds(5));
            cache.Add(1, "Ahmed", TimeSpan.FromSeconds(5));
            cache.Add(2, "eslam", TimeSpan.FromSeconds(10));
            Console.WriteLine(cache.Contains(1));
            Console.WriteLine(cache.Get(2));
            Console.WriteLine(cache.Contains(7));
            Console.WriteLine(cache.Get(8));
            cache.Remove(1);
            Console.WriteLine(cache.Contains(1));
            #endregion
        }
        public static void Swap<T>(ref T input01, ref T input02)
        {
            T temp = input01;
            input01 = input02;
            input02 = temp;
        }

        public static T FindMax<T>(T[] values) where T : IComparable<T>
        {
            if (values is null) return default!;
            T max = values[0];
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i].CompareTo(max) > 0)
                    max = values[i];
            }
            return max;
        }
    }
}
