using System;

namespace tagUMpay
{
    public class PayrollRecord
    {
        public int PayrollId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public DateTime PeriodFrom { get; set; }

        public DateTime PeriodTo { get; set; }

        public int DaysWorked { get; set; }

        public int DaysPaidLeave { get; set; }

        public int DaysAbsent { get; set; }

        public decimal OvertimeHours { get; set; }

        public decimal BasicPay { get; set; }

        public decimal OvertimePay { get; set; }

        public decimal GrossPay { get; set; }
    }
}