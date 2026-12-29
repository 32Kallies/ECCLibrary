using System;
using JetBrains.Annotations;

namespace ECCLibrary.Data;

/// <summary>
/// A union type that specifies a method to obtain a creature model.
/// </summary>
public union CreatureModel(Func<GameObject>, Func<IOut<GameObject>, IEnumerator>)
{
    /// <summary>
    /// Asynchronously fetches the model and stores the GameObject in <paramref name="result"/>.
    /// </summary>
    /// <param name="result">The object that stores the resulting model GameObject. See <see cref="TaskResult{T}"/>.</param>
    /// <exception cref="InvalidDataException">Throws an exception if an unsupported model type is used.</exception>
    [Pure]
    public IEnumerator GetModelAsync(IOut<GameObject> result)
    {
        GameObject model;
        switch (this)
        {
            case Func<GameObject> modelCallback:
                model = modelCallback();
                break;
            case Func<IOut<GameObject>, IEnumerator> modelCallbackTask:
                var taskResult = new TaskResult<GameObject>();
                yield return modelCallbackTask.Invoke(taskResult);
                model = taskResult.Get();
                break;
            default: throw new InvalidDataException("Unrecognized creature model type");
        }
        if (model == null) ECCPlugin.Logger.LogError("CreatureModel returned a null/missing GameObject");
        result.Set(model);
    }
}