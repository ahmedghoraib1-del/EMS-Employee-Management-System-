using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EMS_DataAccess
{
    public class clsDepartmetnsDate
    {
        public static int AddNewDepartment(string departmentName)
        {
            const string query = @"
        INSERT INTO Departments (DepartmentName)
        VALUES (@DepartmentName);
        SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DepartmentName", departmentName);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static bool UpdateDepartment(int departmentId, string departmentName)
        {
            const string query = @"
        UPDATE Departments
        SET DepartmentName = @DepartmentName
        WHERE DepartmentId = @DepartmentId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                command.Parameters.AddWithValue("@DepartmentName", departmentName);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }


        public static bool GetDepartmentById(int departmentId, ref string departmentName)
        {
            const string query = @"
        SELECT DepartmentName
        FROM Departments
        WHERE DepartmentId = @DepartmentId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    departmentName = (string)reader["DepartmentName"];

                    return true;
                }
            }
        }

        public static DataTable GetAllDepartments()
        {
            var dt = new DataTable();

            const string query = @"
        SELECT DepartmentId, DepartmentName
        FROM Departments
        ORDER BY DepartmentName;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }


        public static bool DeleteDepartment(int departmentId)
        {
            const string query = @"
        DELETE FROM Departments
        WHERE DepartmentId = @DepartmentId;";

            using (var connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}
