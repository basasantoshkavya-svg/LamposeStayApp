using System.ComponentModel.DataAnnotations;

namespace Partner_app.ViewModels.Stay
{
    public class PropertyMasterViewModels
    {
        public int PROPERTY_ID { get; set; }
        public int PARTNER_USER_ID { get; set; }
        public int PROPERTY_TYPE_ID { get; set; }
        [Required(ErrorMessage = "Property name is required")]
        public string PROPERTY_NAME { get; set; }
        public string PROPERTY_CATEGORY { get; set; } = "";
        public int GENDER_TYPE { get; set; }
        public string ADDRESS { get; set; }
        public string CITY { get; set; }
        public string STATE { get; set; }
        public string PINCODE { get; set; } 
        public decimal LATITUDE { get; set; }
        public decimal LONGITUDE { get; set; }
        public decimal DISTANCE_FROM_CITY_CENTER { get; set; }
        [Required(ErrorMessage = "Price is required")]
        public decimal MIN_PRICE_PER_DAY { get; set; }
        public decimal MIN_PRICE_PER_MONTH { get; set; }
        public decimal MIN_PRICE { get; set; }
        public decimal MAX_PRICE { get; set; }
        public decimal SECURITY_DEPOSIT { get; set; }
        public int TOTAL_ROOMS { get; set; }
        public int AVAILABLE_ROOMS { get; set; }
        public int CAPACITY { get; set; }
        public string DESCRIPTION { get; set; } = "";
        public decimal AVERAGE_RATING { get; set; }
        public int TOTAL_REVIEWS { get; set; }
        public string AVAILABILITY_STATUS { get; set; } = "";
        public int IS_VERIFIED { get; set; }
        public string LANDMARK { get; set; } = "";
        public TimeSpan CHECK_IN_TIME { get; set; }
        public TimeSpan CHECK_OUT_TIME { get; set; }
        public int MIN_STAY_DAYS { get; set; }
        public string IMAGE_URL { get; set; } = "";
        public string ADDRESS_LINE1 { get; set; } = "";
        public string ADDRESS_LINE2 { get; set; } = "";
        [Required(ErrorMessage = "Owner name is required")]
        public string OWNER_NAME { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit phone number")]
        public string PHONE_NUMBER { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string EMAIL { get; set; }
        public string PAN { get; set; } = "";
        public string ZONE_ID { get; set; } = "";
        public string GST_NUMBER { get; set; } = "";
        public int GROUP_ID { get; set; }
        public int USER_ID { get; set; }
        public int IS_SUBMIT { get; set; }
        public string WhatsApp_Number { get; set; }
        //objAmenity_MappingViewModels
        public int AMENITY_MAPPING_ID { get; set; }
        //public int PROPERTY_ID { get; set; }
        public int AMENITY_ID { get; set; }
        public int IS_AVAILABLE { get; set; }
        public int IS_PAID { get; set; }
        public decimal AMENITY_COST { get; set; }
        //objRoomType

        public int ROOM_SHARING_TYPE_ID { get; set; }
        //public int PROPERTY_ID { get; set; }
        public int ROOM_TYPE_ID { get; set; }
        public decimal SHARING_COST { get; set; }

        public string RegistrationNo { get; set; } = "";
        public int is_mess { get; set; }
        public int mess_price { get; set; }
        public int is_fav { get; set; }
        public int favstatus { get; set; }
        public int Favourites_id { get; set; }

        public int ACTIVE { get; set; }
    }


    public class objAmenity_MappingViewModels
    {
        public int AMENITY_MAPPING_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int AMENITY_ID { get; set; }
        public int IS_AVAILABLE { get; set; }
        public int IS_PAID { get; set; }
        public decimal AMENITY_COST { get; set; }
    }
    public class objRoomType
    {
        public int ROOM_SHARING_TYPE_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int ROOM_TYPE_ID { get; set; }
        public decimal SHARING_COST { get; set; }
        public int ACTIVE { get; set; }
    }

    public class ImageUploadModel
    {
        public int IMAGE_ID { get; set; } = 0;
        public int PROPERTY_ID { get; set; }
        public string IMAGE_URL { get; set; }
    }
    public class validationsPropertyvm
    {
        [Required(ErrorMessage = "PAN Number Required")]
        [StringLength(150)]
        public string PAN { get; set; }
        [Required(ErrorMessage = "GST_NUMBER Required")]
        [StringLength(20)]
        public string GST_NUMBER { get; set; }
        [Required(ErrorMessage = "FSSAI_LICENSE Required")]
        [StringLength(20)]
        public string RegistrationNo { get; set; }
    }
}
