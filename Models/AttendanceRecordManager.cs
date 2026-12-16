using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace tagUMpay
{
    public class AttendanceRecordManager
    {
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

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                const string findQuery = @"
                    SELECT attendanceId
                    FROM attendancerecordstb
                    WHERE employeeId = @employeeId AND attendanceDate = @attendanceDate
                    LIMIT 1;";

                object existingId = null;

                using (MySqlCommand findCmd = new MySqlCommand(findQuery, conn))
                {
                    findCmd.Parameters.AddWithValue("@employeeId", newRecord.EmployeeId);
                    findCmd.Parameters.AddWithValue("@attendanceDate", newRecord.AttendanceDate.Date);
                    existingId = findCmd.ExecuteScalar();
                }

                object timeInParam = newRecord.TimeIn.HasValue
                    ? (object)newRecord.TimeIn.Value.TimeOfDay
                    : DBNull.Value;

                object timeOutParam = newRecord.TimeOut.HasValue
                    ? (object)newRecord.TimeOut.Value.TimeOfDay
                    : DBNull.Value;

                if (existingId != null && existingId != DBNull.Value)
                {
                    int attendanceId = Convert.ToInt32(existingId);

                    const string updateQuery = @"
                        UPDATE attendancerecordstb
                        SET status = @status,
                            timeIn = @timeIn,
                            timeOut = @timeOut
                        WHERE attendanceId = @attendanceId;";

                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@status", newRecord.Status);
                        updateCmd.Parameters.AddWithValue("@timeIn", timeInParam);
                        updateCmd.Parameters.AddWithValue("@timeOut", timeOutParam);
                        updateCmd.Parameters.AddWithValue("@attendanceId", attendanceId);

                        updateCmd.ExecuteNonQuery();
                        newRecord.AttendanceId = attendanceId;
                        return true;
                    }
                }
                else
                {
                    const string insertQuery = @"
                        INSERT INTO attendancerecordstb
                        (employeeId, attendanceDate, timeIn, timeOut, status)
                        VALUES
                        (@employeeId, @attendanceDate, @timeIn, @timeOut, @status);
                        SELECT LAST_INSERT_ID();";

                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@employeeId", newRecord.EmployeeId);
                        insertCmd.Parameters.AddWithValue("@attendanceDate", newRecord.AttendanceDate.Date);
                        insertCmd.Parameters.AddWithValue("@timeIn", timeInParam);
                        insertCmd.Parameters.AddWithValue("@timeOut", timeOutParam);
                        insertCmd.Parameters.AddWithValue("@status", newRecord.Status);

                        newRecord.AttendanceId = Convert.ToInt32(insertCmd.ExecuteScalar());
                        return true;
                    }
                }
            }
        }

        // GET ALL ATTENDANCE RECORDS
        public static List<AttendanceRecord> GetAllRecords()
        {
            List<AttendanceRecord> records = new List<AttendanceRecord>();

            const string query = @"
                SELECT attendanceId, employeeId, attendanceDate, timeIn, timeOut, status
                FROM attendancerecordstb
                ORDER BY attendanceDate ASC, attendanceId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    records.Add(MapAttendanceRecord(reader));
                }
            }

            return records;
        }

        // GET RECORDS BY EMPLOYEE
        public static List<AttendanceRecord> GetRecordsByEmployee(int employeeId)
        {
            List<AttendanceRecord> records = new List<AttendanceRecord>();

            const string query = @"
                SELECT attendanceId, employeeId, attendanceDate, timeIn, timeOut, status
                FROM attendancerecordstb
                WHERE employeeId = @employeeId
                ORDER BY attendanceDate ASC, attendanceId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(MapAttendanceRecord(reader));
                    }
                }
            }

            return records;
        }

        // GET RECORDS WITHIN A DATE RANGE
        public static List<AttendanceRecord> GetRecordsByDateRange(
            DateTime fromDate,
            DateTime toDate)
        {
            List<AttendanceRecord> records = new List<AttendanceRecord>();

            const string query = @"
                SELECT attendanceId, employeeId, attendanceDate, timeIn, timeOut, status
                FROM attendancerecordstb
                WHERE attendanceDate >= @fromDate AND attendanceDate <= @toDate
                ORDER BY attendanceDate ASC, attendanceId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                cmd.Parameters.AddWithValue("@toDate", toDate.Date);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(MapAttendanceRecord(reader));
                    }
                }
            }

            return records;
        }

        // DELETE ATTENDANCE RECORD
        public static bool DeleteRecord(
            int employeeId,
            DateTime attendanceDate)
        {
            const string query = @"
                DELETE FROM attendancerecordstb
                WHERE employeeId = @employeeId AND attendanceDate = @attendanceDate;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", employeeId);
                cmd.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static AttendanceRecord MapAttendanceRecord(MySqlDataReader reader)
        {
            DateTime attendanceDate = reader.GetDateTime("attendanceDate").Date;
            int timeInOrdinal = reader.GetOrdinal("timeIn");
            int timeOutOrdinal = reader.GetOrdinal("timeOut");

            DateTime? timeIn = null;
            if (!reader.IsDBNull(timeInOrdinal))
            {
                TimeSpan inSpan = (TimeSpan)reader.GetValue(timeInOrdinal);
                timeIn = attendanceDate.Add(inSpan);
            }

            DateTime? timeOut = null;
            if (!reader.IsDBNull(timeOutOrdinal))
            {
                TimeSpan outSpan = (TimeSpan)reader.GetValue(timeOutOrdinal);
                timeOut = attendanceDate.Add(outSpan);
            }

            return new AttendanceRecord
            {
                AttendanceId = reader.GetInt32("attendanceId"),
                EmployeeId = reader.GetInt32("employeeId"),
                AttendanceDate = attendanceDate,
                Status = reader.GetString("status"),
                TimeIn = timeIn,
                TimeOut = timeOut
            };
        }
    }
}