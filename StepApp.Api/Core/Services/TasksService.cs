using StepApp.Api.Core.Interfaces;
using StepApp.Api.Core.Repositories;
using StepApp.Api.Entities;
using StepApp.Api.Helpers;
using StepApp.Api.Helpers.Dtos;
using StepApp.Api.Helpers.Dtos.TasksDtos;
using StepApp.Api.Helpers.Enums;

namespace StepApp.Api.Core.Services
{
    public class TasksService : ITasksService
    {
        private readonly ITasksRepository _tasksRepository;

        public TasksService(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }

        public async Task<ServiceResponse<PagedResponseDto<GetListTaskDto>>> GetAllTasksAsync(int pageNumber, int pageSize)
        {
            var response = new ServiceResponse<PagedResponseDto<GetListTaskDto>>();
            try
            {
                if(pageNumber < 1)
                {
                    response.Success = false;
                    response.StatusCode = 400;
                    response.Message = "Page number must be greater than 0.";
                    return response;
                }

                if(pageSize < 1)
                {
                    response.Success = false;
                    response.StatusCode = 400;
                    response.Message = "Page size must be greater than 0.";
                    return response;
                }

                var tasks = await _tasksRepository.GetAllTasksAsync(pageNumber, pageSize);
                if(tasks == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "No tasks were found.";
                    return response;
                }

                if(!tasks.Any())
                {
                    response.Success = true;
                    response.StatusCode = 200;
                    response.Message = "No tasks found for the specified page.";
                    return response;
                }

                var totalRecords = await _tasksRepository.GetTotalTasksCountAsync();
                if(totalRecords == 0 )
                {
                    response.Success = true;
                    response.StatusCode = 200;
                    response.Message = "No tasks found.";
                    return response;
                }

                var taskDtos = tasks.Select(t => new GetListTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status.ToString(),
                    Severity = t.Severity.ToString(),
                    Type = t.Type.ToString(),
                    CreatedAt = t.CreatedAt
                });

                response.Data = new PagedResponseDto<GetListTaskDto>( taskDtos, pageNumber, pageSize, totalRecords );
                response.StatusCode = 200;
                response.Message = "Tasks retrieved successfully.";
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while retrieving tasks: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> GetTaskByIdAsync(Guid id)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                if( id == Guid.Empty )
                {
                    response.Success = false;
                    response.StatusCode = 400;
                    response.Message = "Invalid task ID.";
                    return response;
                }

                var task = await _tasksRepository.GetTaskByIdAsync(id);
                if (task == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "Task not found.";
                    return response;
                }

                response.Data = new GetTaskDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Status = task.Status.ToString(),
                    Severity = task.Severity.ToString(),
                    Type = task.Type.ToString(),
                    CreatedAt = task.CreatedAt
                };

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Task retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while retrieving the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> CreateTaskAsync(CreateTaskDto newTask)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                var taskToCreate = new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = newTask.Title,
                    Description = newTask.Description,
                    Type = newTask.Type,
                    Severity = newTask.Severity,
                    Status = Status.Todo,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var responseCreated = await _tasksRepository.CreateTaskAsync(taskToCreate);

                response.Data = new GetTaskDto
                {
                    Id = responseCreated.Id,
                    Title = responseCreated.Title,
                    Description = responseCreated.Description,
                    Status = responseCreated.Status.ToString(),
                    Severity = responseCreated.Severity.ToString(),
                    Type = responseCreated.Type.ToString(),
                    CreatedAt = responseCreated.CreatedAt,
                    IsActive = responseCreated.IsActive
                };

