using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class CourseEnrollmentRepository : ICourseEnrollmentRepository
    {
        Context context;
        public CourseEnrollmentRepository(Context _context)
        {
            context = _context;
        }
        public void Add(CourseEnrollment courseEnrollment)
        {
            context.Add(courseEnrollment);
        }
        public void Update(CourseEnrollment courseEnrollment)
        {
            context.Update(courseEnrollment);
        }
        public void Delete(CourseEnrollment courseEnrollment)
        {
            context.Remove(courseEnrollment);
        }
        public List<CourseEnrollment> GetAll()
        {
            return context.CourseEnrollments.ToList();
        }
        public CourseEnrollment? GetById(int id)
        {
            return context.CourseEnrollments.FirstOrDefault(e => e.Id == id);
        }
        public PagedResult<CourseEnrollment> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<CourseEnrollment> courseEnrollments =
                context.CourseEnrollments;

            if (!string.IsNullOrWhiteSpace(searchName))
                courseEnrollments =
                    courseEnrollments
                    .Where(e => e.Trainee.Name.Contains(searchName)
                    || e.Course.Name.Contains(searchName));

            if (sortOrdered == "name_asc")
                courseEnrollments = courseEnrollments
                    .OrderBy(e => e.Trainee.Name)
                    .ThenBy(e => e.Course.Name);
            else if (sortOrdered == "name_desc")
                courseEnrollments = courseEnrollments
                    .OrderByDescending(e => e.Trainee.Name)
                    .ThenBy(e => e.Course.Name);

            if (pageNumber < 1)
                pageNumber = 1;
            int pageSize = 10;
            int totalRecords = courseEnrollments.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;
            int skip = (pageNumber - 1) * pageSize;

            List<CourseEnrollment> courseEnrollmentsList =
                courseEnrollments
                .Include(e => e.Trainee)
                .Include(e => e.Course)
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return new PagedResult<CourseEnrollment>
            {
                Items = courseEnrollmentsList,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                SearchName = searchName,
                SortOrdered = sortOrdered,
            };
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
        public bool IsAlreadyEnrolled(CourseEnrollmentFormViewModel enrollment)
        {
            return context.CourseEnrollments
                .Any(e => e.TraineeId == enrollment.TraineeId
                && e.CourseId == enrollment.CourseId
                && e.Status == EnrollmentStatus.Cancelled
                && e.Id != enrollment.Id);
        }
        public bool HasValidEnrollment(CourseResultFormViewModel enrollment)
        {
            return context.CourseEnrollments
                .Any(e => e.Id == enrollment.EnrollmentId
                && e.Status != EnrollmentStatus.Cancelled);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
