using Task_Management_Api.DTOs;
using Task_Management_Api.Models;

namespace Task_Management_Api.Service
{
    public interface IUserService
    {
        ApiResponse<List<User>> GetAllUsers();
        ApiResponse<User> GetUserById(int id);
        ApiResponse<User> AddUser(CreateUserDto dto);
        ApiResponse<UserWithTasksDto> GetUserWithTasks(int Id);
    }
}
