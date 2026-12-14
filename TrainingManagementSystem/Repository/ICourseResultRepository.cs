using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public interface ICourseResultRepository
    {
        void Add(CourseResult courseResult);
        void Update(CourseResult courseResult);
        void Delete(CourseResult courseResult);
        List<CourseResult> GetAll();
        CourseResult? GetById(int id);
        PagedResult<CourseResult> Filter(string? searchName, string? sortOrdered, int pageNumber);
        bool Exists(int id);
        bool ExistsByEnrollmentId(int enrollmentId);
        List<EnrollmentDropdownViewModel> GetEnrollmentsForDropdown();
        void Save();
    }
}
