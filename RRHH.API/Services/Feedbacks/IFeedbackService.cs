

using RRHH.API.Dtos.common;
using RRHH.API.Dtos.Feedbacks;

namespace RRHH.API.Services.Employees
{
    public interface IFeedbackService
    {
        Task<ResponseDto<PageDto<FeedbackDto>>> GetPageAsync(
            string searchTerm = "",
            int page = 1,
            int pageSize = 10);

        Task<ResponseDto<FeedbackOneDto>> GetOneByIdAsync(Guid id);

        Task<ResponseDto<FeedbackActionResponseDto>> CreateAsync(FeedbackCreateDto dto);

        Task<ResponseDto<FeedbackActionResponseDto>> EditAsync( Guid id,FeedbackEditDto dto);

        Task<ResponseDto<FeedbackActionResponseDto>> DeleteAsync(Guid id);
    }
}