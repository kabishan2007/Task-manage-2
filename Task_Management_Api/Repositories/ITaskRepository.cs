using Task_Management_Api.DTOs;

namespace Task_Management_Api.Repositories
{
    public interface ITaskRepository
    {
        List<TaskItemResponseDto> GetAllTasks();
        TaskItemResponseDto GetTaskById(int taskId);
        List<TaskItemResponseDto> SearchTasks(string name);
        int AddTasak(string title, string Description, string Status, int UserId);
        bool UpdateTask(int TaskId, string title, string Description, string status, int UserId);
        bool ChangeStatus(int TaskId, string Status);
        bool DeleteTask(int taskId);
        bool TaskExists(int TaskId);
        int AddTask(string v1, string v2, string v3, object taskId);
    }
}
