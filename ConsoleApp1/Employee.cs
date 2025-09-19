namespace ConsoleApp1
{
    public class Employee
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public float Salary { get; set; }

        public string Address { get; set; }

        public override string ToString()
        {
            return $"Employee Data : ID = {ID} , Name = {Name} , Address = {Address} , Salary = {Salary}";
        }
    }
}
