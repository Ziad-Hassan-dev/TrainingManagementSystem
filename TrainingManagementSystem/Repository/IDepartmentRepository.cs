using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Repository
{
    public interface IDepartmentRepository
    {
        void Add(Department department);
        void Update(Department department);
        void Delete(Department department);
        List<Department> GetAll();
        Department? GetById(int id);
        bool HasInstructors(int id);
        bool HasCourses(int id);
        void Save();
    }
}
