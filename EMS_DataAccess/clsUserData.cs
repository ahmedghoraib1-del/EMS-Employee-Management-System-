using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS_DataAccess_Layer
{
    internal class clsUserData
    {

        public static int AddNewUser(string username, string password,
string role, int employeeId)
        {
            const string query = @"
        INSERT INTO Users
            (Username, Password, Role, EmployeeId)
        VALUES
            (@Username, @Password, @Role, @EmployeeId);
        SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Role", role);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        //complete user functions and check all DAL



    }
}
