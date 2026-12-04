namespace TrainingManagementSystem.Repository
{
    public interface ICourseEnrollmentRepository
    {
        bool Exists(int id);
        bool HasEnrollments(int courseId);
    }
}
