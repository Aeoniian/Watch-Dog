using System.Reflection;
using Newtonsoft.Json.Linq;

namespace WatchDog;

internal sealed partial class Watchdog
{
    private readonly PropertyInfo? _hostWatchdog;
    private readonly PropertyInfo? _hostRelogging;
    private readonly PropertyInfo? _scriptPaused;
    private long _combatProgress;
    private long _observedCombatProgress;

    private bool ScriptPaused => ReadFlag(_scriptPaused, _manager);
    private bool HostIsRelogging => ReadFlag(_hostRelogging, () => _bot.Servers);

    private static bool ReadFlag(PropertyInfo? property, object? instance)
    {
        try { return property?.GetValue(instance) is true; }
        catch { return false; }
    }

    private static bool ReadFlag(PropertyInfo? property, Func<object> instance)
    {
        if (property is null)
            return false;
        try { return ReadFlag(property, instance()); }
        catch { return false; }
    }

    private bool HostHandlesScriptStalls()
    {
        try
        {
            object? watchdog = _hostWatchdog?.GetValue(_bot);
            return watchdog?.GetType().GetProperty("IsRunning")?.GetValue(watchdog) is true;
        }
        catch { return false; }
    }

    private void RecordCombatProgress(JObject packet)
    {
        if (packet["params"]?["dataObj"] is not JObject data)
            return;
        string? command = (string?)data["cmd"];
        if (command is not ("ct" or "sars"))
            return;

        int actor = _bot.Player.ID;
        if (actor > 0 && IsOwnCombatProgress(data, $"p:{actor}"))
            Interlocked.Increment(ref _combatProgress);
    }

    internal static bool IsOwnCombatProgress(JObject data, string actor) =>
        (string?)data["cmd"] switch
        {
            "ct" => data["sarsa"] is JArray actions && actions.OfType<JObject>().Any(a => IsOwnMonsterHit(a, actor)),
            "sars" => IsOwnMonsterHit(data, actor),
            _ => false
        };

    private static bool IsOwnMonsterHit(JObject action, string actor)
    {
        if (action["cInf"]?.Type != JTokenType.String ||
            !string.Equals((string?)action["cInf"], actor, StringComparison.Ordinal) ||
            action["iRes"]?.Type != JTokenType.Integer || (long?)action["iRes"] != 1 ||
            action["a"] is not JArray targets)
            return false;

        return targets.OfType<JObject>().Any(target =>
            target["tInf"]?.Type == JTokenType.String &&
            ((string?)target["tInf"])?.StartsWith("m:", StringComparison.Ordinal) == true &&
            target["hp"]?.Type is JTokenType.Integer or JTokenType.Float && (double?)target["hp"] > 0);
    }
}
