using System.Collections.Generic;
using System.IO;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Configuration;

internal partial interface IConfigurationManagerInternal
{
    bool IsReplicatedCVar(string name);

    HashSet<string> LoadReplicatedFromTomlStream(Stream stream);
}
