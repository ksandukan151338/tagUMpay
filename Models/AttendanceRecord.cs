using System;

namespace tagUMpay
{
    public class AttendanceRecord
    {
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public string Status { get; set; }

        public DateTime? TimeIn { get; set; }

        public DateTime? TimeOut { get; set; }

        // Overtime is calculated only for actual Present records.
        public decimal OvertimeHours
        {
            get
            {
                if (Status != "Present" ||
                    TimeIn == null ||
                    TimeOut == null ||
                    TimeOut <= TimeIn)
                {
                    return 0m;
                }

                TimeSpan totalHours =
                    TimeOut.Value - TimeIn.Value;

                decimal workedHours =
                    (decimal)totalHours.TotalHours;

                decimal overtime = workedHours - 8m;

                return overtime > 0m ? overtime : 0m;
            }
        }
    }
}