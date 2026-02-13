namespace operations.vehicleinspection.com.DomainClasses
{
    public class AddCategoryImagesRequest
    {
        ///<summary>
        /// Used to store the Category Id
        ///</summary>
        public string CategoryId { get; set; }

        ///<summary>
        /// Used to store the Base64 Image
        ///</summary>
        public string Base64Image { get; set; }
    }
}
