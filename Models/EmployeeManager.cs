
using System.Collections.Generic;

namespace tagUMpay
{
    public class EmployeeManager
    {
        // Temporary storage for employee records
        private static List<Employee> employees = new List<Employee>();

        // Automatically generates employee IDs
        private static int nextEmployeeId = 102;

        // Add the sample employee when the application starts
        static EmployeeManager()
        {
            Employee sampleEmployee = new Employee
            {
                EmployeeId = 101,
                UserId = 2,
                Username = "jdelacruz",
                PasswordHash = "emp123",
                FirstName = "Juan",
                MiddleName = "Dela",
                LastName = "Cruz",
                NameExtension = "",
                PositionId = 1,
                ContactInfo = "0917-555-0101",
                EmploymentStatus = "Regular"
            };

            employees.Add(sampleEmployee);
        }

        // ADD EMPLOYEE
        public static bool AddEmployee(Employee employee)
        {
            foreach (Employee emp in employees)
            {
                if (emp.Username == employee.Username)
                {
                    return false;
                }
            }

            employee.EmployeeId = nextEmployeeId;
            employee.UserId = nextEmployeeId;

            nextEmployeeId++;

            employees.Add(employee);

            return true;
        }

        // GET ALL EMPLOYEES
        public static List<Employee> GetAllEmployees()
        {
            return new List<Employee>(employees);
        }

        // FIND EMPLOYEE BY ID
        public static Employee GetEmployeeById(int employeeId)
        {
            foreach (Employee emp in employees)
            {
                if (emp.EmployeeId == employeeId)
                {
                    return emp;
                }
            }

            return null;
        }

        // FIND EMPLOYEE BY USERNAME
        public static Employee GetEmployeeByUsername(string username)
        {
            foreach (Employee emp in employees)
            {
                if (emp.Username == username)
                {
                    return emp;
                }
            }

            return null;
        }

        // UPDATE EMPLOYEE
        public static bool UpdateEmployee(Employee updatedEmployee)
        {
            foreach (Employee emp in employees)
            {
                if (emp.EmployeeId == updatedEmployee.EmployeeId)
                {
                    // Check if another employee uses the username
                    foreach (Employee other in employees)
                    {
                        if (other.EmployeeId != emp.EmployeeId &&
                            other.Username == updatedEmployee.Username)
                        {
                            return false;
                        }
                    }

                    emp.FirstName = updatedEmployee.FirstName;
                    emp.MiddleName = updatedEmployee.MiddleName;
                    emp.LastName = updatedEmployee.LastName;
                    emp.NameExtension = updatedEmployee.NameExtension;
                    emp.PositionId = updatedEmployee.PositionId;
                    emp.ContactInfo = updatedEmployee.ContactInfo;
                    emp.EmploymentStatus = updatedEmployee.EmploymentStatus;
                    emp.Username = updatedEmployee.Username;

                    // Only update password if a new one was entered
                    if (!string.IsNullOrWhiteSpace(updatedEmployee.PasswordHash))
                    {
                        emp.PasswordHash = updatedEmployee.PasswordHash;
                    }

                    return true;
                }
            }

            return false;
        }

        // DELETE EMPLOYEE
        public static bool DeleteEmployee(int employeeId)
        {
            // Protect the sample employee account
            if (employeeId == 101)
            {
                return false;
            }

            Employee employee = GetEmployeeById(employeeId);

            if (employee != null)
            {
                employees.Remove(employee);
                return true;
            }

            return false;
        }
    }
}
