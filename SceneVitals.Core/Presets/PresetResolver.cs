using SceneVitals.Core.Models;

namespace SceneVitals.Core.Presets;

public static class PresetResolver
{
    public static SceneVitalsPreset Resolve(TargetProfile target, string presetName)
    {
        if (string.IsNullOrWhiteSpace(presetName))
            throw new InvalidOperationException("No preset name provided.");

        var preset = PresetStorage.Get(presetName)
            ?? throw new InvalidOperationException($"Preset '{presetName}' is not registered.");

        if (preset.Target != target)
            throw new InvalidOperationException($"Preset '{preset.Name}' targets {preset.Target}, not {target}.");

        return preset;
    }
}