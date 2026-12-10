using EMS_DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace EMS_Business_Layer
{
    // Allowed roles. [Authorize(Roles = "Admin,HR")] in the API must use these same values.
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string HR = "HR";
        public const string Viewer = "Viewer";

        private static readonly string[] _all = { Admin, HR, Viewer };

        // "admin " -> "Admin". Returns null if the role is not allowed.
        public static string? Normalize(string? role)
        {
            role = role?.Trim();
            return _all.FirstOrDefault(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
        }
    }

    public class clsUser
    {
        private enum enMode { Add = 0, Update = 1 }
        private enMode _mode = enMode.Add;

        private const int MinUsernameLength = 3;
        private const int MaxUsernameLength = 50;
        private const int MinPasswordLength = 8;
        private const int MaxPasswordLength = 100;

        public int UserId { get; private set; }
        public string Username { get; set; } = string.Empty;

        // Only used when creating a user. Find() and Login() never fill it.
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = UserRoles.Viewer;      // least privilege by default
        public bool IsActive { get; private set; } = true;
        public int EmployeeId { get; set; }
        public string ErrorMessage { get; private set; } = string.Empty;

        public clsUser()
        {
            _mode = enMode.Add;
        }

        private clsUser(int userId, string username, string role, bool isActive, int employeeId)
        {
            UserId = userId;
            Username = username;
            Role = role;
            IsActive = isActive;
            EmployeeId = employeeId;
            _mode = enMode.Update;
        }

        // ---------------------------------------------------------------
        // Add
        // ---------------------------------------------------------------

        private bool _AddUser()
        {
            try
            {
                UserId = clsUserData.AddNewUser(Username, Password, Role, IsActive, EmployeeId);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ErrorMessage = "This username is already taken, or this employee already has an account.";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ErrorMessage = "The selected employee does not exist.";
                return false;
            }

            if (UserId <= 0)
            {
                ErrorMessage = "The user could not be saved.";
                return false;
            }

            Password = string.Empty;
            _mode = enMode.Update;
            return true;
        }

        private bool Validate()
        {
            ErrorMessage = string.Empty;

            Username = Username?.Trim() ?? string.Empty;

            if (Username.Length < MinUsernameLength ||
                Username.Length > MaxUsernameLength ||
                !Regex.IsMatch(Username, @"^[A-Za-z0-9._-]+$"))
            {
                ErrorMessage = $"Username must be {MinUsernameLength} to {MaxUsernameLength} characters: letters, digits, '.', '_' or '-'.";
                return false;
            }

            if (!IsValidPassword(Password, out string passwordError))
            {
                ErrorMessage = passwordError;
                return false;
            }

            string? role = UserRoles.Normalize(Role);
            if (role == null)
            {
                ErrorMessage = "Role must be one of: Admin, HR, Viewer.";
                return false;
            }
            Role = role;

            if (EmployeeId <= 0)
            {
                ErrorMessage = "An employee must be selected.";
                return false;
            }

            var employee = clsEmployee.Find(EmployeeId);

            if (employee == null)
            {
                ErrorMessage = "The selected employee does not exist.";
                return false;
            }

            if (!employee.IsActive)
            {
                ErrorMessage = "You cannot create an account for a deactivated employee.";
                return false;
            }

            return true;
        }

        // Only creates new users. Existing users are changed with
        // ChangeRole, ResetPassword, ChangeOwnPassword or SetActive.
        public bool Save()
        {
            ErrorMessage = string.Empty;

            if (_mode == enMode.Update)
            {
                ErrorMessage = "Existing users are changed with ChangeRole, ResetPassword or SetActive.";
                return false;
            }

            if (!Validate())
                return false;

            return _AddUser();
        }

        // ---------------------------------------------------------------
        // Read
        // ---------------------------------------------------------------

        public static clsUser? Find(int userId)
        {
            string username = string.Empty, role = string.Empty;
            bool isActive = false;
            int employeeId = 0;

            if (!clsUserData.GetUserById(userId, ref username, ref role, ref isActive, ref employeeId))
                return null;

            return new clsUser(userId, username, role, isActive, employeeId);
        }

        public static DataTable GetAllUsers(bool includeInactive = false)
        {
            return clsUserData.GetAllUsers(includeInactive);
        }

        // ---------------------------------------------------------------
        // Login
        // ---------------------------------------------------------------

        // Returns the user on success, or null with a message.
        // The API generates the JWT from the returned user (UserId, Username, Role).
        public static clsUser? Login(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            const string invalid = "Invalid username or password.";

            username = username?.Trim() ?? string.Empty;

            if (username.Length == 0 || string.IsNullOrEmpty(password))
            {
                errorMessage = invalid;
                return null;
            }

            int userId = 0, employeeId = 0;
            string storedPassword = string.Empty, role = string.Empty;
            bool isActive = false;

            // Not found, deactivated employee, or wrong password: the same message for all three,
            // so nobody can find out which usernames exist.
            if (!clsUserData.GetUserByUsername(username, ref userId, ref storedPassword,
                    ref role, ref isActive, ref employeeId)
                || !VerifyPassword(password, storedPassword))
            {
                errorMessage = invalid;
                return null;
            }

            if (!isActive)
            {
                errorMessage = "This account is disabled.";
                return null;
            }

            return new clsUser(userId, username, role, isActive, employeeId);
        }

        // The ONLY place where passwords are compared.
        // When you move to hashing, change it here (BCrypt.Verify) and hash in _AddUser and ResetPassword.
        private static bool VerifyPassword(string plain, string stored)
        {
            return string.Equals(plain, stored, StringComparison.Ordinal);
        }

        private static bool IsValidPassword(string? password, out string error)
        {
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < MinPasswordLength ||
                password.Length > MaxPasswordLength)
            {
                error = $"Password must be {MinPasswordLength} to {MaxPasswordLength} characters.";
                return false;
            }

            return true;
        }

        // ---------------------------------------------------------------
        // Change role / password / status
        // ---------------------------------------------------------------

        private static bool IsAdmin(string role)
        {
            return string.Equals(role, UserRoles.Admin, StringComparison.OrdinalIgnoreCase);
        }

        private static int CountActiveAdmins()
        {
            DataTable users = clsUserData.GetAllUsers(false);

            return users.AsEnumerable()
                        .Count(r => IsAdmin(r.Field<string>("Role") ?? string.Empty));
        }

        public static bool ChangeRole(int userId, string role, out string errorMessage)
        {
            errorMessage = string.Empty;

            string? normalized = UserRoles.Normalize(role);

            if (normalized == null)
            {
                errorMessage = "Role must be one of: Admin, HR, Viewer.";
                return false;
            }

            var user = Find(userId);

            if (user == null)
            {
                errorMessage = "The user was not found.";
                return false;
            }

            // Never leave the system without an active Admin.
            if (user.IsActive && IsAdmin(user.Role) && normalized != UserRoles.Admin
                && CountActiveAdmins() <= 1)
            {
                errorMessage = "You cannot change the role of the last active Admin.";
                return false;
            }

            if (!clsUserData.ChangeUserRole(userId, normalized))
            {
                errorMessage = "The role could not be changed.";
                return false;
            }

            return true;
        }

        // Admin resets someone's password: the current password is not needed.
        //Admins only
        public static bool ResetPassword(int userId, string newPassword, out string errorMessage)
        {
            if (!IsValidPassword(newPassword, out errorMessage))
                return false;

            if (!clsUserData.ChangePassword(userId, newPassword))
            {
                errorMessage = "The user was not found.";
                return false;
            }

            return true;
        }

        // A user changes their own password: they must know the current one.
        public static bool ChangeOwnPassword(int userId, string currentPassword,
            string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            var user = Find(userId);

            if (user == null)
            {
                errorMessage = "The user was not found.";
                return false;
            }

            int id = 0, employeeId = 0;
            string storedPassword = string.Empty, role = string.Empty;
            bool isActive = false;

            if (!clsUserData.GetUserByUsername(user.Username, ref id, ref storedPassword,
                    ref role, ref isActive, ref employeeId)
                || !VerifyPassword(currentPassword, storedPassword))
            {
                errorMessage = "The current password is incorrect.";
                return false;
            }

            return ResetPassword(userId, newPassword, out errorMessage);
        }

        public static bool SetActive(int userId, bool isActive, out string errorMessage)
        {
            errorMessage = string.Empty;

            var user = Find(userId);

            if (user == null)
            {
                errorMessage = "The user was not found.";
                return false;
            }

            // Never leave the system without an active Admin.
            if (!isActive && user.IsActive && IsAdmin(user.Role) && CountActiveAdmins() <= 1)
            {
                errorMessage = "You cannot disable the last active Admin.";
                return false;
            }

            if (!clsUserData.SetUserActive(userId, isActive))
            {
                errorMessage = "The user could not be updated.";
                return false;
            }

            return true;
        }
    }
}