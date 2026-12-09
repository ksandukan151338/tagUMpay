
using System;
using System.Collections.Generic;
using System.Linq;

namespace tagUMpay
{
    public static class PayrollRecordManager
    {
        // TEMPORARY IN-MEMORY STORAGE.
        // This list will be replaced with MySQL queries later.
        private static List<PayrollRecord> payrollRecords =
            new List<PayrollRecord>();

        // SAVE PAYROLL RECORD
        public static bool SaveRecord(PayrollRecord newRecord)
        {
            if (newRecord == null ||
                newRecord.EmployeeId <= 0 ||
                newRecord.PeriodFrom.Date > newRecord.PeriodTo.Date)
            {
                return false;
            }

            // Prevent duplicate payroll for the same employee
            // and the same payroll period.
            bool alreadyExists = payrollRecords.Any(record =>
                record.EmployeeId == newRecord.EmployeeId &&
                record.PeriodFrom.Date == newRecord.PeriodFrom.Date &&
                record.PeriodTo.Date == newRecord.PeriodTo.Date);

            if (alreadyExists)
            {
                return false;
            }

            payrollRecords.Add(newRecord);

            return true;
        }

        // GET ALL PAYROLL RECORDS
        public static List<PayrollRecord> GetAllRecords()
        {
            return new List<PayrollRecord>(payrollRecords);
        }

        // GET PAYROLL RECORDS BY EMPLOYEE
        public static List<PayrollRecord> GetRecordsByEmployee(
            int employeeId)
        {
            return payrollRecords
                .Where(record => record.EmployeeId == employeeId)
                .ToList();
        }

        // GET PAYROLL RECORDS BY PAY PERIOD
        public static List<PayrollRecord> GetRecordsByPeriod(
            DateTime fromDate,
            DateTime toDate)
        {
            return payrollRecords
                .Where(record =>
                    record.PeriodFrom.Date == fromDate.Date &&
                    record.PeriodTo.Date == toDate.Date)
                .ToList();
        }

        // CHECK IF PAYROLL ALREADY EXISTS
        public static bool PayrollExists(
            int employeeId,
            DateTime fromDate,
            DateTime toDate)
        {
            return payrollRecords.Any(record =>
                record.EmployeeId == employeeId &&
                record.PeriodFrom.Date == fromDate.Date &&
                record.PeriodTo.Date == toDate.Date);
        }
    }
}

