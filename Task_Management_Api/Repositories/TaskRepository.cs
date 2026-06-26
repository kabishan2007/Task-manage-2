using Microsoft.Data.SqlClient;
using Task_Management_Api.DTOs;

namespace Task_Management_Api.Repositories
{
    public class TaskRepository : ITaskRepository
    {

        private readonly string _ConnectionString;

        private const string selectTaskWithUserSql = @"
               SELECT t.TaskId,t.Title,t,Description,t.status,t.CreateDate,t.UserId,U.UserName
               FROM  Tasks t
               INNER JOIN User u ON t.UserId=u.UserId";


        public TaskRepository(IConfiguration configuration)
        {
            _ConnectionString = configuration.GetConnectionString("DefaultConnection")
               ?? throw new InvalidOperationException("Connection String 'DefaultConnection'not found");

        }
        public List<TaskItemResponseDto> GetAllTasks()
        {
            var sql = selectTaskWithUserSql + " ORDER BY t.CreatedDate DESC";
            using var connection = new SqlConnection(_ConnectionString);
            return ExecuteTaskListQuery(sql);
        }

        public TaskItemResponseDto? GetTaskById(int taskId)
        {
            var sql = selectTaskWithUserSql + " WHERE t.TaskId = @TaskId";
            SqlConnection connection = new SqlConnection(_ConnectionString);
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return MapTask(reader);
            }
            return null;
        }

        public List<TaskItemResponseDto> SearchTasks(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return GetAllTasks();
            }

            var sql = selectTaskWithUserSql + " WHERE t.Title LIKE @Name ORDER BY t.CreatedDate DESC";
            SqlConnection connection = new SqlConnection(_ConnectionString);
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Name", "%" + name + "%");
            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            var tasks = new List<TaskItemResponseDto>();
            while (reader.Read())
            {
                tasks.Add(MapTask(reader));
            }

            return tasks;
        }

        public int AddTasak(string title, string description, string status, int userId)
        {
            const string sql = @"
                INSERT INTO TaskItem (Title, Description, Status, UserId)
                OUTPUT INSERTED.TaskId
                VALUES (@Title, @Description, @Status, @UserId)";

            using var connection = new SqlConnection(_ConnectionString);
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", status);

            connection.Open();

            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool UpdateTask(int taskId, string title, string? description, string status, int userId)
        {
            const string sql = @"
            UPDATE TaskItem
            SET Title = @Title, Description = @Description, Status = @Status, UserId = @UserId
            WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_ConnectionString);
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@UserId", userId);
            connection.Open();

            var rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }

        public bool ChangeStatus(int taskId, string status)
        {
            const string sql = "UPDATE TaskItem SET Status = @Status WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_ConnectionString);
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Status", status);
            connection.Open();

            var rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }

        public bool DeleteTask(int taskId)
        {
            const string sql = "DELETE FROM TaskItem WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_ConnectionString);
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            connection.Open();

            var rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }

        public bool TaskExists(int taskId)
        {
            const string sql = "SELECT COUNT(1) FROM TaskItem WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_ConnectionString);
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            connection.Open();

            var count = (int)(cmd.ExecuteScalar() ?? 0);
            return count > 0;
        }

        public List<TaskItemResponseDto> ExecuteTaskListQuery(string sql)
        {

            List<TaskItemResponseDto> tasks = new List<TaskItemResponseDto>();
            SqlConnection connection = new SqlConnection(_ConnectionString);
            SqlCommand cmd = new SqlCommand(sql, connection);
            connection.Open();
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(MapTask(reader));
            }

            return tasks;
        }

        private static TaskItemResponseDto MapTask(SqlDataReader reader)
        {
            return new TaskItemResponseDto
            {
                TaskId = reader.GetInt32(reader.GetOrdinal("TaskId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                UserName = reader.GetString(reader.GetOrdinal("UserName"))
            };
        }

        public int AddTask(string v1, string v2, string v3, object taskId)
        {
            throw new NotImplementedException();
        }
    }
}
