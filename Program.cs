namespace EmployeeSalarySystem_BasicOOP
{
    internal class Program
    {
        static void Main()
        {
            List <Employee> employees = [];

            //Fake datas to test
            employees.Add(new EmployeeOffice("0001", "Nguyen Van A", 6000000, 23));
            employees.Add(new EmployeeOffice("0002", "Tran Van B", 8000000, 20));
            employees.Add(new Sale("0003", "Nguyen Thi C", 3000000, 3000000, 0.05));
            employees.Add(new Sale("0004", "Doan Thi D", 3000000, 5000000, 0.02));

            foreach (var employee in employees)
            {
                employee.ShowInformation();
            }
        }
    }
}
