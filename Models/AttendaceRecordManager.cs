
using System;
using System.Collections.Generic;

namespace tagUMpay
{
    public class AttendanceRecordManager
    {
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

            if (newRecord.Status == "Present")
            {
                // At least one time entry must be provided.
                if (newRecord.TimeIn == null &&
                    newRecord.TimeOut == null)
                {
                    return false;
                }

                // If both times exist, Time Out must be later.
                if (newRecord.TimeIn != null &&
                    newRecord.TimeOut != null &&
                    newRecord.TimeOut <= newRecord.TimeIn)
                {
                    return false;
                }
            }
            else if (newRecord.Status == "Absent")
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
                if (newRecord.Status == "Absent")
                {
                    existingRecord.Status = "Absent";
                    existingRecord.TimeIn = null;
                    existingRecord.TimeOut = null;
                }
                else
                {
                    existingRecord.Status = "Present";

                    // Only update the time that was submitted.
                    if (newRecord.TimeIn != null)
                    {
                        existingRecord.TimeIn = newRecord.TimeIn;
                    }

                    if (newRecord.TimeOut != null)
                    {
                        existingRecord.TimeOut = newRecord.TimeOut;
                    }

                    // Validate the combined record.
                    if (existingRecord.TimeIn != null &&
                        existingRecord.TimeOut != null &&
                        existingRecord.TimeOut <= existingRecord.TimeIn)
                    {
                        return false;
                    }
                }
            }
            else
            {
                records.Add(newRecord);
            }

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

