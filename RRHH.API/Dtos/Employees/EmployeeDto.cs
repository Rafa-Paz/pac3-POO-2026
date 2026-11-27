namespace RRHH.API.Dtos.Employees
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? Dni { get; set; }
        public string? Gender { get; set; }
        
    }
}