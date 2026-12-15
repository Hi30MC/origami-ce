using OrigamiParts;
using Quintessential;
using OrigamiUtil;
using static Quintessential.PartCycleDelegate;
using Quintessential.Logging;

namespace Origami;

internal class Origami : QuintessentialMod {
    public override string ModId => "origami";
    public static Origami Instance { get; }

    public override void Load() {
        Instance.Log.Log(LogLevel.Info, "Origami: Paper ready to fold!");
    }

    public override void LoadContent() {
        Atoms.LoadAtoms();
        Parts.AddPartTypes();
        Wheels.AddWheelTypes();
        Instance.Log.Log(LogLevel.Info, "Origami: One thousand cranes folded!");
    }
    public override void LoadCompatContent() {
        bool NeuvolicsLoaded = QuintessentialLoader.IsModPresent("neuvolics");
        bool SennmetalsLoaded = QuintessentialLoader.IsModPresent("sennmetals");

        if (NeuvolicsLoaded || SennmetalsLoaded)
        {
            Instance.AddPartType(Parts.Translation, "translation", TranslationGlyph.Render);
            QApi.AddPartTypeToPanel(Parts.Translation, Parts.LowRegeneration);
            Instance.AddPuzzlePermission("translation");
            QApi.BindGlyphCycle(Parts.Translation, new(PartCycleExecutionType.Normal, TranslationGlyph.OnCyle));
            Instance.AddRecipe(new(), Parts.Translation.Id, Parts.Translation.Id);
        }
        if (NeuvolicsLoaded)
        {
            Instance.Log.Log(LogLevel.Info, "Origami: Found Neuvolics");
            ImportManager.ImportNeuvolics();
            Parts.Translation.description = Translations.Translate("Translates between orineuvolic pairs");
        }
        if (SennmetalsLoaded)
        {
            Instance.Log.Log(LogLevel.Info, "Origami: Found Sennmetals");
            ImportManager.ImportSennmetals();
            Parts.Translation.description = Translations.Translate("Translates between orisennmetallic pairs");
        }
        if (NeuvolicsLoaded && SennmetalsLoaded) Parts.Translation.description = Translations.Translate("Translates between orisenneuvolic pairs");
        GlyphLUT.GenerateLUTs();

        ImportManager.ImportStickyFixes();
        ImportManager.StickyFixesAPI.GetDisposalErrorLUT().Add(Atoms.homonculum, Origami.Instance.Translate("parts.disposal_error"));

        Instance.Log.Log(LogLevel.Info, "Origami: Paper types diversified.");
    }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
    public override void Unload() {
        Instance.Log.Log(LogLevel.Info, "Origami: Paper stored for later use.");
    }
}
