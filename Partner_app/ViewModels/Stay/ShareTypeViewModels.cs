namespace Partner_app.ViewModels.Stay
{
    public class ShareTypeViewModels
    {
        public int ROOM_TYPE_ID { get; set; }
        public int SHARING_TYPE { get; set; }
        public string DESCRIPTION { get; set; }
        public int USER_ID { get; set; }
        public bool IsSelected { get; set; }
        public decimal? Cost { get; set; }
        public int ACTIVE { get; set; }
    }

    public class ROOM_SHARING_TYPE
    {
        public int ROOM_SHARING_TYPE_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int ROOM_TYPE_ID { get; set; }
        public decimal SHARING_COST { get; set; }
        public int ACTIVE { get; set; }

    }
}
