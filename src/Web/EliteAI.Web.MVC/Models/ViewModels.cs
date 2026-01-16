using System.ComponentModel.DataAnnotations;

namespace EliteAI.Web.MVC.Models;

// Course List View Model
public class CourseListViewModel
{
    public List<CourseCardViewModel> Courses { get; set; } = new();
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public string? Category { get; set; }
    public string? Level { get; set; }
    public string? SearchQuery { get; set; }
}

// Course Detail View Model
public class CourseDetailViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Level { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Rating { get; set; }
    public int TotalReviews { get; set; }
    public int TotalStudents { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string InstructorBio { get; set; } = string.Empty;
    public string InstructorImageUrl { get; set; } = string.Empty;
    public List<string> WhatYouWillLearn { get; set; } = new();
    public List<string> Prerequisites { get; set; } = new();
    public List<ModuleViewModel> Curriculum { get; set; } = new();
    public List<string> Features { get; set; } = new();
    public List<ReviewViewModel> Reviews { get; set; } = new();
}

// Module View Model
public class ModuleViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; }
    public List<LessonViewModel> Lessons { get; set; } = new();
}

// Lesson View Model
public class LessonViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public bool IsFree { get; set; }
    public string Type { get; set; } = "video"; // video, article, quiz
    public bool IsCompleted { get; set; }
}

// Review View Model
public class ReviewViewModel
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserAvatar { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsVerifiedPurchase { get; set; }
}

// Account View Models
public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "First name is required")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public bool AgreeToTerms { get; set; }
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordViewModel
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

// Dashboard View Models
public class DashboardViewModel
{
    public UserProfileViewModel Profile { get; set; } = new();
    public List<EnrolledCourseViewModel> EnrolledCourses { get; set; } = new();
    public List<CertificateViewModel> Certificates { get; set; } = new();
    public LearningStatsViewModel Stats { get; set; } = new();
    public List<ActivityViewModel> RecentActivity { get; set; } = new();
}

public class UserProfileViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime MemberSince { get; set; }
}

public class EnrolledCourseViewModel
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public decimal ProgressPercentage { get; set; }
    public int CompletedLessons { get; set; }
    public int TotalLessons { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime? LastAccessedAt { get; set; }
}

public class CertificateViewModel
{
    public Guid Id { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }
    public string CertificateUrl { get; set; } = string.Empty;
    public string CertificateNumber { get; set; } = string.Empty;
}

public class LearningStatsViewModel
{
    public int TotalCoursesEnrolled { get; set; }
    public int TotalCoursesCompleted { get; set; }
    public int TotalLearningHours { get; set; }
    public int TotalCertificates { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
}

public class ActivityViewModel
{
    public string Type { get; set; } = string.Empty; // course_completed, lesson_finished, certificate_earned
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? RelatedCourseId { get; set; }
}

// Error View Model
public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    public string Message { get; set; } = "An error occurred processing your request.";
    public int StatusCode { get; set; } = 500;
}
