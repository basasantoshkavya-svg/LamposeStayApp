namespace Partner_app.ViewModels.Food
{
    public class RestaurantTypeMasterViewModels
    {
        public int RESTAURANT_TYPE_ID { get; set; }
        public string TYPE_NAME { get; set; }
        public string DESCRIPTION { get; set; }
        public int USER_ID { get; set; }
    }


    public class LiveUrlViewModel
    {
        //public string LiveURL { get; set; } = "http://localhost:5146";
        // public string LiveURL { get; set; } = "https://localhost:44300";
    // public string LiveURL { get; set; } = "https://localhost:7002";
        public string LiveURL { get; set; } = "https://lamposeapi.thekgtech.com";

    }
}
