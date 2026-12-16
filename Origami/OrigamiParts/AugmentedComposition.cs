using System;
using Quintessential;
using OrigamiUtil;
using Origami;
// using Tweakaroo;

namespace OrigamiParts;

internal static class AugmentedCompositionGlyph
{

    public static readonly HexIndex AugmentedCompInputA = new(0, 0);
    public static readonly HexIndex AugmentedCompInputB = new(1, 0);
    public static readonly HexIndex AugmentedCompBowl = new(0, 2);
    public static readonly HexIndex AugmentedCompOutput = new(1, 1);
    public static readonly LightDirTextures AugmentedCompBase = AssetLoaderHelper.LoadLightDir("textures/parts/Hi30MC/Origami/aug_comp");
    public static readonly Tip tip = new()
    {
        id = "augmented_composition_glyph",
        name = Origami.Origami.Instance.Translate("tips.augcomp.name"),
        description = Origami.Origami.Instance.Translate("tips.augcomp.desc"),
        fileName = "augmented_composition",
        simulationOffset = HexGrid.standardGrid.ToPixelCoords(new HexIndex(2, 0)),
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

        //render i/o for shadow before base
        renderer.RenderShadowCircle(Parts.io_shadow, AugmentedCompInputA, 0);
        renderer.RenderShadowCircle(Parts.io_shadow, AugmentedCompInputB, 0);
        renderer.RenderRotating(Parts.io_shadow, AugmentedCompOutput, Vector2.Zero);

        //render base
        // renderer.RenderTrackLights(AugmentedCompBase, new(0,0), new(posx, posy), new(rotx, roty), 0);
        renderer.RenderTrackLights(AugmentedCompBase, new(0,0), new(0,    0),    new(41,   49),   0);


        int IrisFrame = 15;
        bool AfterIrisOpens = false;
        Molecule RisingAtom = null;
        Vector2 RisingOffset = uco.pos + HexGrid.standardGrid.ToPixelCoords(AugmentedCompOutput).Rotated(uco.rotation);


        if (pss.isProcessing)
        {
            IrisFrame = Utils.Clamp((int)(Utils.InterpolateLinear(1f, -1f, time) * 16f), 0, 15);
            AfterIrisOpens = time > 0.5f;
            RisingAtom = Molecule.CreateMonoatomic(pss.processingAtoms[0]);
            if (!AfterIrisOpens)
            {
                Editor.RenderMolecule(RisingAtom, RisingOffset, new HexIndex(0, 0), 0f, 1f, time, 1f, false, null);
            }
        }

        renderer.RenderUpright(Assets.textures.parts.iris_full[IrisFrame], AugmentedCompOutput, Vector2.Zero);
        // renderer.RenderRotating(Assets.textures.parts.animismus.output_above_iris, AugmentedCompOutput, Vector2.Zero);

        if (pss.isProcessing && AfterIrisOpens)
        {
            Editor.RenderMolecule(RisingAtom, RisingOffset, new HexIndex(0, 0), 0f, 1f, time, 1f, false, null);
        }
    }

    public static bool OnCyle(Sim sim, Part part, PartSimState pss, GlyphRecipe recipe, bool first)
    {
        SolutionEditorBase seb = sim.solutionEditor;

        if (first)
        {
            HexIndex holeA = part.GlobalPosFromLocal(AugmentedCompInputA);
            HexIndex holeB = part.GlobalPosFromLocal(AugmentedCompInputB);
            HexIndex iris = part.GlobalPosFromLocal(AugmentedCompOutput);
            AtomType bowlAtomType;

            if (sim.FindAtom(iris).HasValue())
            { //iris full
                return false;
            }

            if (!sim.FindAtom(holeA).GetOrDefault(out AtomReference inputAtomA) || inputAtomA.inMultiAtomMolecule || inputAtomA.isHeldByArm)
            {  //invalid holeA
                return false;
            }

            if (!sim.FindAtom(holeB).GetOrDefault(out AtomReference inputAtomB) || inputAtomB.inMultiAtomMolecule || inputAtomB.isHeldByArm)
            { //invalid holeB
                return false;
            }

            bowlAtomType = sim.GetAtomReference(part, AugmentedCompBowl, [], true).GetOrDefault(out AtomReference temp) ? temp.atomType : Atoms.rei; // get bowl atom type, if any.
            if (!GlyphLUT.CayleyTable.TryGetValue(new Tuple<AtomType, AtomType>(inputAtomB.atomType, bowlAtomType), out AtomType temp2))
            {
                return false;
            }

            (Maybe<AtomType> maybeOutput, bool dup) = API.Compose(inputAtomA.atomType, temp2);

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
                    [HexGrid.standardGrid.ToPixelCoords(part.GlobalPosFromLocal(AugmentedCompInputB))]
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
        {
            sim.SpawnAtomRelative(pss.processingAtoms[0], part, AugmentedCompOutput);
            return true;
        }

        return false;
    }
}
