using Dapper;
using Microsoft.AspNetCore.Mvc;
using TaskService.Data;
using TaskService.Models;

namespace TaskService.Controllers;

[ApiController]
[Route("v1/tasks")]
public class TasksController : ControllerBase
{
    private readonly DapperContext _Context;

    public TasksController(DapperContext Context)
    {
        _Context = Context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        using var Connection = _Context.CreateConnection();
        var Query = "SELECT * FROM Tasks WHERE (@Search IS NULL OR Title LIKE '%' + @Search + '%' OR Description LIKE '%' + @Search + '%') ORDER BY TaskId OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
        var Tasks = await Connection.QueryAsync<TaskItem>(Query, new { Offset = (page - 1) * pageSize, PageSize = pageSize, Search = search });
        return Ok(new { Data = Tasks, page, pageSize });
    }

    [HttpGet("{taskId}")]
    public async Task<ActionResult<TaskItem>> GetById(int taskId)
    {
        var Query = "SELECT * FROM Tasks WHERE TaskId = @TaskId";
        using var Connection = _Context.CreateConnection();
        var TaskItem = await Connection.QueryFirstOrDefaultAsync<TaskItem>(Query, new { taskId });
        if (TaskItem == null) return NotFound();
        return Ok(TaskItem);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskItem TaskModel)
    {
        var Query = @"INSERT INTO Tasks (Title, Description, Status, Priority, DueDate, UserId, CategoryId, CreatedAt)
                      VALUES (@Title, @Description, @Status, @Priority, @DueDate, @UserId, @CategoryId, GETDATE());
                      SELECT CAST(SCOPE_IDENTITY() AS INT)";
        using var Connection = _Context.CreateConnection();
        var TaskId = await Connection.QuerySingleAsync<int>(Query, TaskModel);
        TaskModel.TaskId = TaskId;
        return CreatedAtAction(nameof(GetById), new { TaskId }, TaskModel);
    }

    [HttpPut("{taskId}")]
    public async Task<IActionResult> Update(int askId, TaskItem TaskModel)
    {
        var Query = @"UPDATE Tasks SET Title = @Title, Description = @Description, Status = @Status,
                      Priority = @Priority, DueDate = @DueDate, UserId = @UserId, CategoryId = @CategoryId
                      WHERE TaskId = @taskId";
        using var Connection = _Context.CreateConnection();
        var Affected = await Connection.ExecuteAsync(Query, new
        {
            TaskModel.Title, TaskModel.Description, TaskModel.Status,
            TaskModel.Priority, TaskModel.DueDate, TaskModel.UserId, TaskModel.CategoryId, taskId = askId
            });
        if (Affected == 0) return NotFound();
        return NoContent();
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> Delete(int taskId)
    {
        var Query = "DELETE FROM Tasks WHERE TaskId = @taskId";
        using var Connection = _Context.CreateConnection();
        var Affected = await Connection.ExecuteAsync(Query, new { taskId });
        if (Affected == 0) return NotFound();
        return NoContent();
    }
}
