namespace Partner_app.ViewModels.Stay
{
    public class ComplainViewModels
    {
        public int CATEGORY_ID { get; set; }
        public string CATEGORY_NAME { get; set; }
        public string DESCRIPTION { get; set; }
    }


    public class RaiseComplaintViewModels
    {
        public int COMPLAINT_ID { get; set; }
        public int user_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int CATEGORY_ID { get; set; }
        public string ISSUE_TITLE { get; set; } = "";
        public string ISSUE_DESCRIPTION { get; set; } = "";
        public string IMAGE_URL { get; set; } = "";
        public string COMPLAINT_CODE { get; set; } = "CMP" + DateTime.Now.Ticks;
        public string COMPLAINT_CATEGORY { get; set; } = "";
        public string PRIORITY { get; set; } = "";
        public int ASSIGNED_TO { get; set; }
        public string RESOLUTION_NOTES { get; set; } = "";
        public DateTime RESOLVED_DATE { get; set; } = DateTime.Now;
        public int complaint_status { get; set; }
        public string CATEGORY_NAME { get; set; } = "";
        public DateTime CREATED_DATE { get; set; }
    }
}
