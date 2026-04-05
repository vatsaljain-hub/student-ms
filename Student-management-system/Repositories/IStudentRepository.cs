using Student_management_system.Models;

namespace Student_management_system.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> AddStudentAsync(Student student);
    Task<Student> UpdateStudentAsync(Student student);
    Task<bool> DeleteStudentAsync(int id);
    Task SaveChangesAsync();
}
