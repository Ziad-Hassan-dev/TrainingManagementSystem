using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        Context context;
        public DepartmentRepository(Context _context)
        {
            context = _context; 
        }
        public void Add(Department department)
        {
            context.Add(department);
        }
        public void Update(Department department)
        {
            context.Update(department);
        }
        public void Delete(Department department)
        {
            context.Remove(department);
        }
        public List<Department> GetAll()
        {
            return context.Departments.ToList();
        }
        public Department? GetById(int id)
        {
            return context.Departments.FirstOrDefault(d => d.Id == id);
        }
        public PagedResult<Department> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<Department> departments = context.Departments;
            if (!string.IsNullOrWhiteSpace(searchName))
                departments = departments
                    .Where(d => d.Name.Contains(searchName));

            if (sortOrdered == "name_asc")
                departments =
                    departments.OrderBy(d => d.Name);
            else if (sortOrdered == "name_desc")
                departments = 
                    departments.OrderByDescending(d => d.Name);
            if (pageNumber < 1)
                pageNumber = 1;

            int pageSize = 10;
            int totalRecords = departments.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;

            int skip = (pageNumber - 1) * pageSize;

            List<Department> departmentsList =
                departments
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Department>
            {
                Items = departmentsList,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                SearchName = searchName,
                SortOrdered = sortOrdered
            };
        }
        public bool HasInstructors(int id)
        {
            return context.Instructors.Any(i => i.DeptId == id);
        }
        public bool HasCourses(int id)
        {
            return context.Courses.Any(c => c.DeptId == id);
        }
        public bool Exists(int id)
        {
            return context.Departments.Any(d => d.Id == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
