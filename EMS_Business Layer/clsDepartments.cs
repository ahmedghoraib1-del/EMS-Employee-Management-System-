using EMS_DataAccess;
using Microsoft.Data.SqlClient;
using System.Data;


namespace EMS_Business_Layer
{
    public class clsDepartment
    {
        private enum enMode { Add = 0, Update = 1 }
        private enMode _mode = enMode.Add;

        public int DepartmentId { get; private set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string ErrorMessage { get; private set; } = string.Empty;

        public clsDepartment()
        {
            _mode = enMode.Add;
        }

        private clsDepartment(int departmentId, string departmentName)
        {
            DepartmentId = departmentId;
            DepartmentName = departmentName;
            _mode = enMode.Update;
        }


        private bool _AddDepartment()
        {
            try
            {
                this.DepartmentId = clsDepartmentData.AddNewDepartment(this.DepartmentName);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ErrorMessage = "A department with this name already exists.";
                return false;
            }

            if (this.DepartmentId > 0)
            {
                _mode = enMode.Update;
                return true;
            }

            ErrorMessage = "The department could not be saved.";
            return false;
        }


        private bool _UpdateDepartment()
        {
            ErrorMessage = string.Empty;
            bool isUpdated = false;

            try
            {
                isUpdated = clsDepartmentData.UpdateDepartment(this.DepartmentId, this.DepartmentName);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ErrorMessage = "A department with this name already exists.";
                return false;
            }

            if (!isUpdated)
                ErrorMessage = "The department was not found.";

            return isUpdated;
        }


        public static clsDepartment? Find(int departmentId)
        {
            string departmentName = string.Empty;

            if (!clsDepartmentData.GetDepartmentById(departmentId, ref departmentName))
                return null;

            return new clsDepartment(departmentId, departmentName);
        }

        public static DataTable GetAllDepartments()
        {
            return clsDepartmentData.GetAllDepartments();
        }


        public static bool DeleteDepartment(int departmentId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (departmentId <= 0)
            {
                errorMessage = "Invalid department ID.";
                return false;
            }

            try
            {
                if (!clsDepartmentData.DeleteDepartment(departmentId))
                {
                    errorMessage = "The department was not found.";
                    return false;
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                errorMessage = "The department has employees and cannot be deleted.";
                return false;
            }

            return true;
        }

        private const int MaxNameLength = 50;   
        private bool Validate()
        {
            ErrorMessage = string.Empty;

           DepartmentName = DepartmentName?.Trim() ?? string.Empty;

            if (DepartmentName.Length == 0)
            {
                ErrorMessage = "Department name is required.";
                return false;
            }

            if (DepartmentName.Length > MaxNameLength)
            {
                ErrorMessage = $"Department name must be {MaxNameLength} characters or fewer.";
                return false;
            }

            return true;
        }

        public  bool Save()
        {
            ErrorMessage = string.Empty;

            if (!Validate())
                return false;

            switch (_mode)
            {
                case enMode.Add:
                    return _AddDepartment();

                case enMode.Update:
                    return _UpdateDepartment();
            }

            return false;
        }
    }
}
