using Microsoft.EntityFrameworkCore;
using StepApp.Api.Configuration;
using StepApp.Api.Core.Interfaces;
using StepApp.Api.Entities;
using StepApp.Api.Helpers.Dtos.TasksDtos;
using StepApp.Api.Helpers.Enums;

namespace StepApp.Api.Core.Repositories
{
    public class TasksRepository : ITasksRepository
    {
        private readonly AppDbContext _context;
        public TasksRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(int pageNumber, int pageSize) 
        {
            try
            {
                return await _context.TaskItems
                    .AsNoTracking()
                    .Where(t => t.IsActive)
                    .OrderByDescending(t => t.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving tasks.", ex);
            }
        }

        public async Task<int> GetTotalTasksCountAsync() 
        {
            try
            {
                return await _context.TaskItems.CountAsync();

            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while counting tasks.", ex);
            }
        }

        public async Task<TaskItem> GetTaskByIdAsync(Guid id) 
        {
            try
            {
                var task = await _context.TaskItems.FindAsync(id);
                if (task == null)
                    throw new KeyNotFoundException($"Task with ID {id} not found.");
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the task with ID {id}.", ex);
            }
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem newTask) 
        {
            try
            {
                await _context.TaskItems.AddAsync(newTask);
                await _context.SaveChangesAsync();
                return newTask;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the task.", ex);
            }
        }
        public async Task<int> CleanTasksAsync() 
        {
            try
            {
                var tasksToDeactivate = await _context.TaskItems
                    .Where(t => t.IsActive)
                    .ToListAsync();

                if (!tasksToDeactivate.Any()) return 0;

                foreach (var task in tasksToDeactivate)
                    task.IsActive = false;

                return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while cleaning tasks.", ex);
            }
        }

        public async Task<TaskItem?> UpdateTaskAsync(Guid id, TaskItem updatedTask)
        {
            try
            {
                var existingTask = await _context.TaskItems.FindAsync(id);
                if (existingTask == null) return null;

                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.Type = updatedTask.Type;
                existingTask.Status = updatedTask.Status;
                existingTask.Severity = updatedTask.Severity;

                await _context.SaveChangesAsync();

                return existingTask;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating task {id} in the repository.", ex);
            }
        }

        public async Task<TaskItem?> MoveTaskAsync(MoveTaskDto request)
        {
            try
            {
                var task = await _context.TaskItems.FindAsync(request.Id);
                if (task == null) return null;

                task.Status = request.Status;

                await _context.SaveChangesAsync();
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while reactivating task {request.Id} in the repository.", ex);
            }
        }

        public async Task<TaskItem?> ReactivateTaskAsync(Guid id)
        {
            try
            {
                var task = await _context.TaskItems.FindAsync(id);
                if (task == null) return null;

                task.IsActive = true;

                await _context.SaveChangesAsync();
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while reactivating task {id} in the repository.", ex);
            }
        }

        public async Task<TaskItem?> LogicalDeleteTaskAsync(Guid id)
        {
            try
            {
                var task = await _context.TaskItems.FindAsync(id);
                if (task == null) return null;

                task.IsActive = false;

                await _context.SaveChangesAsync();
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while soft deleting task {id} in the repository.", ex);
            }
        }

        public async Task<TaskItem?> DeleteTaskAsync(Guid id)
        {
            try
            {
                var task = await _context.TaskItems.FindAsync(id);
                if (task == null) return null;

                _context.TaskItems.Remove(task);

                await _context.SaveChangesAsync();
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while permanently deleting task {id} in the repository.", ex);
            }
        }
    }
}
