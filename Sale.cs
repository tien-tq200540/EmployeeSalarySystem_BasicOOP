namespace EmployeeSalarySystem_BasicOOP
{
    internal class Sale(string id, string name, double baseSalary, double revenue, double commissionRate) : Employee(id, name, baseSalary)
    {
        private const double BASE_COMMISSION_RATE = 0.05;
        public double Revenue { get; set; } = revenue;
        public double CommissionRate { get; set; } = (commissionRate >= 0 && commissionRate <= 1) ? commissionRate : BASE_COMMISSION_RATE;
        public override double GetSalary()
        {
            return BaseSalary + Revenue * CommissionRate;
        }
    }
}
