namespace Task_Management_Api.DTOs
{
    public class UserWithTasksDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<TaskItemResponseDto> Tasks { get; set; }
    }
}
