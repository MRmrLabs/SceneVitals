using SceneVitals.Core;
using SceneVitals.Core.Export;
using SceneVitals.Core.Models;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Presets.BuiltIn;

PresetStorage.Initialize(BuiltInPresetDefinitions.All());

var snapshot = SampleSnapshots.Mobile();
var score    = SceneVitalsEngine.Analyze(snapshot, TargetProfile.Mobile, "Mobile_Default");

SceneScoreConsolePrinter.Print(score);