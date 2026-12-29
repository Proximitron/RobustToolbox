using System;
using NUnit.Framework;
using Robust.Shared.IoC;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Tests.IoC;

[TestFixture]
[TestOf(typeof(DependencyCollection))]
internal sealed class DependencyTypeCheckTest
{
    [Test]
    public void FactoryReturningWrongTypeIsRejected()
    {
        var deps = new DependencyCollection();
        deps.Register(typeof(ServiceA), () => new ServiceB());

        Assert.Throws<InvalidOperationException>(() => deps.BuildGraph());
    }

    [Test]
    public void SharedImplementationOfWrongTypeIsRejected()
    {
        var deps = new DependencyCollection();
        deps.Register(typeof(ServiceB), typeof(ServiceB), () => new ServiceB());
        deps.Register(typeof(ServiceA), typeof(ServiceB), () => new ServiceB());

        Assert.Throws<InvalidOperationException>(() => deps.BuildGraph());
    }

    [Test]
    public void LazyFactoryReturningWrongTypeIsNotInjected()
    {
        var deps = new DependencyCollection();
        deps.RegisterBaseGenericLazy(typeof(Generic<>), (_, _) => new ServiceB());
        deps.BuildGraph();

        var target = new Target();
        Assert.Throws<InvalidOperationException>(() => deps.InjectDependencies(target));
        Assert.That(target.Field, Is.Null);
    }

    [Test]
    public void LazyFactoryIsInjected()
    {
        var deps = new DependencyCollection();
        deps.RegisterBaseGenericLazy(typeof(Generic<>), (type, _) => Activator.CreateInstance(type)!);
        deps.BuildGraph();

        var target = new Target();
        deps.InjectDependencies(target);
        Assert.That(target.Field, Is.TypeOf<Generic<int>>());
    }

    private sealed class ServiceA;

    private sealed class ServiceB;

    private sealed class Generic<T>;

#pragma warning disable RA0050
    private sealed class Target
    {
        [Dependency] public Generic<int> Field = default!;
    }
#pragma warning restore RA0050
}
