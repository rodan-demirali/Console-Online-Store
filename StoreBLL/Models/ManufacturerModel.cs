namespace StoreBLL.Models;

/// <summary>
/// Represents a manufacturer in the business logic layer.
/// </summary>
public class ManufacturerModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ManufacturerModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the manufacturer.</param>
    /// <param name="name">The name of the manufacturer.</param>
    public ManufacturerModel(int id, string name)
        : base(id)
    {
        this.Name = name;
    }

    /// <summary>
    /// Gets or sets the name of the manufacturer.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Returns a string representation of the manufacturer model.
    /// </summary>
    /// <returns>A formatted string containing the manufacturer ID and name.</returns>
    public override string ToString()
    {
        return $"Manufacturer ID: {this.Id} | Name: {this.Name}";
    }
}