namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime JoiningDate { get; set; }

        // 🔥 STEP 1 INITIALIZATION: Normal Employee login data access ke liye do naye variables
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
