using System.ComponentModel.DataAnnotations;

namespace MVCModelbinding.Models;

/// <summary>
/// Represents a student entity.
/// </summary>
public class Student
{
    /// <summary>
    /// The unique identifier for the student.
    /// </summary>
    public int StudentId { get; set; }

    
    /// <summary>
    /// The first name of the student.
    /// </summary>
    [StringLength(30)]
    [Required(ErrorMessage = "First name is required.")]
    public required string FirstName { get; set; }

    /// <summary>
    /// The last name of the student.
    /// </summary>
    [StringLength(30)]
    [Required(ErrorMessage = "Last name is required.")]
    public required string LastName { get; set; }

    /// <summary>
    /// The day, month, and year of the student's birth.
    /// </summary>
    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }
}
