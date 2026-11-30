using TrainingManagementSystem.Models;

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
        public bool HasInstructors(int id)
        {
            return context.Instructors.Any(i => i.DeptId == id);
        }
        public bool HasCourses(int id)
        {
            return context.Courses.Any(c => c.DeptId == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
