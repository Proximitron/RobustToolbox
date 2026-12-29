using System;
using System.Collections.Generic;
using System.IO;
using Nett;
using Robust.Shared.Collections;
using Robust.Shared.Utility;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Configuration;

internal partial class ConfigurationManager
{
    public bool IsReplicatedCVar(string name)
    {
        using var _ = Lock.ReadGuard();
        return _configVars.TryGetValue(name, out var cVar) && IsReplicated(cVar);
    }

    public HashSet<string> LoadReplicatedFromTomlStream(Stream stream)
    {
        TomlTable table;
        try
        {
            table = Toml.ReadStream(stream);
        }
        catch (Exception e)
        {
            _sawmill.Error($"Unable to load replicated configuration from table:\n{e}");
            return [];
        }

        var loaded = new HashSet<string>();
        var callbackEvents = new ValueList<ValueChangedInvoke>();
        try
        {
            using (Lock.WriteGuard())
            {
                foreach (var (name, value) in ParseCVarValuesFromToml(table))
                {
                    if (!_configVars.TryGetValue(name, out var cVar) || !IsReplicated(cVar))
                    {
                        _sawmill.Debug($"Ignoring CVar that is not replicated: {name}");
                        continue;
                    }

                    var modified = cVar.ConfigModified;
                    LoadParsedVar(name, value, ref callbackEvents);
                    cVar.ConfigModified = modified;
                    loaded.Add(name);
                }
            }
        }
        finally
        {
            RunDeferredInvokeCallbacks(in callbackEvents);
        }

        return loaded;
    }

    private static bool IsReplicated(ConfigVar cVar)
    {
        return cVar.Registered && (cVar.Flags & CVar.REPLICATED) != 0;
    }
}
