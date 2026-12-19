namespace Studify.Common;

// String constants used across Studify (no enums are used in this project).
public static class AppConstants
{
    public const string AppName = "Studify";

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Student = "Student";
        public const string SuperAdminEmail = "mhassanaziz.2005@gmail.com";

        public static readonly string[] All = [Admin, Student];

        public static bool IsSuperAdminEmail(string? email) =>
            !string.IsNullOrWhiteSpace(email) &&
            string.Equals(email.Trim(), SuperAdminEmail, StringComparison.OrdinalIgnoreCase);
    }

    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string StudentOnly = "StudentOnly";
    }

    public static class AuthProviders
    {
        public const string Password = "password";
        public const string Google = "google.com";
        public const string Firebase = "firebase";
    }

    public static class DegreeLevels
    {
        public const string Bachelors = "Bachelor's";
        public const string Masters = "Master's";
        public const string PhD = "PhD / Doctorate";
        public const string Postdoctoral = "Postdoctoral";
        public const string Diploma = "Diploma / Certificate";

        public static readonly string[] All =
        [
            Bachelors,
            Masters,
            PhD,
            Postdoctoral,
            Diploma
        ];
    }

    public static class ScholarshipTypes
    {
        public const string FullyFunded = "Fully Funded";
        public const string PartiallyFunded = "Partially Funded";
        public const string TuitionWaiver = "Tuition Waiver";
        public const string Grant = "Grant";
        public const string Fellowship = "Fellowship";

        public static readonly string[] All =
        [
            FullyFunded,
            PartiallyFunded,
            TuitionWaiver,
            Grant,
            Fellowship
        ];
    }

    public static class FieldsOfStudy
    {
        public static readonly string[] All =
        [
            "Computer Science & IT",
            "Engineering & Technology",
            "Business & Economics",
            "Health & Medicine",
            "Natural Sciences",
            "Social Sciences & Humanities",
            "Law",
            "Arts & Design",
            "Education",
            "Agriculture & Environment"
        ];
    }

    // Keywords used by the "Language Proficiency" filter (matched with a contains search).
    public static class LanguageTests
    {
        public static readonly string[] All =
        [
            "IELTS",
            "TOEFL",
            "PTE",
            "Duolingo",
            "JLPT",
            "None Required"
        ];
    }

    public static class Countries
    {
        public static readonly string[] Popular =
        [
            "United States",
            "United Kingdom",
            "Germany",
            "Canada",
            "Australia",
            "Japan",
            "Sweden",
            "Switzerland",
            "China",
            "Netherlands"
        ];
    }

    public static class UpdateTypes
    {
        public const string General = "General";
        public const string DeadlineChange = "Deadline Change";
        public const string EligibilityChange = "Eligibility Change";
        public const string Announcement = "Announcement";

        public static readonly string[] All = [General, DeadlineChange, EligibilityChange, Announcement];
    }

    public static class NotificationTypes
    {
        public const string Welcome = "Welcome";
        public const string Subscription = "Subscription";
        public const string Deadline = "Deadline";
        public const string Update = "Update";
        public const string NewScholarship = "NewScholarship";
    }

    public static class SortOptions
    {
        public const string Deadline = "deadline";
        public const string Newest = "newest";
        public const string Popular = "popular";
        public const string Title = "title";
    }
}
