using Microsoft.AspNetCore.Mvc;
using StepApp.Api.Core.Interfaces;
using StepApp.Api.Helpers;
using StepApp.Api.Helpers.Dtos;
using StepApp.Api.Helpers.Dtos.TasksDtos;

namespace StepApp.Api.Controllers
{
    [ApiController, Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITasksService _tasksService;

        public TasksController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }

        [HttpGet("all")]
        public async Task<ActionResult<ServiceResponse<PagedResponseDto<GetListTaskDto>>>> GetAllTasks(int pageNumber, int pageSize)
        {
            var response = await _tasksService.GetAllTasksAsync(pageNumber, pageSize);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> GetTaskById(Guid id)
        {
            var response = await _tasksService.GetTaskByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> CreateTask(CreateTaskDto newTask)
        {
            var response = await _tasksService.CreateTaskAsync(newTask);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("clean")]
        public async Task<ActionResult<ServiceResponse<int>>> CleanTasks()
        {
            var response = await _tasksService.CleanTasksAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> UpdateTask(Guid id, UpdateTaskDto updatedTask)
        {
            var response = await _tasksService.UpdateTaskAsync(id, updatedTask);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPatch("move")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> MoveTask([FromBody] MoveTaskDto request)
        {
            var response = await _tasksService.MoveTaskAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPatch("reactivate/{id}")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> Reactivate(Guid id)
        {
            var response = await _tasksService.ReactivateTaskAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPatch("logical-delete/{id}")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> LogicalDeleteTask(Guid id)
        {
            var response = await _tasksService.LogicalDeleteTaskAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ServiceResponse<GetTaskDto>>> DeleteTask(Guid id)
        {
            var response = await _tasksService.DeleteTaskAsync(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}
