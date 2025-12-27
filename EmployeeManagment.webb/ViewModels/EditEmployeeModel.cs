using EmployeeManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagment.Webb.ViewModels
{
    public class EditEmployeeModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [MinLength(2, ErrorMessage = "First Name must contain at least 2 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Confirm Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Confirm Email Address")]
        [Compare("Email", ErrorMessage = "Email and Confirm Email must match")]
        public string ConfirmEmail { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public string PhotoPath { get; set; }
    }
}