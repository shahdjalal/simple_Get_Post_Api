namespace Tasks.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool Completed { get; set; } = false;
        public DateTime CreatedAt { get; set; }=DateTime.Now;
    }
}
