using SceneVitals.Core.Export;
using SceneVitals.Core.Models;
using SceneVitals.Core.Scoring;
using SceneVitals.Playground.FakeScenes;
using SceneVitals.Playground.Presets;

var snapshot = MobileScenes.BossFight();
var preset   = MobilePresets.BossFight(TargetProfile.Mobile);
var result   = new SceneScorer(preset).Score(snapshot);

SceneScoreJsonExporter.ToFile(result, "scenevitals-result.json");
SceneScoreConsolePrinter.Print(result);