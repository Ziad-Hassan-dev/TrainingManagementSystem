namespace TrainingManagementSystem.ViewModel
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public string? SearchName { get; set; }
        public string? SortOrdered { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
