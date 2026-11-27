using RRHH.API.Dtos.Employees;
using RRHH.API.Entities;

namespace RRHH.API.Mappers
{
    public static class EmployeeMapper
    {
        public static EmployeeOneDto EntityToOneDto(EmployeeEntity entity)
        {
            return new EmployeeOneDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Dni = entity.Dni,
                Gender = entity.Gender
            };
        }
        public static EmployeeEntity CreateDtoToEntity(EmployeeCreateDto dto)
        {
            return new EmployeeEntity
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Dni = dto.DNI,
                Gender = dto.Gender
            };
        }

        public static EmployeeActionResponseDto EntityToActionResponseDto(EmployeeEntity entity)
        {
            return new EmployeeActionResponseDto { Id = entity.Id};
        }
        public static EmployeeEntity EditDtoToEntity(EmployeeEditDto dto, EmployeeEntity entity)
        {
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.Dni = dto.DNI;
            entity.Gender = dto.Gender;
            return entity;
        }

        public static List<EmployeeDto> ListEntityToListDto(List<EmployeeEntity> entities)
        {
            return entities.Select(entity => new EmployeeDto
            {
                Id = entity.Id,
                FullName = $"{entity.FirstName} {entity.LastName}",
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Dni = entity.Dni,
                Gender = entity.Gender
            }).ToList();
        }
    }
}