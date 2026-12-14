using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public interface ITraineeRepository
    {
        void Add(Trainee trainee);
        void Update(Trainee trainee);
        void Delete(Trainee trainee);
        List<Trainee> GetAll();
        Trainee? GetById(int id);
        PagedResult<Trainee> Filter(string? searchName, string sortOrdered, int pageNumber = 1);
        bool Exists(int id);
        bool HasEnrollments(int TraineeId);
        void Save();
    }
}
