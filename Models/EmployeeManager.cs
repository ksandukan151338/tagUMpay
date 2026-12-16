using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace tagUMpay
{
    public class EmployeeManager
    {
        // ADD EMPLOYEE
        public static bool AddEmployee(Employee employee)
        {
            if (employee == null || string.IsNullOrWhiteSpace(employee.Username))
                return false;

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                // Check duplicate username
                const string checkUserQuery =
                    "SELECT COUNT(*) FROM userstb WHERE username = @username;";

                using (MySqlCommand checkCmd = new MySqlCommand(checkUserQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", employee.Username.Trim());
                    long existingCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                        return false;
                }

                // Verify position exists to satisfy foreign key
                const string checkPosQuery =
                    "SELECT COUNT(*) FROM positionstb WHERE positionId = @positionId;";

                using (MySqlCommand posCmd = new MySqlCommand(checkPosQuery, conn))
                {
                    posCmd.Parameters.AddWithValue("@positionId", employee.PositionId);
                    long posCount = Convert.ToInt64(posCmd.ExecuteScalar());
                    if (posCount == 0)
                        return false;
                }

                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertUserQuery = @"
                            INSERT INTO userstb (username, passwordHash, role)
                            VALUES (@username, @passwordHash, 'Employee');
                            SELECT LAST_INSERT_ID();";

                        using (MySqlCommand userCmd = new MySqlCommand(insertUserQuery, conn, transaction))
                        {
                            userCmd.Parameters.AddWithValue("@username", employee.Username.Trim());
                            userCmd.Parameters.AddWithValue("@passwordHash", employee.PasswordHash);
                            employee.UserId = Convert.ToInt32(userCmd.ExecuteScalar());
                        }

                        const string insertEmpQuery = @"
                            INSERT INTO employeestb
                            (userId, firstName, middleName, lastName, nameExtension, fullName, positionId, contactInfo, employmentStatus)
                            VALUES
                            (@userId, @firstName, @middleName, @lastName, @nameExtension, @fullName, @positionId, @contactInfo, @employmentStatus);
                            SELECT LAST_INSERT_ID();";

                        using (MySqlCommand empCmd = new MySqlCommand(insertEmpQuery, conn, transaction))
                        {
                            empCmd.Parameters.AddWithValue("@userId", employee.UserId);
                            empCmd.Parameters.AddWithValue("@firstName", employee.FirstName.Trim());
                            empCmd.Parameters.AddWithValue("@middleName", employee.MiddleName.Trim());
                            empCmd.Parameters.AddWithValue("@lastName", employee.LastName.Trim());
                            empCmd.Parameters.AddWithValue("@nameExtension", employee.NameExtension.Trim());
                            empCmd.Parameters.AddWithValue("@fullName", employee.FullName);
                            empCmd.Parameters.AddWithValue("@positionId", employee.PositionId);
                            empCmd.Parameters.AddWithValue("@contactInfo", employee.ContactInfo.Trim());
                            empCmd.Parameters.AddWithValue("@employmentStatus", employee.EmploymentStatus);

                            employee.EmployeeId = Convert.ToInt32(empCmd.ExecuteScalar());
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // GET ALL EMPLOYEES
        public static List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            const string query = @"
                SELECT e.employeeId, e.userId, e.firstName, e.middleName, e.lastName,
                       e.nameExtension, e.positionId, e.contactInfo, e.employmentStatus,
                       u.username, u.passwordHash
                FROM employeestb e
                INNER JOIN userstb u ON e.userId = u.userId
                ORDER BY e.employeeId ASC;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    employees.Add(MapEmployee(reader));
                }
            }

            return employees;
        }

        // FIND EMPLOYEE BY ID
        public static Employee GetEmployeeById(int employeeId)
        {
            const string query = @"
                SELECT e.employeeId, e.userId, e.firstName, e.middleName, e.lastName,
                       e.nameExtension, e.positionId, e.contactInfo, e.employmentStatus,
                       u.username, u.passwordHash
                FROM employeestb e
                INNER JOIN userstb u ON e.userId = u.userId
                WHERE e.employeeId = @employeeId
                LIMIT 1;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@employeeId", employeeId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEmployee(reader);
                    }
                }
            }

            return null;
        }

        // FIND EMPLOYEE BY USERNAME
        public static Employee GetEmployeeByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            const string query = @"
                SELECT e.employeeId, e.userId, e.firstName, e.middleName, e.lastName,
                       e.nameExtension, e.positionId, e.contactInfo, e.employmentStatus,
                       u.username, u.passwordHash
                FROM employeestb e
                INNER JOIN userstb u ON e.userId = u.userId
                WHERE u.username = @username AND u.role = 'Employee'
                LIMIT 1;";

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username.Trim());

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEmployee(reader);
                    }
                }
            }

            return null;
        }

        // UPDATE EMPLOYEE
        public static bool UpdateEmployee(Employee updatedEmployee)
        {
            if (updatedEmployee == null)
                return false;

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                // Ensure username is not used by another account
                const string checkUserQuery = @"
                    SELECT COUNT(*) FROM userstb
                    WHERE username = @username AND userId <> @userId;";

                using (MySqlCommand checkCmd = new MySqlCommand(checkUserQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", updatedEmployee.Username.Trim());
                    checkCmd.Parameters.AddWithValue("@userId", updatedEmployee.UserId);

                    long existingCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                        return false;
                }

                // Verify position exists
                const string checkPosQuery =
                    "SELECT COUNT(*) FROM positionstb WHERE positionId = @positionId;";

                using (MySqlCommand posCmd = new MySqlCommand(checkPosQuery, conn))
                {
                    posCmd.Parameters.AddWithValue("@positionId", updatedEmployee.PositionId);
                    if (Convert.ToInt64(posCmd.ExecuteScalar()) == 0)
                        return false;
                }

                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        const string updateEmpQuery = @"
                            UPDATE employeestb
                            SET firstName = @firstName,
                                middleName = @middleName,
                                lastName = @lastName,
                                nameExtension = @nameExtension,
                                fullName = @fullName,
                                positionId = @positionId,
                                contactInfo = @contactInfo,
                                employmentStatus = @employmentStatus
                            WHERE employeeId = @employeeId;";

                        using (MySqlCommand empCmd = new MySqlCommand(updateEmpQuery, conn, transaction))
                        {
                            empCmd.Parameters.AddWithValue("@firstName", updatedEmployee.FirstName.Trim());
                            empCmd.Parameters.AddWithValue("@middleName", updatedEmployee.MiddleName.Trim());
                            empCmd.Parameters.AddWithValue("@lastName", updatedEmployee.LastName.Trim());
                            empCmd.Parameters.AddWithValue("@nameExtension", updatedEmployee.NameExtension.Trim());
                            empCmd.Parameters.AddWithValue("@fullName", updatedEmployee.FullName);
                            empCmd.Parameters.AddWithValue("@positionId", updatedEmployee.PositionId);
                            empCmd.Parameters.AddWithValue("@contactInfo", updatedEmployee.ContactInfo.Trim());
                            empCmd.Parameters.AddWithValue("@employmentStatus", updatedEmployee.EmploymentStatus);
                            empCmd.Parameters.AddWithValue("@employeeId", updatedEmployee.EmployeeId);

                            int rowsAffected = empCmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        bool hasNewPassword = !string.IsNullOrWhiteSpace(updatedEmployee.PasswordHash);
                        string updateUserQuery = hasNewPassword
                            ? "UPDATE userstb SET username = @username, passwordHash = @passwordHash WHERE userId = @userId;"
                            : "UPDATE userstb SET username = @username WHERE userId = @userId;";

                        using (MySqlCommand userCmd = new MySqlCommand(updateUserQuery, conn, transaction))
                        {
                            userCmd.Parameters.AddWithValue("@username", updatedEmployee.Username.Trim());
                            userCmd.Parameters.AddWithValue("@userId", updatedEmployee.UserId);
                            if (hasNewPassword)
                            {
                                userCmd.Parameters.AddWithValue("@passwordHash", updatedEmployee.PasswordHash);
                            }

                            userCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // DELETE EMPLOYEE
        public static bool DeleteEmployee(int employeeId)
        {
            // Protect the sample employee account
            if (employeeId == 101)
            {
                return false;
            }

            using (MySqlConnection conn = DatabaseHelper.GetConnection())
            {
                int userId = 0;

                const string findUserQuery =
                    "SELECT userId FROM employeestb WHERE employeeId = @employeeId LIMIT 1;";

                using (MySqlCommand findCmd = new MySqlCommand(findUserQuery, conn))
                {
                    findCmd.Parameters.AddWithValue("@employeeId", employeeId);
                    object result = findCmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        return false;

                    userId = Convert.ToInt32(result);
                }

                // Deleting from userstb cascades to employeestb, attendancerecordstb, and payrollrecordstb.
                const string deleteUserQuery =
                    "DELETE FROM userstb WHERE userId = @userId;";

                using (MySqlCommand deleteCmd = new MySqlCommand(deleteUserQuery, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@userId", userId);
                    return deleteCmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private static Employee MapEmployee(MySqlDataReader reader)
        {
            int middleOrdinal = reader.GetOrdinal("middleName");
            int extOrdinal = reader.GetOrdinal("nameExtension");

            return new Employee
            {
                EmployeeId = reader.GetInt32("employeeId"),
                UserId = reader.GetInt32("userId"),
                FirstName = reader.GetString("firstName"),
                MiddleName = reader.IsDBNull(middleOrdinal) ? "" : reader.GetString(middleOrdinal),
                LastName = reader.GetString("lastName"),
                NameExtension = reader.IsDBNull(extOrdinal) ? "" : reader.GetString(extOrdinal),
                PositionId = reader.GetInt32("positionId"),
                ContactInfo = reader.GetString("contactInfo"),
                EmploymentStatus = reader.GetString("employmentStatus"),
                Username = reader.GetString("username"),
                PasswordHash = reader.GetString("passwordHash")
            };
        }
    }
}