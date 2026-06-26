using Microsoft.AspNetCore.Mvc;
using Task_Management_Api.DTOs;
using Task_Management_Api.Service;

namespace Task_Management_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var result = _taskService.GetAllTasks() as dynamic; 
                return StatusCode(500, "Unexpected result type from service.");

            return result.Success ? Ok(result) : StatusCode(500, result);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetTaskById(int id)
        {
            var result = _taskService.GetTaskById(id);

            if (!result.Success)
            {
                return result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result);
        }


        [HttpGet("search")]
        public IActionResult SearchTasks([FromQuery] string? name)
        {
            var result = _taskService.SearchTasks(name ?? string.Empty) as dynamic;
            if (result == null)
                return StatusCode(500, "Unexpected result type from service.");

            return result.Success ? Ok(result) : StatusCode(500, result);
        }

        [HttpPost]
        public IActionResult AddTask([FromBody] CreateTaskItemDto dto)
        {
            var result = _taskService.AddTask(dto);
            if (result == null)
                return StatusCode(500, "Unexpected result type from service.");

            dynamic dynamicResult = result;
            if (dynamicResult.Success)
            {
                
                return CreatedAtAction(nameof(GetTaskById), new { id = dynamicResult.Data.Id }, dynamicResult);
            }
            else
            {
                return BadRequest(dynamicResult);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateTask(int id, [FromBody] UpdateTaskItemDto dto)
        {
            var result = _taskService.UpdateTask(id, dto) as dynamic; 
            if (result == null)
                return StatusCode(500, "Unexpected result type from service.");

            if (!result.Success)
            {
                return result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id:int}/status")]
        public IActionResult ChangeStatus(int id, [FromBody] ChangeStatusDto dto)
        {
            var result = _taskService.ChangeStatus(id, dto) as dynamic;
            if (result == null)
                return StatusCode(500, "Unexpected result type from service.");

            if (!result.Success)
            {
                return result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTask(int id)
        {
            var result = _taskService.DeleteTask(id) as dynamic; 
            if (result == null)
                return StatusCode(500, "Unexpected result type from service.");

            if (!result.Success)
            {
                return result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(result)
                    : BadRequest(result);
            }

            return Ok(result);
        }
    }
}
