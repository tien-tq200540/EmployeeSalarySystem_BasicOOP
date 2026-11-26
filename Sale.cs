namespace EmployeeSalarySystem_BasicOOP
{
    internal class Sale : Employee
    {
        private const double BASE_COMMISSION_RATE = 0.05;
        public double Revenue { get; set; }

        private double _commissionRate;
        public double CommissionRate
        {
            get => _commissionRate;
            set => _commissionRate = (value >= 0 && value <= 1) ? value : BASE_COMMISSION_RATE;
        }
        
        public Sale(string id, string name, double baseSalary, double revenue, double commissionRate) : base(id, name, baseSalary)
        {
            Revenue = revenue;
            CommissionRate = commissionRate;
        }

        public override double GetSalary()
        {
            return BaseSalary + Revenue * CommissionRate;
        }
    }
}
