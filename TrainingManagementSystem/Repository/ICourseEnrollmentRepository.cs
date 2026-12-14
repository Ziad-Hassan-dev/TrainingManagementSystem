using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public interface ICourseEnrollmentRepository
    {
        void Add(CourseEnrollment courseEnrollment);
        void Update(CourseEnrollment courseEnrollment);
        void Delete(CourseEnrollment courseEnrollment);
        List<CourseEnrollment> GetAll();
        CourseEnrollment? GetById(int id);
        PagedResult<CourseEnrollment> Filter(string? searchName, string? sortOrdered, int pageNumber);
        bool Exists(int id);
        bool HasEnrollments(int courseId);
        bool HasValidEnrollment(CourseResultFormViewModel enrollment);
        bool IsAlreadyEnrolled(CourseEnrollmentFormViewModel enrollment);
        void Save();
    }
}
