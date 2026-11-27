using System.Net;
using Microsoft.EntityFrameworkCore;
using RRHH.API.Constants;
using RRHH.API.Database;
using RRHH.API.Dtos.common;
using RRHH.API.Dtos.Feedbacks;
using RRHH.API.Mappers;
using RRHH.API.Services.Employees;

namespace RRHH.API.Services.Feedbacks
{
    public class FeedbackService : IFeedbackService
    {
        private readonly RRHHDbContext _context;
        public FeedbackService(RRHHDbContext context)
        {
            _context = context;
            
        }
        public async Task<ResponseDto<FeedbackActionResponseDto>> CreateAsync(FeedbackCreateDto dto)
        {
            var entity = FeedbackMapper.CreateDtoToEntity(dto);

            _context.Feedbacks.Add(entity);

            await _context.SaveChangesAsync();
            return new ResponseDto<FeedbackActionResponseDto>
            {
              StatusCode = HttpStatusCodeConstants.CREATED,
              Status = true,
              Message = ResponseMessageConstant.CREATED,
              Data = FeedbackMapper.EntityToActionResponseDto(entity)

            };
        }

        public Task<ResponseDto<FeedbackActionResponseDto>> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto<FeedbackActionResponseDto>> EditAsync(Guid id, FeedbackEditDto dto)
        {
            throw new NotImplementedException();
        }

public async Task<ResponseDto<FeedbackOneDto>> GetOneByIdAsync(Guid id)
{
    var entity = await _context.Feedbacks
        .FirstOrDefaultAsync(f => f.Id == id);

    if (entity == null)
    {
        return new ResponseDto<FeedbackOneDto>
        {
            StatusCode = HttpStatusCodeConstants.NOT_FOUND,
            Status = false,
            Message = ResponseMessageConstant.NOT_FOUND
        };
    }

    return new ResponseDto<FeedbackOneDto>
    {
        StatusCode = HttpStatusCodeConstants.OK,
        Status = true,
        Message = ResponseMessageConstant.REGISTERS_FOUND,
        Data = FeedbackMapper.EntityToOneDto(entity)
    };
}

        public Task<ResponseDto<PageDto<FeedbackDto>>> GetPageAsync(string searchTerm = "", int page = 1, int pageSize = 10)
        {
            throw new NotImplementedException();
        }
    }
}