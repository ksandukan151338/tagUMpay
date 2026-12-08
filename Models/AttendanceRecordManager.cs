
using System;
using System.Collections.Generic;

namespace tagUMpay
{
    public class AttendanceRecordManager
    {
        // TEMPORARY IN-MEMORY STORAGE.
        // This list will be replaced with MySQL queries later.
        private static List<AttendanceRecord> records =
            new List<AttendanceRecord>();

        // SAVE OR UPDATE ATTENDANCE
        public static bool SaveRecord(AttendanceRecord newRecord)
        {
            if (newRecord == null ||
                newRecord.EmployeeId <= 0 ||
                string.IsNullOrWhiteSpace(newRecord.Status))
            {
                return false;
            }

            // Validate Present records.
            if (newRecord.Status == "Present")
            {
                if (newRecord.TimeIn == null &&
                    newRecord.TimeOut == null)
                {
                    return false;
                }

                if (newRecord.TimeIn != null &&
                    newRecord.TimeOut != null &&
                    newRecord.TimeOut <= newRecord.TimeIn)
                {
                    return false;
                }
            }
            // Absent and Paid Leave do not have time entries.
            else if (newRecord.Status == "Absent" ||
                     newRecord.Status == "Paid Leave")
            {
                newRecord.TimeIn = null;
                newRecord.TimeOut = null;
            }
            else
            {
                return false;
            }

            // FIND EXISTING RECORD FOR THE SAME EMPLOYEE AND DATE
            AttendanceRecord existingRecord = records.Find(record =>
                record.EmployeeId == newRecord.EmployeeId &&
                record.AttendanceDate.Date ==
                newRecord.AttendanceDate.Date);

            if (existingRecord != null)
            {
                // Replace the existing status and time information.
                existingRecord.Status = newRecord.Status;
                existingRecord.TimeIn = newRecord.TimeIn;
                existingRecord.TimeOut = newRecord.TimeOut;

                return true;
            }

            records.Add(newRecord);
            return true;
        }

        // GET ALL ATTENDANCE RECORDS
        public static List<AttendanceRecord> GetAllRecords()
        {
            return new List<AttendanceRecord>(records);
        }

        // GET RECORDS BY EMPLOYEE
        public static List<AttendanceRecord> GetRecordsByEmployee(
            int employeeId)
        {
            return records.FindAll(record =>
                record.EmployeeId == employeeId);
        }

        // GET RECORDS WITHIN A DATE RANGE
        public static List<AttendanceRecord> GetRecordsByDateRange(
            DateTime fromDate,
            DateTime toDate)
        {
            return records.FindAll(record =>
                record.AttendanceDate.Date >= fromDate.Date &&
                record.AttendanceDate.Date <= toDate.Date);
        }

        // DELETE ATTENDANCE RECORD
        public static bool DeleteRecord(
            int employeeId,
            DateTime attendanceDate)
        {
            AttendanceRecord record = records.Find(item =>
                item.EmployeeId == employeeId &&
                item.AttendanceDate.Date == attendanceDate.Date);

            if (record != null)
            {
                records.Remove(record);
                return true;
            }

            return false;
        }
    }
}
