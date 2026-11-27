using RRHH.API.Dtos.Employees;
using RRHH.API.Dtos.Feedbacks;
using RRHH.API.Entities;

namespace RRHH.API.Mappers
{
    public static class FeedbackMapper
    {
        public static FeedbackOneDto EntityToOneDto(FeedbackEntity entity)

        {
            return new FeedbackOneDto
            {
                Id = entity.Id,
                Comment = entity.Comment,
                Title = entity.Title,
                GivenById = entity.GivenById,
                Employee = new EmployeeSelectDto
                {
                    Id = entity.Employee!.Id,
                    FullName = entity.Employee.FirstName + " " + entity.Employee.LastName
                },
                FeedbackType = new FeedbackTypeSelectDto
                {
                    Id = entity.FeedbackType!.Id,
                    Description = entity.FeedbackType.Description,
                }
            };
        }

        public static FeedbackEntity CreateDtoToEntity (FeedbackCreateDto dto)
        {
            return new FeedbackEntity
            {
              Id = Guid.NewGuid(),
              Title = dto.Title,
              Comment = dto.Comment,
              GivenById = dto.GivenById,
              EmployeeId = dto.EmployeeId,
              FeedbackTypeId = dto.FeedbackTypeId,
            };
        }

        public static FeedbackActionResponseDto EntityToActionResponseDto (FeedbackEntity entity)
        {
            return new FeedbackActionResponseDto
            {
              Id = entity.Id  
            };
        }

        public static FeedbackEntity EditDtoToEntity (FeedbackEditDto editDto, FeedbackEntity entity, FeedbackEntity dto )
        {
            entity.Title = dto.Title;
            entity.Comment = dto.Comment;
            entity.GivenById = dto.GivenById;
            entity.Employee = dto.Employee;
            entity.FeedbackTypeId = dto.FeedbackTypeId;


            return entity;
        }

        public static List<FeedbackDto> ListEntityToListDto(List<FeedbackEntity> entities)
        {
            return entities.Select(entity => new FeedbackDto
            {
               Id = entity.Id,
               Title = entity.Title,
               EmployeeName = entity.Employee!.FirstName + " " + entity.Employee.LastName,
               FeedbackTypeDescription = entity.FeedbackType!.Description,
               
            }).ToList();
                
        }

    }

}