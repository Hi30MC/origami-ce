using System;
using Quintessential;
using OrigamiUtil;
using Origami;
using System.Collections.Generic;
using System.Dynamic;
// using Tweakaroo;

namespace OrigamiParts;

internal static class CompositionGlyph {

    public static readonly HexIndex CompositionInputA = new(-1, 0);
    public static readonly HexIndex CompositionInputB = new(0, 0);
    public static readonly HexIndex CompositionOutput = new(0, 1);
    public static readonly LightDirTextures CompositionBase = AssetLoaderHelper.LoadLightDir("textures/parts/Hi30MC/Origami/composition");
    public static readonly Tip tip = new()
    {
        id = "composition_glyph",
        name = Origami.Origami.Instance.Translate("tips.composition.name"),
        description = Origami.Origami.Instance.Translate("tips.composition.desc"),
        fileName = "composition",
        simulationOffset = HexGrid.standardGrid.ToPixelCoords(new HexIndex(2, -2)),
    };

    // [Tweak("Test Int")]
    // [TweakSlider(-200f, 200f, true)]
    // private static readonly float posx = 0f;
    // [Tweak("Test Int")]
    // [TweakSlider(-200f, 200f, true)]
    // private static readonly float posy = 0f;
    // [Tweak("Test Int")]
    // [TweakSlider(-200f, 200f, true)]
    // private static readonly float rotx = 41f;
    // [Tweak("Test Int")]
    // [TweakSlider(-200f, 200f, true)]
    // private static readonly float roty = 49f;

    public static void Render(Part part, Vector2 pos, SolutionEditorBase editor, PartRenderer renderer)
    {
        PartSimState pss = editor.GetSimulation().GetSimState(part);
        IntermediatePartState uco = editor.GetIntermState(part, pos);
        float time = editor.GetCycleTime();

        // draw inputs and output below shadow before base to get the shadow texture part of things, lazy I know.
        renderer.RenderShadowCircle(Parts.io_shadow, CompositionInputA, 0);
        renderer.RenderShadowCircle(Parts.io_shadow, CompositionInputB, 0);
        // output under iris
        renderer.RenderRotating(Parts.io_shadow, CompositionOutput, Vector2.Zero);

        // draw base
        // renderer.RenderTrackLights(CompositionBase, CompositionInputA, new(posx, posy), new(rotx, roty), 0);
        renderer.RenderTrackLights(CompositionBase, CompositionInputA, new(0, 0), new(41, 49), 0);

        // standard iris code
        int IrisFrame = 15;
        bool AfterIrisOpens = false;
        Molecule RisingAtom = null;
        Vector2 RisingOffset = uco.pos + HexGrid.standardGrid.ToPixelCoords(CompositionOutput).Rotated(uco.rotation);


        // if ejecting, animate iris
        if (pss.isProcessing)
        {
            // LERP at double speed (from 1 to 0 is closed to open, but double the range for double speed).
            IrisFrame = Utils.Clamp((int)(Utils.InterpolateLinear(1f, -1f, time) * 16f), 0, 15);
            AfterIrisOpens = time > 0.5f;
            RisingAtom = Molecule.CreateMonoatomic(pss.processingAtoms[0]);
            if (!AfterIrisOpens)
            {
                // if before iris opened halfway, draw rising atom under
                Editor.RenderMolecule(RisingAtom, RisingOffset, new HexIndex(0, 0), 0f, 1f, time, 1f, false, null);
            }
        }

        //iris, then lip above
        renderer.RenderUpright(Assets.textures.parts.iris_full[IrisFrame], CompositionOutput, Vector2.Zero);
        // renderer.RenderRotating(Assets.textures.parts.animismus.output_above_iris, CompositionOutput, Vector2.Zero);

        // if iris half open, draw rising atom on top
        if (pss.isProcessing && AfterIrisOpens)
        {
            Editor.RenderMolecule(RisingAtom, RisingOffset, new HexIndex(0, 0), 0f, 1f, time, 1f, false, null);
        }
    }

    public static bool OnCyle(Sim sim, Part part, PartSimState pss, GlyphRecipe recipe, bool first)
    {
        SolutionEditorBase seb = sim.solutionEditor;

        if (first) //first half-cycle
        {
            HexIndex holeA = part.GlobalPosFromLocal(CompositionInputA);
            HexIndex holeB = part.GlobalPosFromLocal(CompositionInputB);
            HexIndex iris = part.GlobalPosFromLocal(CompositionOutput);
            if (sim.FindAtom(iris).HasValue())
            { //iris full
                return false;
            }
            if (!sim.FindAtom(holeA).GetOrDefault(out AtomReference inputAtomA) || inputAtomA.inMultiAtomMolecule || inputAtomA.isHeldByArm)
            { // no atom over hole, atom over hole is part of molecule (is bonded), or atom is held
                return false;
            }

            if (!sim.FindAtom(holeB).GetOrDefault(out AtomReference inputAtomB) || inputAtomB.inMultiAtomMolecule || inputAtomB.isHeldByArm)
            { // no atom over hole, atom over hole is part of molecule (is bonded), or atom is held
                return false;
            }

            (Maybe<AtomType> maybeOutput, bool dup) = API.Compose(inputAtomA.atomType, inputAtomB.atomType);

            if (!maybeOutput.HasValue()) //no lookup
            {
                if (!dup)
                {
                    return false;
                } //nop
                SolutionEditorScreen p_ses = (SolutionEditorScreen)sim.solutionEditor;
                p_ses.HandleSimulationError(
                    ((patch_Sim)(object)sim).simDeltaTime,
                    Origami.Origami.Instance.Translate("parts.composition_error"),
                    [HexGrid.standardGrid.ToPixelCoords(part.GlobalPosFromLocal(CompositionInputB))]
                );
                return false;
            }
            else
            {
                if (dup)
                { //transmute B to output's opposite. this is definitionally not Rei, though we include it just in case. the default will be atomtypeA.
                    inputAtomA.molecule.RemoveAtom(inputAtomA.pos);
                    seb.DrawFallingAtom(inputAtomA);
                    inputAtomB.molecule.ReplaceAtom(
                        GlyphLUT.DualLUT.TryGetValue(maybeOutput.GetValue(), out AtomType dual)
                            ? dual
                            : inputAtomA.atomType,
                        inputAtomB.pos);
                    inputAtomB.atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, (TransmutationEffectRenderMode)1, inputAtomB.atomType, Assets.textures.atoms.projection_effect, 30f);

                    sim.SpawnCollider(iris);

                    // mark glyph to render and what to output
                    pss.isProcessing = true;
                    pss.processingAtoms = [maybeOutput.GetValue()];
                    return true;
                }

                // at this point, no rei in output, rei in output.
                inputAtomA.molecule.RemoveAtom(inputAtomA.pos);
                seb.DrawFallingAtom(inputAtomA);
                inputAtomB.molecule.RemoveAtom(inputAtomB.pos);
                seb.DrawFallingAtom(inputAtomB);

                sim.SpawnCollider(iris);

                // mark glyph to render and what to output
                pss.isProcessing = true;
                pss.processingAtoms = [Atoms.rei];
                return true;
            }
        }
        else if (pss.isProcessing)
        {   // add atom to sim on the second half-cycle
            sim.SpawnAtomRelative(pss.processingAtoms[0], part, CompositionOutput);
            return true;
        }
        return false;
    }
}
