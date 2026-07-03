namespace Partner_app.ViewModels.Stay
{
    public class BookingMasterViewModels
    {
        public int BOOKING_ID { get; set; }
        public string BOOKING_CODE { get; set; }
        public int PROPERTY_ID { get; set; }
        public int USER_ID { get; set; }
        public int BOOKING_STATUS { get; set; }
        public int DURATION_DAYS { get; set; }
        public int DURATION_MONTHS { get; set; }
        public string PRICE_CONFIRMATION { get; set; } = "";
        public int SHARE_TYPE { get; set; }
        public string ADDRESS { get; set; } 
        public string AADHAR_number { get; set; } 
        public string PURPOSE { get; set; } = "";
        public int IS_ACCEPTED { get; set; }
        public string aadhar_image { get; set; }
        public int IS_MESS { get; set; }
        public decimal MESS_PRICE { get; set; }
        public string UserName { get; set; }
        public string UserNumber { get; set; }
        public string FULLNAME { get; set; } = "";
        public int ROOM_TYPE_ID { get; set; }
        public int canclebookingId { get; set; }
        public string PROPERTYNAME { get; set; }
        public string BookingStatusName { get; set; }
        public int User_Type_Id { get; set; }
        public int VerificationPin { get; set; }
        public int BOOKED_COUNT { get; set; }
        public decimal LATITUDE { get; set; }

        public decimal LONGITUDE { get; set; }
        public string PropertyAddress { get; set; } = "";
    }
}
