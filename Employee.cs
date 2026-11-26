namespace EmployeeSalarySystem_BasicOOP
{
    internal abstract class Employee
    {
        private const double DefaultBaseSalary = 5000000;

        public string ID { get; set; }
        public string Name { get; set; }
        private double _baseSalary;
        public double BaseSalary
        {
            get => _baseSalary;
            set => _baseSalary = value <= 0 ? DefaultBaseSalary : value;
        }

        protected Employee(string id, string name, double baseSalary)
        {
            ID = id;
            Name = name;
            BaseSalary = baseSalary;
        }

        public abstract double GetSalary();
        public virtual void ShowInformation()
        {
            Console.WriteLine($"Employee id: {ID}, Name: {Name}, Salary: {GetSalary()}");
        }
    }
}
