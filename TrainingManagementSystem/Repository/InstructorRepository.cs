using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class InstructorRepository : IInstructorRepository
    {
        Context context;
        public InstructorRepository(Context _context)
        {
            context = _context;
        }
        public void Add(Instructor instructor)
        {
            context.Add(instructor);
        }
        public void Update(Instructor instructor)
        {
            context.Update(instructor);
        }
        public void Delete(Instructor instructor)
        {
            context.Remove(instructor);
        }
        public List<Instructor> GetAll()
        {
            return context.Instructors.ToList();
        }
        public PagedResult<Instructor> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<Instructor> instructors = context.Instructors;
            if (!string.IsNullOrWhiteSpace(searchName))
                instructors = 
                    instructors.Where(i => i.Name.Contains(searchName));

            if (sortOrdered == "name_asc")
                instructors =
                    instructors.OrderBy(i => i.Name);
            else if (sortOrdered == "name_desc")
                instructors =
                    instructors.OrderByDescending(i => i.Name);

            if (pageNumber < 1) pageNumber = 1;
            int pageSize = 10;
            int totalRecords = instructors.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (pageNumber > totalPages && totalPages > 0) 
                pageNumber = totalPages;
            int skip = (pageNumber - 1) * pageSize;

            List<Instructor> instructorsList =
                instructors
                .Include(i => i.Department)
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Instructor>
            {
                Items = instructorsList,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                SearchName = searchName,
                SortOrdered = sortOrdered
            };
        }
        public List<Instructor> GetInstructorsIncludeDepartment()
        {
            return context.Instructors.Include(i => i.Department).ToList();
        }
        public Instructor? GetById(int id)
        {
            return context.Instructors.FirstOrDefault(i => i.Id == id);
        }
        public bool Exists(int? id)
        {
            return context.Instructors.Any(i => i.Id == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
