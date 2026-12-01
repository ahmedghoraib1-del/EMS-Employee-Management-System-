using Microsoft.Data.SqlClient;
using System.Data;
using System;
namespace EMS_DataAccess
{
    public class clsUserData
    {

        public static int AddNewUser(string username, string password,
    string role, bool isActive, int employeeId)
        {
            const string query = @"
        INSERT INTO Users
            (Username, Password, Role, IsActive, EmployeeId)
        VALUES
            (@Username, @Password, @Role, @IsActive, @EmployeeId);
        SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Role", role);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static bool GetUserByUsername(string username, ref int userId,
     ref string password, ref string role, ref bool isActive, ref int employeeId)
        {
            const string query = @"
        SELECT u.UserId, u.Password, u.Role, u.IsActive, u.EmployeeId
        FROM Users u
        INNER JOIN Employees e ON e.EmployeeId = u.EmployeeId
        WHERE u.Username = @Username
          AND e.IsActive = 1;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    userId = (int)reader["UserId"];
                    password = (string)reader["Password"];
                    role = (string)reader["Role"];
                    isActive = (bool)reader["IsActive"];
                    employeeId = (int)reader["EmployeeId"];

                    return true;
                }
            }
        }


        public static bool GetUserById(int userId, ref string username,
         ref string role, ref bool isActive, ref int employeeId)
        {
            const string query = @"
        SELECT Username, Role, IsActive, EmployeeId
        FROM Users
        WHERE UserId = @UserId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    username = (string)reader["Username"];
                    role = (string)reader["Role"];
                    isActive = (bool)reader["IsActive"];
                    employeeId = (int)reader["EmployeeId"];

                    return true;
                }
            }
        }


        public static DataTable GetAllUsers(bool includeInactive = false)
        {
            var dt = new DataTable();

            const string query = @"
        SELECT UserId, Username, Role, IsActive, CreatedAt, EmployeeId
        FROM Users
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


        public static bool ChangeUserRole(int userId, string role)
        {
            const string query = @"
        UPDATE Users
        SET Role = @Role
        WHERE UserId = @UserId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Role", role);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        
        }


        public static bool ChangePassword(int userId, string password)
        {
            const string query = @"
        UPDATE Users
        SET Password = @password
        WHERE UserId = @UserId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }

        }

        public static bool SetUserActive(int userId, bool isActive )
        {
            const string query = @"
        UPDATE Users
        SET IsActive = @isActive
        WHERE UserId = @UserId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }

        }


    }
}
