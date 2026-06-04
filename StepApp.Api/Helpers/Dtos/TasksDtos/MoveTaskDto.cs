using StepApp.Api.Helpers.Enums;

namespace StepApp.Api.Helpers.Dtos.TasksDtos
{
    public class MoveTaskDto
    {
        public Guid Id { get; set; }
        public Status Status { get; set; }
    }
}
