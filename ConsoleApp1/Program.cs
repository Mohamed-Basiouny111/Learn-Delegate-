namespace ConsoleApp1
{
    internal class Program
    {
        #region getPromotedEmployee V1
        public static List<Employee> GetPromotedEmployeeBySalary(List<Employee> _emps)
        {
            List<Employee> result = new List<Employee>();

            for (int i = 0; i < _emps.Count; i++)
            {
                if (_emps[i].Salary < 10000)
                {
                    result.Add(_emps[i]);
                }
            }

            return result;
        }

        public static List<Employee> GetPromotedEmployeeByAddress(List<Employee> _emps)
        {
            List<Employee> result = new List<Employee>();

            for (int i = 0; i < _emps.Count; i++)
            {
                if (_emps[i].Address == "Tanta")
                {
                    result.Add(_emps[i]);
                }
            }

            return result;
        }

        public static List<Employee> GetPromotedEmployeeByName(List<Employee> _emps)
        {
            List<Employee> result = new List<Employee>();

            for (int i = 0; i < _emps.Count; i++)
            {
                if (_emps[i].Name.ToLower().StartsWith("m"))
                {
                    result.Add(_emps[i]);
                }
            }

            return result;
        }
        #endregion

        #region getPromotedEmployee V2
        //public static List<Employee> GetPromotedEmployees(List<Employee> _emps)
        //{
        //    List<Employee> result = new List<Employee>();

        //    for (int i = 0; i < _emps.Count; i++)
        //    {
        //        if (checkName(_emps[i]))
        //        {
        //            result.Add(_emps[i]);
        //        }
        //    }

        //    return result;
        //}

        //public static bool checkSalary(Employee emp)
        //{
        //    return emp.Salary < 10000;
        //}

        //public static bool checkAddress(Employee emp)
        //{
        //    return emp.Address == "Tanta";
        //}

        //public static bool checkName(Employee emp)
        //{
        //    return emp.Name.ToLower().StartsWith("m");
        //}
        #endregion

        #region after delegate V3
        //public static List<Employee> GetPromotedEmployees(List<Employee> _emps, Elligable _elligable)
        //{
        //    List<Employee> result = new List<Employee>();

        //    for (int i = 0; i < _emps.Count; i++)
        //    {
        //        if (_elligable.Invoke(_emps[i]))
        //        {
        //            result.Add(_emps[i]);
        //        }
        //    }

        //    return result;
        //}

        // 1
        //public static bool checkSalary(Employee emp)
        //{
        //    return emp.Salary < 10000;
        //}

        //public static bool checkAddress(Employee emp)
        //{
        //    return emp.Address == "Tanta";
        //}

        //public static bool checkName(Employee emp)
        //{
        //    return emp.Name.ToLower().StartsWith("m");
        //}
        #endregion

        #region Pre define delegate V4
        //Predicate
        //public static List<Employee> GetPromotedEmployees(List<Employee> _emps, Predicate<Employee> _elligable)
        //{
        //    List<Employee> result = new List<Employee>();

        //    for (int i = 0; i < _emps.Count; i++)
        //    {
        //        if (_elligable.Invoke(_emps[i]))
        //        {
        //            result.Add(_emps[i]);
        //        }
        //    }

        //    return result;
        //}

        //Action => non Generics

        public static void testAction()
        {
            Console.WriteLine("Hello");
        }

        //Action<in T> => Generics
        public static void testAction(string name)
        {
            Console.WriteLine("Hello " + name);
        }

        //Fun C
        public static int testfun(int x, int y)
        {
            return x + y;
        }

        //Fun C
        public static List<Employee> GetPromotedEmployees(List<Employee> _emps, Func<Employee, bool> _elligable)
        {
            List<Employee> result = new List<Employee>();

            for (int i = 0; i < _emps.Count; i++)
            {
                if (_elligable.Invoke(_emps[i]))
                {
                    result.Add(_emps[i]);
                }
            }

            return result;
        }


        #endregion

        #region dummy function

        public static bool funone(Employee emp)
        {
            return emp.ID > 200;
        }

        public static bool funtwo(Employee emp)
        {
            return emp.ID == 100;
        }

        public static bool funthree(Employee emp)
        {
            return emp.Address == "Mansoura";
        }

        #endregion

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Dummy

            #region Before delegate
            //List<Employee> emps = new List<Employee>()
            //{
            //    new Employee(){ ID = 100,Name = "Ahmed",Salary = 10000,Address = "Tanta" },
            //    new Employee(){ ID = 200,Name = "Mohamed",Salary = 10000,Address = "Mansoura" },
            //    new Employee(){ ID = 300,Name = "Mohaned",Salary = 9000,Address = "Alex" },
            //    new Employee(){ ID = 400,Name = "Mahmoud",Salary = 15000,Address = "Tanta" },
            //    new Employee(){ ID = 500,Name = "Kareem",Salary = 20000,Address = "Alex" },
            //    new Employee(){ ID = 600,Name = "Ibraheem",Salary = 5000,Address = "Cairo" }
            //};

            //V1
            //List<Employee> promotedEmployees = GetPromotedEmployeeBySalary(emps);
            //List<Employee> promotedEmployees = GetPromotedEmployeeByName(emps);

            //V2
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps);
            //foreach (var emp in promotedEmployees)
            //{
            //    Console.WriteLine(emp);
            //}

            #endregion

            #region Dealing with delegate
            #region test delegate
            // Employee emp = new Employee(); //object FRom employee

            //create  object from elligble delegate = Name Of Function )Invocation List of Function use (+)
            //1- Elligable iselligable = funone;
            /*2-*/
            // Elligable iselligable = new Elligable(funone);
            // iselligable = funtwo; // replace funone to funtwo
            // iselligable += funthree; //Multicast - Adding function to invocation List

            //call : invokation
            //Console.WriteLine(iselligable(emp)); //Not Recommended Because invocation list is null return Exception

            //Recommended method to call delegate using Invoke
            //Console.WriteLine(iselligable?.Invoke(emp)); //Call If Reference != Null

            #endregion
            #endregion

            #region After delegate
            //V3
            //List<Employee> emps = new List<Employee>()
            //{
            //    new Employee(){ ID = 100,Name = "Ahmed",Salary = 10000,Address = "Tanta" },
            //    new Employee(){ ID = 200,Name = "Mohamed",Salary = 10000,Address = "Mansoura" },
            //    new Employee(){ ID = 300,Name = "Mohaned",Salary = 9000,Address = "Alex" },
            //    new Employee(){ ID = 400,Name = "Mahmoud",Salary = 15000,Address = "Tanta" },
            //    new Employee(){ ID = 500,Name = "Kareem",Salary = 20000,Address = "Alex" },
            //    new Employee(){ ID = 600,Name = "Ibraheem",Salary = 5000,Address = "Cairo" }
            //};

            // 1
            //Elligable iselligable = checkName;

            // 2 
            //Anonymouse function
            //Elligable iselligable = delegate (Employee emp)
            //                         {
            //                             return emp.Salary < 10000;
            //                         };

            // 3
            //lambda expression Or fat arrow function
            //Elligable iselligable = (Employee emp) =>
            //{
            //    return emp.Salary < 10000;
            //};

            // 4
            //Elligable iselligable = (Employee emp) => emp.Salary < 10000;

            // 5
            //I know type of Elligable is Employee and can delete
            //Elligable iselligable = (emp) => emp.Salary < 10000;

            // 6
            //Adding another Condation
            //Elligable iselligable = (emp) => emp.Salary < 10000 && emp.Address == "Alex";

            //use when create reference of delegate 
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps, iselligable);
            //foreach (var emp in promotedEmployees)
            //{
            //    Console.WriteLine(emp);
            //}

            //send delegate without create refrence delegate
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps, (emp) => emp.Salary < 10000);
            //foreach (var emp in promotedEmployees)
            //{
            //    Console.WriteLine(emp);
            //}
            #endregion

            #region Pre define delegate
            //List<Employee> emps = new List<Employee>()
            //{
            //    new Employee(){ ID = 100,Name = "Ahmed",Salary = 10000,Address = "Tanta" },
            //    new Employee(){ ID = 200,Name = "Mohamed",Salary = 10000,Address = "Mansoura" },
            //    new Employee(){ ID = 300,Name = "Mohaned",Salary = 9000,Address = "Alex" },
            //    new Employee(){ ID = 400,Name = "Mahmoud",Salary = 15000,Address = "Tanta" },
            //    new Employee(){ ID = 500,Name = "Kareem",Salary = 20000,Address = "Alex" },
            //    new Employee(){ ID = 600,Name = "Ibraheem",Salary = 5000,Address = "Cairo" }
            //};

            //1-Predicate contain Parmater and return Boolean
            //Predicate<Employee> iselligable = (emp) => emp.Salary < 10000 && emp.Address == "Alex";
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps, iselligable);

            //foreach (var emp in promotedEmployees)
            //{
            //    Console.WriteLine(emp);
            //}

            //2-Action return void and not Contain Parameter
            //-1 non Generic
            // Action testdel = testAction;
            //Call Method
            //testdel();
            //testdel.Invoke();

            //-2 Generic
            //Action<string> testdel2 = testAction;
            //testdel2("Mohamed");
            //testdel2?.Invoke("Mohamed");

            //-3 Fun C
            //Func<int, int, int> func = testfun;
            //Console.WriteLine(func(1, 2));
            //Console.WriteLine(func(1, 2));
            //Console.WriteLine(func?.Invoke(1, 2));

            //Use Fun C contain Parmater and Out return Value
            //1
            //Func<Employee,bool> iselligable = (emp) => emp.Salary < 10000 && emp.Address == "Alex";
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps, iselligable);

            //2
            //List<Employee> promotedEmployees = GetPromotedEmployees(emps, (emp) => emp.Salary < 10000 && emp.Address == "Alex");

            //foreach (var emp in promotedEmployees)
            //{
            //    Console.WriteLine(emp);
            //}

            //3     
            //foreach (var emp in GetPromotedEmployees(emps, (emp) => emp.Salary < 10000 && emp.Address == "Alex"))
            //{
            //    Console.WriteLine(emp);
            //}
            #endregion

            #endregion

            #region Last Example
            //List<int> mynumbers = Enumerable.Range(1, 100).ToList();
            //var num = mynumbers.FindAll((e) => e % 2 == 0 && e > 20);
            //foreach (var n in num)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
        }
    }
}
