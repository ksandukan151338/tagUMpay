using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace tagUMpay
{
    public static class PayrollRecordManager
    {
        // SAVE PAYROLL RECORD
        public static bool SaveRecord(PayrollRecord newRecord)
        {
            if (newRecord == null ||
                newRecord.EmployeeId <= 0 ||
                newRecord.PeriodFrom.Date > newRecord.PeriodTo.Date)
            {
                return false;
            }

            // Prevent duplicate payroll for the same employee and payroll period.
            if (PayrollExists(newRecord.EmployeeId, newRecord.PeriodFrom, newRecord.PeriodTo))
            {
                return false;
            }

            const string insertQuery = @"
                INSERT INTO payrollrecordstb
                (employeeId, periodFrom, periodTo, daysWorked, daysPaidLeave, daysAbsent,
                 overtimeHours, basicPay, overtimePay, grossPay)
                VALUES
                (@employeeId, @periodFrom, @periodTo, @daysWorked, @daysPaidLeave, @daysAbsent,
                 @overtimeHours, @basicPay, @overtimePay, @grossPay);
                SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", newRecord.EmployeeId);
                cmd.Parameters.AddWithValue("@periodFrom", newRecord.PeriodFrom.Date);
                cmd.Parameters.AddWithValue("@periodTo", newRecord.PeriodTo.Date);
                cmd.Parameters.AddWithValue("@daysWorked", newRecord.DaysWorked);
                cmd.Parameters.AddWithValue("@daysPaidLeave", newRecord.DaysPaidLeave);
                cmd.Parameters.AddWithValue("@daysAbsent", newRecord.DaysAbsent);
                cmd.Parameters.AddWithValue("@overtimeHours", newRecord.OvertimeHours);
                cmd.Parameters.AddWithValue("@basicPay", newRecord.BasicPay);
                cmd.Parameters.AddWithValue("@overtimePay", newRecord.OvertimePay);
                cmd.Parameters.AddWithValue("@grossPay", newRecord.GrossPay);

                newRecord.PayrollId = Convert.ToInt32(cmd.ExecuteScalar());
                return true;
            }
        }

        // GET ALL PAYROLL RECORDS
        public static List<PayrollRecord> GetAllRecords()
        {
            List<PayrollRecord> records = new List<PayrollRecord>();

            const string query = @"
                SELECT p.payrollId, p.employeeId, e.fullName AS employeeName,
                       p.periodFrom, p.periodTo, p.daysWorked, p.daysPaidLeave,
                       p.daysAbsent, p.overtimeHours, p.basicPay, p.overtimePay, p.grossPay
                FROM payrollrecordstb p
                INNER JOIN employeestb e ON p.employeeId = e.employeeId
                ORDER BY p.periodFrom DESC, p.employeeId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    records.Add(MapPayrollRecord(reader));
                }
            }

            return records;
        }

        // GET PAYROLL RECORDS BY EMPLOYEE
        public static List<PayrollRecord> GetRecordsByEmployee(int employeeId)
        {
            List<PayrollRecord> records = new List<PayrollRecord>();

            const string query = @"
                SELECT p.payrollId, p.employeeId, e.fullName AS employeeName,
                       p.periodFrom, p.periodTo, p.daysWorked, p.daysPaidLeave,
                       p.daysAbsent, p.overtimeHours, p.basicPay, p.overtimePay, p.grossPay
                FROM payrollrecordstb p
                INNER JOIN employeestb e ON p.employeeId = e.employeeId
                WHERE p.employeeId = @employeeId
                ORDER BY p.periodFrom DESC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(MapPayrollRecord(reader));
                    }
                }
            }

            return records;
        }

        // GET PAYROLL RECORDS BY PAY PERIOD
        public static List<PayrollRecord> GetRecordsByPeriod(
            DateTime fromDate,
            DateTime toDate)
        {
            List<PayrollRecord> records = new List<PayrollRecord>();

            const string query = @"
                SELECT p.payrollId, p.employeeId, e.fullName AS employeeName,
                       p.periodFrom, p.periodTo, p.daysWorked, p.daysPaidLeave,
                       p.daysAbsent, p.overtimeHours, p.basicPay, p.overtimePay, p.grossPay
                FROM payrollrecordstb p
                INNER JOIN employeestb e ON p.employeeId = e.employeeId
                WHERE p.periodFrom = @fromDate AND p.periodTo = @toDate
                ORDER BY p.employeeId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                cmd.Parameters.AddWithValue("@toDate", toDate.Date);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(MapPayrollRecord(reader));
                    }
                }
            }

            return records;
        }

        // CHECK IF PAYROLL ALREADY EXISTS
        public static bool PayrollExists(
            int employeeId,
            DateTime fromDate,
            DateTime toDate)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM payrollrecordstb
                WHERE employeeId = @employeeId
                  AND periodFrom = @fromDate
                  AND periodTo = @toDate;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", employeeId);
                cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                cmd.Parameters.AddWithValue("@toDate", toDate.Date);

                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private static PayrollRecord MapPayrollRecord(MySqlDataReader reader)
        {
            return new PayrollRecord
            {
                PayrollId = reader.GetInt32("payrollId"),
                EmployeeId = reader.GetInt32("employeeId"),
                EmployeeName = reader.GetString("employeeName"),
                PeriodFrom = reader.GetDateTime("periodFrom").Date,
                PeriodTo = reader.GetDateTime("periodTo").Date,
                DaysWorked = reader.GetInt32("daysWorked"),
                DaysPaidLeave = reader.GetInt32("daysPaidLeave"),
                DaysAbsent = reader.GetInt32("daysAbsent"),
                OvertimeHours = reader.GetDecimal("overtimeHours"),
                BasicPay = reader.GetDecimal("basicPay"),
                OvertimePay = reader.GetDecimal("overtimePay"),
                GrossPay = reader.GetDecimal("grossPay")
            };
        }
    }
}