                response.Success = true;
                response.StatusCode = 201;
                response.Message = "Task created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while creating the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<int>> CleanTasksAsync()
        {
            var response = new ServiceResponse<int>();
            try
            {
                var responseClean = await _tasksRepository.CleanTasksAsync();
                response.Success = responseClean > 0;
                response.StatusCode = response.Success ? 200 : 500;
                response.Data = responseClean;
                response.Message = response.Success ? $"{responseClean} tasks cleaned successfully." : "No tasks were cleaned.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while cleaning the tasks: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> UpdateTaskAsync(Guid id, UpdateTaskDto updatedTask)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                var existingTask = await _tasksRepository.GetTaskByIdAsync(id);
                if (existingTask == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "Task not found.";
                    return response;
                }

                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.Type = updatedTask.Type;
                existingTask.Status = updatedTask.Status;
                existingTask.Severity = updatedTask.Severity;

                var updatedEntity = await _tasksRepository.UpdateTaskAsync(id, existingTask);

                response.Data = new GetTaskDto
                {
                    Id = updatedEntity.Id,
                    Title = updatedEntity.Title,
                    Description = updatedEntity.Description,
                    Type = updatedEntity.Type.ToString(),
                    Status = updatedEntity.Status.ToString(),
                    Severity = updatedEntity.Severity.ToString(),
                    CreatedAt = updatedEntity.CreatedAt
                };

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Task updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while updating the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> MoveTaskAsync(MoveTaskDto request)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                if(request == null)
                {
                    response.Success = false;
                    response.StatusCode = 400;
                    response.Message = "The request can't be null";
                    return response;
                }

                if (request.Id == Guid.Empty)
                {
                    response.Success = false;
                    response.StatusCode = 400;
                    response.Message = "You need to provide a valid ID";
                    return response;
                }

                var moveResponse = await _tasksRepository.MoveTaskAsync(request);
                if(moveResponse == null)
                {
                    response.Success = false;
                    response.StatusCode = 500;
                    response.Message = "The Task that you are trying to move doesn't exist";
                    return response;
                }

                response.Data = new GetTaskDto
                {
                    Id = moveResponse.Id,
                    Title = moveResponse.Title,
                    Description = moveResponse.Description,
                    Type = moveResponse.Type.ToString(),
                    Status = moveResponse.Status.ToString(),
                    Severity = moveResponse.Severity.ToString(),
                    CreatedAt = moveResponse.CreatedAt
                };
                response.Success = true;
                response.StatusCode=200;
                response.Message = "Task Moved correctly";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error ocurred trying to move the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> ReactivateTaskAsync(Guid id)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                var reactivatedTask = await _tasksRepository.ReactivateTaskAsync(id);
                if (reactivatedTask == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "Task not found.";
                    return response;
                }

                response.Data = new GetTaskDto
                {
                    Id = reactivatedTask.Id,
                    Title = reactivatedTask.Title,
                    Description = reactivatedTask.Description,
                    Type = reactivatedTask.Type.ToString(),
                    Status = reactivatedTask.Status.ToString(),
                    Severity = reactivatedTask.Severity.ToString(),
                    CreatedAt = reactivatedTask.CreatedAt
                };

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Task reactivated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while reactivating the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> LogicalDeleteTaskAsync(Guid id)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                var deletedTask = await _tasksRepository.LogicalDeleteTaskAsync(id);
                if (deletedTask == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "Task not found.";
                    return response;
                }

                response.Data = new GetTaskDto
                {
                    Id = deletedTask.Id,
                    Title = deletedTask.Title,
                    Description = deletedTask.Description,
                    Type = deletedTask.Type.ToString(),
                    Status = deletedTask.Status.ToString(),
                    Severity = deletedTask.Severity.ToString(),
                    CreatedAt = deletedTask.CreatedAt
                };

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Task softly deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while soft deleting the task: {ex.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<GetTaskDto>> DeleteTaskAsync(Guid id)
        {
            var response = new ServiceResponse<GetTaskDto>();
            try
            {
                var deletedTask = await _tasksRepository.DeleteTaskAsync(id);
                if (deletedTask == null)
                {
                    response.Success = false;
                    response.StatusCode = 404;
                    response.Message = "Task not found.";
                    return response;
                }

                response.Data = new GetTaskDto
                {
                    Id = deletedTask.Id,
                    Title = deletedTask.Title,
                    Description = deletedTask.Description,
                    Type = deletedTask.Type.ToString(),
                    Status = deletedTask.Status.ToString(),
                    Severity = deletedTask.Severity.ToString(),
                    CreatedAt = deletedTask.CreatedAt
                };

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Task permanently deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred while permanently deleting the task: {ex.Message}";
            }
            return response;
        }
    }
}
