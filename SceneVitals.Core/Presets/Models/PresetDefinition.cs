using SceneVitals.Core.Models;

namespace SceneVitals.Core.Presets.Models;

public class PresetDefinition
{
    public string Name { get; set; } = "";
    public TargetProfile Target { get; set; }
    public List<RuleDefinition> Rules { get; set; } = new();
}