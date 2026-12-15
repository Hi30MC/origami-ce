using MonoMod.ModInterop;
using Origami;
using Quintessential;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrigamiUtil;

class API
{
    public static Tuple<Maybe<AtomType>, bool> Compose(AtomType a, AtomType b){
        if (a.Id.namespc != "origami" || b.Id.namespc != "origami")
        {
            return new(MaybeHelper.empty, false); // not in origami mod
        }

        if (a == Atoms.rei || b == Atoms.rei)
        {
            if (a == b)
            {
                return new(MaybeHelper.empty, true); // both rei
            }
            return new(MaybeHelper.empty, false); // one rei
        }

        // 0 rei, in origami
        if (GlyphLUT.CayleyTable.TryGetValue(new(b, a), out AtomType r)) {
            if (r == Atoms.rei)
            {
                return new(r, false); //no need to dup, 1+1=2
            }
            else
            {
                return new(r, true); //need to dup, 1+1=1+1
            }
        }
        return new(null, true); //well shit something went wrong, return same err
    }
}

class ImportManager
{

    public static bool IsModLoaded(string otherModId)
    {
        return Enumerable.Any(QuintessentialLoader.Mods, mod => mod.ModId == otherModId);
    }

    public static void ImportAll()
    {
        ImportNeuvolics();
        ImportSennmetals();
    }

    public static void ImportStickyFixes()
    {
        typeof(StickyFixesAPI).ModInterop();
    }

    public static void ImportNeuvolics()
    {
        typeof(NeuvolicsAtoms).ModInterop();
    }

    public static void ImportSennmetals()
    {
        typeof(SennmetalsAtoms).ModInterop();
    }

    [ModImportName("StickyFixes.API")]
    public static class StickyFixesAPI {
        public static Func<Dictionary<AtomType, string>> GetDisposalErrorLUT;
    }

    [ModImportName("Neuvolics.Atoms")]
    public static class NeuvolicsAtoms
    {
        public static Func<AtomType> GetAzulum;
        public static Func<AtomType> GetTaceum;
        public static Func<AtomType> GetIridium;
        public static Func<AtomType> GetMitrum;
        public static Func<AtomType> GetZephiron;
    }

    [ModImportName("Sennmetals.Atoms")]
    public static class SennmetalsAtoms
    {
        public static Func<AtomType> GetTyphor;
        public static Func<AtomType> GetSordi;
        public static Func<AtomType> GetEitros;
        public static Func<AtomType> GetRofor;
        public static Func<AtomType> GetSerket;
    }
}
