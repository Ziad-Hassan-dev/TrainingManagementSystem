using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Repository
{
    public class CourseEnrollmentRepository : ICourseEnrollmentRepository
    {
        Context context;
        public CourseEnrollmentRepository(Context _context)
        {
            context = _context;
        }

        public bool Exists(int id)
        {
            return context.CourseEnrollments.Any(e => e.Id == id);
        }
        public bool HasEnrollments(int courseId)
        {
            return context.CourseEnrollments
                .Any(e => e.CourseId == courseId);
        }
    }
}
