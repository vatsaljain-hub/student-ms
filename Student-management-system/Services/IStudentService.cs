using Student_management_system.DTOs;

namespace Student_management_system.Services;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllStudentsAsync();
    Task<StudentDto?> GetStudentByIdAsync(int id);
    Task<StudentDto> AddStudentAsync(CreateStudentDto createStudentDto);
    Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto);
    Task<bool> DeleteStudentAsync(int id);
}
