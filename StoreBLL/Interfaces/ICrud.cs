namespace StoreBLL.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Models;

/// <summary>
/// Defines a common interface for Create, Read, Update, and Delete (CRUD) operations.
/// </summary>
public interface ICrud
{
    /// <summary>
    /// Retrieves all models.
    /// </summary>
    /// <returns>A collection of all abstract models.</returns>
    IEnumerable<AbstractModel> GetAll();

    /// <summary>
    /// Retrieves a specific model by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the model to retrieve.</param>
    /// <returns>The requested abstract model.</returns>
    AbstractModel GetById(int id);

    /// <summary>
    /// Adds a new model to the data store.
    /// </summary>
    /// <param name="model">The model to add.</param>
    void Add(AbstractModel model);

    /// <summary>
    /// Updates an existing model in the data store.
    /// </summary>
    /// <param name="model">The model containing the updated data.</param>
    void Update(AbstractModel model);

    /// <summary>
    /// Deletes a model from the data store by its identifier.
    /// </summary>
    /// <param name="modelId">The identifier of the model to delete.</param>
    void Delete(int modelId);
}