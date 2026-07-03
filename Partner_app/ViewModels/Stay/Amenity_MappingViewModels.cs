namespace Partner_app.ViewModels.Stay
{
    public class Amenity_MappingViewModels
    {
        public int AMENITY_MAPPING_ID { get; set; }
        public string ENTITY_TYPE { get; set; }
        public int ENTITY_ID { get; set; }
        public int AMENITY_ID { get; set; }
        public int IS_AVAILABLE { get; set; }
        public int IS_PAID { get; set; }
        public decimal AMENITY_COST { get; set; }
        public string AMENITY_NAME { get; set; }
        public string AMENITY_ICON { get; set; }
    }


    public class AmenityMasterViewModels
    {
        public int AMENITY_ID { get; set; }
        public string AMENITY_NAME { get; set; }
        public string AMENITY_ICON { get; set; }
        public bool IsSelected { get; set; }
        public int USER_ID { get; set; }
    }
}
