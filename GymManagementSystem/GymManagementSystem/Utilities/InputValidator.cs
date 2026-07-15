using System.Text.RegularExpressions;

namespace GymManagementSystem.Utilities
{
    /// <summary>
    /// Centralised input validation rules for all authentication forms.
    /// Every method returns a named tuple: (bool IsValid, string ErrorMessage).
    /// An empty ErrorMessage means validation passed.
    /// </summary>
    public static class InputValidator
    {
        // ---------------------------------------------------------------
        // Username
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates a username.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Username is required.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Email
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates an email address:
        /// – Cannot be empty.
        /// – Must match standard email format (RFC 5322 simplified).
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email address is required.");

            email = email.Trim();

            // Standard email pattern
            const string pattern =
                @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(email, pattern))
                return (false, "Please enter a valid email address.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Login Password (basic — full rules only at registration)
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates the password field on the Login screen:
        /// – Cannot be empty.
        /// – Cannot have leading or trailing spaces.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateLoginPassword(string? password)
        {
            if (string.IsNullOrEmpty(password))
                return (false, "Password is required.");

            if (password != password.Trim())
                return (false, "Password cannot start or end with spaces.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Registration Password (full complexity rules)
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates a new password against the complexity policy:
        /// – 8–32 characters.
        /// – At least one uppercase letter.
        /// – At least one lowercase letter.
        /// – At least one digit.
        /// – At least one special character.
        /// – No spaces allowed.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidatePassword(string? password)
        {
            if (string.IsNullOrEmpty(password))
                return (false, "Password is required.");

            if (password.Contains(' '))
                return (false, "Password must not contain spaces.");

            if (password.Length < 8)
                return (false, "Password must be at least 8 characters long.");

            if (password.Length > 32)
                return (false, "Password must not exceed 32 characters.");

            if (!Regex.IsMatch(password, @"[A-Z]"))
                return (false, "Password must contain at least one uppercase letter.");

            if (!Regex.IsMatch(password, @"[a-z]"))
                return (false, "Password must contain at least one lowercase letter.");

            if (!Regex.IsMatch(password, @"[0-9]"))
                return (false, "Password must contain at least one digit.");

            if (!Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
                return (false, "Password must contain at least one special character (e.g. @, #, !).");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Confirm Password
        // ---------------------------------------------------------------
        /// <summary>
        /// Verifies that the confirmation password exactly matches the original.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateConfirmPassword(
            string? password,
            string? confirmPassword)
        {
            if (string.IsNullOrEmpty(confirmPassword))
                return (false, "Please confirm your password.");

            if (password != confirmPassword)
                return (false, "Passwords do not match.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Full Name
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates a full name:
        /// – Required.
        /// – 3–100 characters.
        /// – Letters and spaces only.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateFullName(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Full name is required.");

            fullName = fullName.Trim();

            if (fullName.Length < 3)
                return (false, "Full name must be at least 3 characters.");

            if (fullName.Length > 100)
                return (false, "Full name must not exceed 100 characters.");

            if (!Regex.IsMatch(fullName, @"^[a-zA-Z\s]+$"))
                return (false, "Full name can contain letters and spaces only.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Phone Number
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates a phone number:
        /// – Required.
        /// – Exactly 11 digits.
        /// – Numbers only.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidatePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return (false, "Phone number is required.");

            phone = phone.Trim();

            if (!Regex.IsMatch(phone, @"^\d{11}$"))
                return (false, "Phone number must be exactly 11 digits (numbers only).");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Date of Birth
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates a date of birth:
        /// – Required.
        /// – User must be at least 14 years old.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateDateOfBirth(DateTime? dob)
        {
            if (dob == null)
                return (false, "Date of birth is required.");

            // Calculate age properly (account for leap years, etc.)
            DateTime today = DateTime.Today;
            int age = today.Year - dob.Value.Year;
            if (dob.Value.Date > today.AddYears(-age))
                age--;

            if (age < 14)
                return (false, "You must be at least 14 years old to register.");

            if (age > 120)
                return (false, "Please enter a valid date of birth.");

            return (true, string.Empty);
        }

        // ---------------------------------------------------------------
        // Gender
        // ---------------------------------------------------------------
        /// <summary>
        /// Validates that a gender option has been selected.
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateGender(string? gender)
        {
            if (string.IsNullOrWhiteSpace(gender) || gender == "Select Gender")
                return (false, "Please select a gender.");

            return (true, string.Empty);
        }
    }
}
