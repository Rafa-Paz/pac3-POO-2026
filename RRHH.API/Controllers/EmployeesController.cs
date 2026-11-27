using Microsoft.AspNetCore.Mvc;
using RRHH.API.Entities;
using RRHH.API.Services.Employees;
using RRHH.API.Dtos.common;
using RRHH.API.Dtos.Employees;
using System.Threading.Tasks;

namespace RRHH.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;


        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;

        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<EmployeeDto>>>> GetAll()
        {
            var response = await _employeeService.GetPageAsync();

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<EmployeeOneDto>>> GetOne(Guid id)
       {
            var response = await _employeeService.GetOneByIdAsync(id);

            return StatusCode(response.StatusCode, response);
    }

        [HttpPost]
        public async Task<ActionResult<ResponseDto<EmployeeActionResponseDto>>> Post([FromBody] EmployeeCreateDto employee)
        {
            var response = await _employeeService.CreateAsync(employee);

            return StatusCode(response.StatusCode, new ResponseDto<EmployeeActionResponseDto>
            {
                StatusCode = response.StatusCode,
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<EmployeeActionResponseDto>>> Put( Guid id, [FromBody] EmployeeEditDto employee)
        {
            var response = await _employeeService.EditAsync(id, employee);

            return StatusCode(response.StatusCode, new ResponseDto<EmployeeActionResponseDto>
            {
                StatusCode = response.StatusCode,
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _employeeService.DeleteAsync(id);

            return StatusCode(response.StatusCode, new ResponseDto<EmployeeActionResponseDto>
            {
                StatusCode = response.StatusCode,
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }
    }
}