using EMS_DataAccess;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace EMS_Business_Layer
{
    public class clsEmployee
    {
        enum enMode { Add = 0, Update = 1 };
        enMode mode = enMode.Add;
        public string firstName { set; get; } = string.Empty;
        public string lastName { set; get; } = string.Empty;
        public string email { set; get; } = string.Empty;
        public string Address { set; get; } = string.Empty;
        public decimal salary { set; get; } = 0;
        public byte gender { set; get; } = 0;
        public DateTime dateOfBirth { set; get; }
        public DateTime startDate { set; get; }
        public string phone { set; get; } = string.Empty;

        public int departmentID { set; get; } = 0;

        public int EmployeeId { get; private set; } //
        public bool IsActive { get; private set; } = true;    //


       public clsEmployee()
        {
            this.mode = enMode.Add;
        }
        private clsEmployee(int employeeId, string firstName, string lastName,
     string email, string address, decimal salary, byte gender,
     DateTime dateOfBirth, DateTime startDate, string phone,
     int departmentId, bool isActive)
        {
            this.EmployeeId = employeeId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.Address = address;
            this.salary = salary;
            this.gender = gender;
            this.dateOfBirth = dateOfBirth;
            this.startDate = startDate;
            this.phone = phone;
            this.departmentID = departmentId;
            this.IsActive = isActive;

            this.mode = enMode.Update;
        }


        public string ErrorMessage { get; private set; } = string.Empty;

        private bool _AddEmployee()
        {
            try
            {
                this.EmployeeId = clsEmployeeData.AddNewEmployee(
                    this.firstName, this.lastName, this.email, this.Address,
                    this.salary, this.gender, this.dateOfBirth, this.startDate,
                    this.phone, this.departmentID);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ErrorMessage = "This email is already used by another employee.";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ErrorMessage = "The selected department does not exist.";
                return false;
            }

            if (this.EmployeeId > 0)
            {
                mode = enMode.Update;
                return true;
            }

            ErrorMessage = "The employee could not be saved.";
            return false;
        }

        private bool _UpdateEmployee()
        {
            ErrorMessage = string.Empty;
            bool isUpdated = false;

            try
            {
                isUpdated = clsEmployeeData.UpdateEmployee(this.EmployeeId,
                    this.firstName, this.lastName, this.email, this.Address,
                    this.salary, this.gender, this.dateOfBirth, this.startDate,
                    this.phone, this.departmentID);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ErrorMessage = "This email is already used by another employee.";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ErrorMessage = "The selected department does not exist.";
                return false;
            }

            if (!isUpdated)
                ErrorMessage = "The employee was not found, or is deactivated and cannot be edited.";

            return isUpdated;
        }

        public static bool Deactivate(int employeeId, string reason, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (employeeId <= 0)
            {
                errorMessage = "Invalid employee ID.";
                return false;
            }

            reason = reason?.Trim() ?? string.Empty;

            if (reason.Length == 0)
            {
                errorMessage = "A deactivation reason is required.";
                return false;
            }

            if (reason.Length > 200)
            {
                errorMessage = "The reason must be 200 characters or fewer.";
                return false;
            }

            if (!clsEmployeeData.DeactivateEmployee(employeeId, reason))
            {
                errorMessage = "The employee was not found, or is already deactivated.";
                return false;
            }

            return true;
        }

        public static clsEmployee? Find(int employeeId)
        {
            string firstName = "", lastName = "", email = "", address = "", phone = "";
            decimal salary = 0;
            byte gender = 0;
            DateTime dateOfBirth = default, startDate = default;
            int departmentId = 0;
            bool isActive = false;

            if (!clsEmployeeData.GetEmployeeById(employeeId, ref firstName, ref lastName,
                    ref email, ref address, ref salary, ref gender, ref dateOfBirth,
                    ref startDate, ref phone, ref departmentId, ref isActive))
            {
                return null;
            }

            return new clsEmployee(employeeId, firstName, lastName, email, address,
                salary, gender, dateOfBirth, startDate, phone, departmentId, isActive);
        }


        public static DataTable GetAllEmployees(bool includeInactive = false)
        {
            return clsEmployeeData.GetAllEmployees(includeInactive);
        }

        

        public bool Save()
        {
            ErrorMessage = string.Empty;

            if (!Validate())
                return false;

            switch (mode)
            {
                case enMode.Add:
                    return _AddEmployee();

                case enMode.Update:
                    return _UpdateEmployee();
            }

            return false;
        }


        private bool Validate()
        {
            ErrorMessage = string.Empty;

            // الأسماء
            firstName = firstName?.Trim() ?? string.Empty;
            lastName = lastName?.Trim() ?? string.Empty;

            if (firstName.Length == 0 || firstName.Length > 50)
            {
                ErrorMessage = "First name is required (50 characters max).";
                return false;
            }

            if (lastName.Length == 0 || lastName.Length > 50)
            {
                ErrorMessage = "Last name is required (50 characters max).";
                return false;
            }

            // الإيميل
            email = email?.Trim() ?? string.Empty;

            if (email.Length == 0 || email.Length > 100 || !IsValidEmail(email))
            {
                ErrorMessage = "A valid email is required (100 characters max).";
                return false;
            }

            // العنوان والتليفون
            Address = Address?.Trim() ?? string.Empty;
            phone = phone?.Trim() ?? string.Empty;

            if (Address.Length == 0 || Address.Length > 200)
            {
                ErrorMessage = "Address is required (200 characters max).";
                return false;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            {
                ErrorMessage = "Phone must contain 7 to 15 digits (a leading + is allowed).";
                return false;
            }

            // المرتب
            if (salary <= 0 || salary >= 100_000_000m)
            {
                ErrorMessage = "Salary must be greater than zero and below 100,000,000.";
                return false;
            }

            // النوع (1 = ذكر، 2 = أنثى)
            if (gender != 1 && gender != 2)
            {
                ErrorMessage = "Gender must be 1 (male) or 2 (female).";
                return false;
            }

            // تاريخ الميلاد والسن
            DateTime today = DateTime.Today;

            if (dateOfBirth.Year < 1900 || dateOfBirth.Date >= today)
            {
                ErrorMessage = "Date of birth must be in the past.";
                return false;
            }

            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;

            if (age < 18)
            {
                ErrorMessage = "The employee must be at least 18 years old.";
                return false;
            }

            // تاريخ البداية
            if (startDate.Year < 1900 || startDate.Date < dateOfBirth.Date.AddYears(18))
            {
                ErrorMessage = "Start date is not valid.";
                return false;
            }

            // القسم
            if (departmentID <= 0)
            {
                ErrorMessage = "A department must be selected.";
                return false;
            }

            return true;
        }

        private static bool IsValidEmail(string value)
        {
            try
            {
                var parsed = new MailAddress(value);
                return parsed.Address == value && parsed.Host.Contains('.');
            }
            catch (FormatException)
            {
                return false;
            }
        }

       




    }
}
