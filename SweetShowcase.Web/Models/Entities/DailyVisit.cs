namespace SweetShowcase.Web.Models.Entities
{
    public class DailyVisit
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int VisitCount { get; set; }
    }
}
