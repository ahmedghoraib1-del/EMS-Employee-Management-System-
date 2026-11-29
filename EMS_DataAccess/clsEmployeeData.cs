using EMS_DataAccess_Layer;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Reflection;
namespace EMS_DataAccess
{
    public class clsEmployeeData
    {

        public int AddNewEmployee(string firstName, string lastName, string email,
    string address, decimal salary, byte gender, DateTime dateOfBirth,
    DateTime startDate, string phone, int departmentID)
        {
            const string query = @"
        INSERT INTO Employees
            (FirstName, LastName, Email, Address, Salary, Gender,
             DateOfBirth, StartDate, Phone, DepartmentId)
        VALUES
            (@FirstName, @LastName, @Email, @Address, @Salary, @Gender,
             @DateOfBirth, @StartDate, @Phone, @DepartmentId);
        SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Salary", salary);
                command.Parameters.AddWithValue("@Gender", gender);
                command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DepartmentID", departmentID);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }


        public static bool UpdateEmployee(int employeeId, string firstName,
     string lastName, string email, string address,
     decimal salary, byte gender, DateTime dateOfBirth,
     DateTime startDate, string phone, int departmentId)
        {
            const string query = @"
        UPDATE Employees
        SET FirstName    = @FirstName,
            LastName     = @LastName,
            Email        = @Email,
            Address      = @Address,
            Salary       = @Salary,
            Gender       = @Gender,
            DateOfBirth  = @DateOfBirth,
            StartDate    = @StartDate,
            Phone        = @Phone,
            DepartmentId = @DepartmentId,
            UpdatedAt    = SYSUTCDATETIME()
        WHERE EmployeeId = @EmployeeId
          AND IsActive = 1;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Salary", salary);
                command.Parameters.AddWithValue("@Gender", gender);
                command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DepartmentId", departmentId);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }


        public static bool DeactivateEmployee(int employeeId, string deactivationReason)
        {
            const string query = @"
        UPDATE Employees
        SET IsActive           = 0,
            DeactivationReason = @DeactivationReason,
            DeactivationDate   = SYSUTCDATETIME(),
            UpdatedAt          = SYSUTCDATETIME()
        WHERE EmployeeId = @EmployeeId
          AND IsActive = 1;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.Parameters.AddWithValue("@DeactivationReason", deactivationReason);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public static bool GetEmployeeById(int employeeId, ref string firstName,
     ref string lastName, ref string email, ref string? address,
     ref decimal salary, ref byte gender, ref DateTime dateOfBirth,
     ref DateTime startDate, ref string? phone, ref int departmentId,
     ref bool isActive)
        {
            const string query = @"
        SELECT FirstName, LastName, Email, Address, Salary, Gender,
               DateOfBirth, StartDate, Phone, DepartmentId, IsActive
        FROM Employees
        WHERE EmployeeId = @EmployeeId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    firstName = (string)reader["FirstName"];
                    lastName = (string)reader["LastName"];
                    email = (string)reader["Email"];
                    address = reader["Address"] == DBNull.Value ? null : (string)reader["Address"];
                    salary = (decimal)reader["Salary"];
                    gender = (byte)reader["Gender"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    startDate = (DateTime)reader["StartDate"];
                    phone = reader["Phone"] == DBNull.Value ? null : (string)reader["Phone"];
                    departmentId = (int)reader["DepartmentId"];
                    isActive = (bool)reader["IsActive"];

                    return true;
                }
            }
        }

        public static DataTable GetAllEmployees(bool includeInactive = false)
        {
            var dt = new DataTable();

            const string query = @"
        SELECT EmployeeId, FirstName, LastName, Email, Phone, Address,
               Salary, Gender, DateOfBirth, StartDate, IsActive,
               DeactivationReason, DeactivationDate, UpdatedAt, DepartmentId
        FROM Employees
        WHERE (@IncludeInactive = 1 OR IsActive = 1);";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IncludeInactive", includeInactive);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

 


    }


    }
         