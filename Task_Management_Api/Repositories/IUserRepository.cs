using Task_Management_Api.DTOs;
using Task_Management_Api.Models;

namespace Task_Management_Api.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetUserById(int Userid);
        int AddUser(string UserName, string Email);
        bool EmailExists(string Email);
        bool UserExists(int userId);
        UserWithTasksDto GetUserWithTasks(int userId);
    }
}
