using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Repository
{
    public class TraineeRepository : ITraineeRepository
    {
        Context context;
        public TraineeRepository(Context _context)
        {
            context = _context;
        }
        public void Add(Trainee trainee)
        {
            context.Add(trainee);
        }
        public void Update(Trainee trainee)
        {
            context.Update(trainee);
        }
        public void Delete(Trainee trainee)
        {
            context.Remove(trainee);
        }
        public List<Trainee> GetAll()
        {
            return context.Trainees.ToList();
        }
        public Trainee? GetById(int id)
        {
            return context.Trainees.FirstOrDefault(t => t.Id == id);
        }
        public PagedResult<Trainee> Filter(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            IQueryable<Trainee> trainees = context.Trainees;
            if (!string.IsNullOrWhiteSpace(searchName))
                trainees =
                    trainees.Where(t => t.Name.Contains(searchName));

            if (sortOrdered == "name_asc")
                trainees =
                    trainees.OrderBy(t => t.Name);
            else if (sortOrdered == "name_desc")
                trainees =
                    trainees.OrderByDescending(t => t.Name);

            if (pageNumber < 1) pageNumber = 1;
            int pageSize = 10;
            int totalRecords = trainees.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;
            int skip = (pageNumber - 1) * pageSize;

            List<Trainee> traineesList =
                trainees
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Trainee>
            {
                Items = traineesList,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                SearchName = searchName,
                SortOrdered = sortOrdered
            };
        }
        public bool Exists(int id)
        {
            return context.Trainees.Any(t => t.Id == id);
        }
        public bool HasEnrollments(int TraineeId)
        {
            return context.CourseEnrollments.Any(e => e.TraineeId == TraineeId);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}
