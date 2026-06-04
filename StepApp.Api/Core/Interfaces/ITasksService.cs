using StepApp.Api.Helpers;
using StepApp.Api.Helpers.Dtos;
using StepApp.Api.Helpers.Dtos.TasksDtos;

namespace StepApp.Api.Core.Interfaces
{
    public interface ITasksService
    {
        Task<ServiceResponse<PagedResponseDto<GetListTaskDto>>> GetAllTasksAsync(int pageNumber, int pageSize);
        Task<ServiceResponse<GetTaskDto>> GetTaskByIdAsync(Guid id);
        Task<ServiceResponse<GetTaskDto>> CreateTaskAsync(CreateTaskDto newTask);
        Task<ServiceResponse<int>> CleanTasksAsync();
        Task<ServiceResponse<GetTaskDto>> UpdateTaskAsync(Guid id, UpdateTaskDto updatedTask);
        Task<ServiceResponse<GetTaskDto>> MoveTaskAsync(MoveTaskDto request);
        Task<ServiceResponse<GetTaskDto>> ReactivateTaskAsync(Guid id);
        Task<ServiceResponse<GetTaskDto>> LogicalDeleteTaskAsync(Guid id);
        Task<ServiceResponse<GetTaskDto>> DeleteTaskAsync(Guid id);
    }
}
