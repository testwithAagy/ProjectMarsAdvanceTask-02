namespace AdvanceTaskMarsPart2.Models
{
    public class ManageRequestData
    {
        public string Category { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string Date { get; set; }
        public string Actions { get; set; }

        public string Comment { get; set; }
        public int CommunicationRating { get; set; }
        public int ServiceRating { get; set; }
        public int RecommendRating { get; set; }

    }
}