namespace Partner_app.ViewModels.Common
{
    public class ImageMasterViewModels
    {
        public int IMAGE_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public string IMAGE_URL { get; set; }
    }

    public class objImageMasterViewModels
    {
        public int IMAGE_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public string IMAGE_URL { get; set; }
        public bool IsPreview { get; set; }
    }
}
