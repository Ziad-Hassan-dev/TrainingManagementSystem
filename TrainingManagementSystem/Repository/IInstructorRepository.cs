using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public interface IInstructorRepository
    {
        void Add(Instructor instructor);
        void Update(Instructor instructor);
        void Delete(Instructor instructor);
        List<Instructor> GetAll();
        PagedResult<Instructor> Filter(string? searchName, string? sortOrdered, int pageNumber);
        List<Instructor> GetInstructorsIncludeDepartment();
        Instructor? GetById(int id);
        bool Exists(int? id);
        void Save();
    }
}
