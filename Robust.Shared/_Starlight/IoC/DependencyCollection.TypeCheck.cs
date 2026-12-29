using System;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.IoC;

internal sealed partial class DependencyCollection
{
    private static void CheckServiceType(Type serviceType, object? instance)
    {
        if (instance != null && !serviceType.IsInstanceOfType(instance))
        {
            throw new InvalidOperationException(
                $"Service instance of type {instance.GetType()} is not assignable to {serviceType}.");
        }
    }
}
