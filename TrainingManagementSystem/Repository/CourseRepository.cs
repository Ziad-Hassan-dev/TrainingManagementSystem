using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class CourseRepository : ICourseRepository
    {
        Context context;
        public CourseRepository(Context _context)
        {
            context = _context;
        }

        public void Add(Course course)
        {
            context.Add(course);
        }
        public void Update(Course course)
        {
            context.Update(course);
        }
        public void Delete(Course course)
        {
            context.Remove(course);
        }
        public PagedResult<Course> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<Course> courses = context.Courses;
            if (!string.IsNullOrWhiteSpace(searchName))
                courses = 
                    courses.Where(c => c.Name.Contains(searchName));
            if (sortOrdered == "name_asc")
                courses = 
                    courses.OrderBy(c => c.Name);
            else if (sortOrdered == "name_desc")
                courses = 
                    courses.OrderByDescending(c => c.Name);

            if (pageNumber < 1)
                pageNumber = 1;

            int pageSize = 10;
            int totalRecords = courses.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (pageNumber < totalPages && totalPages > 0)
                pageNumber = totalPages;

            int skip = (pageNumber - 1) * pageSize;
            List<Course> coursesList = 
                courses
                .Include(c=>c.Department)
                .Include(c=>c.Instructor)
                .Skip(skip)
                .Take(pageSize)
                .ToList();


            return new PagedResult<Course>
            {
                Items = coursesList,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                SearchName = searchName,
                SortOrdered = sortOrdered
            };
        }
        public List<Course> GetAll()
        {
            return context.Courses.ToList();
        }
        public List<Course> GetCoursesIncludeDepartmentAndInstructor()
        {
            return context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructor)
                .ToList();
        }
        public Course? GetById(int id)
        {
            return context.Courses.FirstOrDefault(c => c.Id == id);
        }
        public bool Exists(int id)
        {
            return context.Courses.Any(c => c.Id == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
