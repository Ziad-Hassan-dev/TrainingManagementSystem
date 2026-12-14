using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class CourseResultRepository : ICourseResultRepository
    {
        Context context;
        public CourseResultRepository(Context _context)
        {
            context = _context;
        }
        public void Add(CourseResult courseResult)
        {
            context.Add(courseResult);
        }
        public void Update(CourseResult courseResult)
        {
            context.Update(courseResult);
        }
        public void Delete(CourseResult courseResult)
        {
            context.Remove(courseResult);
        }
        public List<CourseResult> GetAll()
        {
            return context.CourseResults.ToList();
        }
        public CourseResult? GetById(int id)
        {
            return context.CourseResults.FirstOrDefault(r => r.EnrollmentId == id);
        }
        public bool Exists(int id)
        {
            return context.CourseResults.Any(r => r.EnrollmentId == id);
        }
        public PagedResult<CourseResult> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<CourseResult> results = context.CourseResults;
            if (!string.IsNullOrWhiteSpace(searchName))
                results =
                    results.Where(r => r.CourseEnrollment.Trainee.Name.Contains(searchName)
                    && r.CourseEnrollment.Course.Name.Contains(searchName));

            if (sortOrdered == "name_asc")
                results =
                    results
                    .OrderBy(r => r.CourseEnrollment.Trainee.Name)
                    .ThenBy(r => r.CourseEnrollment.Course.Name);
            else if (sortOrdered == "name_desc")
                results =
                    results
                    .OrderByDescending(r => r.CourseEnrollment.Trainee.Name)
                    .ThenBy(r => r.CourseEnrollment.Course.Name);

            if (pageNumber < 1) pageNumber = 1;
            int pageSize = 10;
            int totalRecords = results.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;
            int skip = (pageNumber - 1) * pageSize;

            List<CourseResult> resultsList =
                results
                .Include(r => r.CourseEnrollment)
                .ThenInclude(cr => cr.Trainee)
                .Include(r => r.CourseEnrollment)
                .ThenInclude(cr => cr.Course)
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return new PagedResult<CourseResult>
            {
                Items = resultsList,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                SearchName = searchName,
                SortOrdered = sortOrdered
            };
        }
        public bool ExistsByEnrollmentId(int enrollmentId)
        {
            return context.CourseResults.Any(r => r.EnrollmentId == enrollmentId);
        }
        public List<EnrollmentDropdownViewModel> GetEnrollmentsForDropdown()
        {
            return context.CourseEnrollments
                .Select(e => new EnrollmentDropdownViewModel
                {
                    Id = e.Id,
                    Text = e.Trainee.Name + " " + e.Course.Name
                })
                .ToList();
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
