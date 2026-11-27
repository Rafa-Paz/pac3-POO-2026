using RRHH.API.Dtos.Employees;
using RRHH.API.Dtos.common;

namespace RRHH.API.Services.Employees
{
    public interface IEmployeeService
    {
        Task<ResponseDto<PageDto<EmployeeDto>>> GetPageAsync(
            string searchTerm = "",
            int page = 1,
            int pageSize = 10);

        Task<ResponseDto<EmployeeOneDto>> GetOneByIdAsync(Guid id);

        Task<ResponseDto<EmployeeActionResponseDto>> CreateAsync(EmployeeCreateDto dto);

        Task<ResponseDto<EmployeeActionResponseDto>> EditAsync( Guid id,EmployeeEditDto dto);

        Task<ResponseDto<EmployeeActionResponseDto>> DeleteAsync(Guid id);
    }
}