namespace Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q01 - Complex Struct

            //Complex c1 = new Complex(5, 4);
            //Complex c2 = new Complex(2, 3);

            //c1.Print();//Complex Number => 5 + 4i
            //c2.Print();//Complex Number => 2 + 3i

            //Console.WriteLine("======== After c1 = c2 =========");
            //c1 = c2;

            //c1.Print();//Complex Number => 2 + 3i
            //c2.Print();//Complex Number => 2 + 3i

            //Console.WriteLine("======== After Change in c1 object =========");
            //c1.SetReal(20);

            //c1.Print();//Complex Number => 20 + 3i
            //c2.Print();//Complex Number => 2 + 3i

            #endregion

            #region Q02 - Apply Inheritance On Person,Employee and Student Classes. 

            ////Employee
            //Employee emp01 = new Employee(10, "Eslam", 23, 8000);
            //emp01.Print();

            ////Student
            //Student student01 = new Student(100, "Eslam Ashraf", 23, "C#", 150);
            //student01.Print();

            #endregion

            #region Q03 - Fractional Class

            Fractional fractional01 = new Fractional(9);
            fractional01.Print();//9/1

            Fractional fractional02 = new Fractional(5,4);
            fractional02.Print();//5/4

            Fractional fractional03 = new Fractional(12,3);
            fractional03.Print();//4/1

            #endregion

        }
    }
}
