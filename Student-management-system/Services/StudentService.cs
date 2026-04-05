using Student_management_system.DTOs;
using Student_management_system.Models;
using Student_management_system.Repositories;

namespace Student_management_system.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly ILogger<StudentService> _logger;

    public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<StudentDto>> GetAllStudentsAsync()
    {
        _logger.LogInformation("Fetching all students");
        var students = await _repository.GetAllStudentsAsync();
        return students.Select(MapToDto).ToList();
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        _logger.LogInformation("Fetching student with id: {StudentId}", id);
        var student = await _repository.GetStudentByIdAsync(id);
        return student == null ? null : MapToDto(student);
    }

    public async Task<StudentDto> AddStudentAsync(CreateStudentDto createStudentDto)
    {
        _logger.LogInformation("Adding new student: {StudentName}", createStudentDto.Name);
        
        var student = new Student
        {
            Name = createStudentDto.Name,
            Email = createStudentDto.Email,
            Age = createStudentDto.Age,
            Course = createStudentDto.Course,
            CreatedDate = DateTime.UtcNow
        };

        var addedStudent = await _repository.AddStudentAsync(student);
        _logger.LogInformation("Student added successfully with id: {StudentId}", addedStudent.Id);
        return MapToDto(addedStudent);
    }

    public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
    {
        _logger.LogInformation("Updating student with id: {StudentId}", id);
        
        var student = await _repository.GetStudentByIdAsync(id);
        if (student == null)
            throw new KeyNotFoundException($"Student with id {id} not found");

        student.Name = updateStudentDto.Name;
        student.Email = updateStudentDto.Email;
        student.Age = updateStudentDto.Age;
        student.Course = updateStudentDto.Course;

        var updatedStudent = await _repository.UpdateStudentAsync(student);
        _logger.LogInformation("Student updated successfully with id: {StudentId}", id);
        return MapToDto(updatedStudent);
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        _logger.LogInformation("Deleting student with id: {StudentId}", id);
        var result = await _repository.DeleteStudentAsync(id);
        if (result)
            _logger.LogInformation("Student deleted successfully with id: {StudentId}", id);
        else
            _logger.LogWarning("Student with id {StudentId} not found for deletion", id);
        
        return result;
    }

    private static StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age,
            Course = student.Course,
            CreatedDate = student.CreatedDate
        };
    }
}
