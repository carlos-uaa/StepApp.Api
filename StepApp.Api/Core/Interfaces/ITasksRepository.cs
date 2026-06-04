using StepApp.Api.Entities;
using StepApp.Api.Helpers;
using StepApp.Api.Helpers.Dtos;
using StepApp.Api.Helpers.Dtos.TasksDtos;

namespace StepApp.Api.Core.Interfaces
{
    public interface ITasksRepository
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync(int pageNumber, int pageSize);
        Task<int> GetTotalTasksCountAsync();
        Task<TaskItem> GetTaskByIdAsync(Guid id);
        Task<TaskItem> CreateTaskAsync(TaskItem newTask);
        Task<int> CleanTasksAsync();
        Task<TaskItem?> UpdateTaskAsync(Guid id, TaskItem updatedTask);
        Task<TaskItem?> MoveTaskAsync(MoveTaskDto request);
        Task<TaskItem?> ReactivateTaskAsync(Guid id);
        Task<TaskItem?> LogicalDeleteTaskAsync(Guid id);
        Task<TaskItem?> DeleteTaskAsync(Guid id);
    }
}
