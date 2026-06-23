using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeMVC.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the employee name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the email address")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the phone number")]
    [StringLength(20)]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the address")]
    [StringLength(200)]
    public string Address { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the role")]
    [StringLength(50)]
    public string Role { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the department")]
    [StringLength(50)]
    public string Department { get; set; } = null!;

    [Required]
    [Range(1, 1000000, ErrorMessage = "Salary must be between 1 and 1,000,000")]
    public int Salary { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Joining Date")]
    public DateTime JoiningDate { get; set; }
}
