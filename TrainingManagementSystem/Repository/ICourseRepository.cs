using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public interface ICourseRepository
    {
        void Add(Course course);
        void Update(Course course);
        void Delete(Course course);
        List<Course> GetAll();
        List<Course> GetCoursesIncludeDepartmentAndInstructor();
        Course? GetById(int id);
        PagedResult<Course> Filter(string? searchName, string? sortOrdered, int pageNumber);
        bool Exists(int id);
        void Save();
    }
}
