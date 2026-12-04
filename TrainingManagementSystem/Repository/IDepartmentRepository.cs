using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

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
        bool Exists(int id);
        PagedResult<Department> Filter(string? searchName,string?sortOrder,int pageNumber);
        void Save();
    }
}
