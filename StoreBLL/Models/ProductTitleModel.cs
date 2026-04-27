namespace StoreBLL.Models
{
    /// <summary>
    /// Represents a product title with its associated category information.
    /// </summary>
    public class ProductTitleModel : AbstractModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductTitleModel"/> class.
        /// </summary>
        /// <param name="id">The unique identifier of the product title.</param>
        /// <param name="title">The name/title of the product.</param>
        /// <param name="categoryId">The identifier of the category.</param>
        public ProductTitleModel(int id, string title, int categoryId)
            : base(id)
        {
            this.Title = title;
            this.CategoryId = categoryId;
            this.CategoryName = string.Empty;
        }

        /// <summary>
        /// Gets or sets the product title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the category identifier.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the category name.
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// Returns a string representation of the product title.
        /// </summary>
        /// <returns>A formatted string containing product title details.</returns>
        public override string ToString()
        {
            return $"Title ID: {this.Id} | Name: {this.Title} | Category: {this.CategoryName ?? this.CategoryId.ToString()}";
        }
    }
}