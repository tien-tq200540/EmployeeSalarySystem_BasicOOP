namespace EmployeeSalarySystem_BasicOOP
{
    internal class EmployeeOffice(string id, string name, double baseSalary, int workedDays) : Employee(id, name, baseSalary)
    {
        private const double BASE_BONUS_PER_WORKED_DAY = 200000D;

        public int WorkedDays { get; set; } = workedDays;
        public override double GetSalary()
        {
            return BaseSalary + WorkedDays * BASE_BONUS_PER_WORKED_DAY;
        }
    }
}
