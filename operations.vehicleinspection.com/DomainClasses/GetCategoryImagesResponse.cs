using System.Collections.Generic;

namespace operations.vehicleinspection.com.DomainClasses
{
    public class GetCategoryImagesResponse
    {
        ///<summary>
        /// Used to store the Category Id
        ///</summary>
        public int CategoryId { get; set; }

        ///<summary>
        /// Used to store the Category
        ///</summary>
        public string Category { get; set; }

        ///<summary>
        /// Used to store the Images
        ///</summary>
        public IEnumerable<CategoryImage> Images { get; set; }
    }

    public class CategoryImage
    {
        ///<summary>
        /// Used to store the Image Id
        ///</summary>
        public int ImageId { get; set; }

        ///<summary>
        /// Used to store the Image Path
        ///</summary>
        public string ImagePath { get; set; }
    }
}
