using System.Net;
using RRHH.API.Database;
using RRHH.API.Dtos.common;
using RRHH.API.Dtos.Employees;
using RRHH.API.Entities;
using RRHH.API.Constants;
using Microsoft.EntityFrameworkCore;
using RRHH.API.Mappers;
using Microsoft.AspNetCore.Http.Features;

namespace RRHH.API.Services.Employees

{
    


    public class EmployeeService : IEmployeeService

    {
        private readonly RRHHDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public EmployeeService(RRHHDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }

       public async Task<ResponseDto<PageDto<EmployeeDto>>> GetPageAsync(
         string searchTerm = "", int page = 1, int pageSize = 10)
       {
        page = Math.Abs(page);
        pageSize = Math.Abs(pageSize);

        pageSize = pageSize <=0 ? PAGE_SIZE : pageSize;
        pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

        int starIndex = (page - 1) * pageSize;

        IQueryable<EmployeeEntity> employeeQuery = _context.Employees;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                employeeQuery = employeeQuery
                    .Where(e => ($"{e.FirstName} {e.LastName} {e.Dni} {e.Gender}")
                    .Contains(searchTerm));
            }

            int totalItems = await employeeQuery.CountAsync(); //Select count (*) total from employees

            var employeesEntity = await employeeQuery
            .OrderBy(e => e.FirstName)
            .Skip(starIndex)
            .Take(pageSize)
            .ToListAsync();

return new ResponseDto<PageDto<EmployeeDto>>
{
    StatusCode = (int)HttpStatusCode.OK,
    Status = true,
    Message = ResponseMessageConstant.REGISTERS_FOUND,
    Data = new PageDto<EmployeeDto>
    {
        CurrentPage = page,
        PageSize = pageSize,
        TotalItems = totalItems,
        TotalPages = (int)Math.Ceiling((double)totalItems / pageSize),
        HasNextPage = page < (int)Math.Ceiling((double)totalItems / pageSize),
        HasPreviousPage = page > 1,
        Items = EmployeeMapper.ListEntityToListDto(employeesEntity)
    }
};

        throw new NotImplementedException();
       }

      public async Task<ResponseDto<EmployeeOneDto>> GetOneByIdAsync(Guid id)
       {
            var entity = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

          if (entity == null)
           {
               return new ResponseDto<EmployeeOneDto>
               {
                 StatusCode = (int)HttpStatusCode.NotFound,
                 Status = false,
                 Message = ResponseMessageConstant.NOT_FOUND,
                 };
            }

    return new ResponseDto<EmployeeOneDto>
    {
        StatusCode = (int)HttpStatusCode.OK,
        Status = true,
        Message = ResponseMessageConstant.FOUND,
        Data = EmployeeMapper.EntityToOneDto(entity)
        
    };
       }
    


        public  async Task<ResponseDto<EmployeeActionResponseDto>> DeleteAsync(Guid Id)
        {
             var Entity = await _context.Employees.FirstOrDefaultAsync(e => e.Id == Id);

            if (Entity == null)
            {
                return new ResponseDto<EmployeeActionResponseDto>
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }
            _context.Employees.Remove(Entity);
            await _context.SaveChangesAsync();
            throw new NotImplementedException();
        }

        public async Task<ResponseDto<EmployeeActionResponseDto>> EditAsync( Guid Id, EmployeeEditDto Dto)
        {
            var Entity = await _context.Employees.FirstOrDefaultAsync(e => e.Id == Id);

            if (Entity == null)
            {
                return new ResponseDto<EmployeeActionResponseDto>
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            var entityToUpdate = EmployeeMapper.EditDtoToEntity(Dto, Entity);

            _context.Employees.Update(entityToUpdate);

            await _context.SaveChangesAsync();

            return new ResponseDto<EmployeeActionResponseDto>
            {
                StatusCode = (int)HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,
                Data = EmployeeMapper.EntityToActionResponseDto(entityToUpdate)
            };

        }

        public async Task<ResponseDto<EmployeeActionResponseDto>> CreateAsync(EmployeeCreateDto dto)
{
    var employee = EmployeeMapper.CreateDtoToEntity(dto);

    _context.Employees.Add(employee);

    await _context.SaveChangesAsync();

    return new ResponseDto<EmployeeActionResponseDto>
    {
        StatusCode = HttpStatusCodeConstants.CREATED,
        Status = true,
        Message = ResponseMessageConstant.CREATED,
        Data = EmployeeMapper.EntityToActionResponseDto(employee)
    };
}


    }
}