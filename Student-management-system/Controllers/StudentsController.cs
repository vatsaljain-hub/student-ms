using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_management_system.DTOs;
using Student_management_system.Services;

namespace Student_management_system.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
    {
        _studentService = studentService;
        _logger = logger;
    }

    /// <summary>
    /// Get all students
    /// </summary>
    /// <returns>List of all students</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<StudentDto>>>> GetAllStudents()
    {
        _logger.LogInformation("GET: Retrieving all students");
        var students = await _studentService.GetAllStudentsAsync();
        return Ok(new ApiResponse<List<StudentDto>>
        {
            Success = true,
            Message = "Students retrieved successfully",
            Data = students.ToList()
        });
    }

    /// <summary>
    /// Get a student by id
    /// </summary>
    /// <param name="id">Student id</param>
    /// <returns>Student details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudentById(int id)
    {
        _logger.LogInformation("GET: Retrieving student with id: {StudentId}", id);
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student == null)
            return NotFound(new ApiResponse<StudentDto>
            {
                Success = false,
                Message = $"Student with id {id} not found"
            });

        return Ok(new ApiResponse<StudentDto>
        {
            Success = true,
            Message = "Student retrieved successfully",
            Data = student
        });
    }

    /// <summary>
    /// Add a new student
    /// </summary>
    /// <param name="createStudentDto">Student details</param>
    /// <returns>Created student</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<StudentDto>>> AddStudent(CreateStudentDto createStudentDto)
    {
        _logger.LogInformation("POST: Creating new student: {StudentName}", createStudentDto.Name);

        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<StudentDto>
            {
                Success = false,
                Message = "Invalid student data",
                Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
            });

        var createdStudent = await _studentService.AddStudentAsync(createStudentDto);
        return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, 
            new ApiResponse<StudentDto>
            {
                Success = true,
                Message = "Student created successfully",
                Data = createdStudent
            });
    }

    /// <summary>
    /// Update an existing student
    /// </summary>
    /// <param name="id">Student id</param>
    /// <param name="updateStudentDto">Updated student details</param>
    /// <returns>Updated student</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> UpdateStudent(int id, UpdateStudentDto updateStudentDto)
    {
        _logger.LogInformation("PUT: Updating student with id: {StudentId}", id);

        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<StudentDto>
            {
                Success = false,
                Message = "Invalid student data",
                Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
            });

        try
        {
            var updatedStudent = await _studentService.UpdateStudentAsync(id, updateStudentDto);
            return Ok(new ApiResponse<StudentDto>
            {
                Success = true,
                Message = "Student updated successfully",
                Data = updatedStudent
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiResponse<StudentDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Delete a student
    /// </summary>
    /// <param name="id">Student id</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteStudent(int id)
    {
        _logger.LogInformation("DELETE: Deleting student with id: {StudentId}", id);

        var result = await _studentService.DeleteStudentAsync(id);

        if (!result)
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = $"Student with id {id} not found"
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Student deleted successfully",
            Data = null
        });
    }
}
