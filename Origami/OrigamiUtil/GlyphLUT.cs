using System.Collections.Generic;
using System;
using Origami;
using Quintessential;

namespace OrigamiUtil;

public static class GlyphLUT {
    public static Dictionary<Tuple<AtomType, AtomType>, AtomType> CayleyTable = [];
    public static Dictionary<AtomType, AtomType> DualLUT = [];
    public static Dictionary<Tuple<AtomType, AtomType, AtomType>, AtomType> HighRegenerationLUT = [];
    public static Dictionary<Tuple<AtomType, AtomType>, AtomType> LowRegenerationLUT = [];
    public static Dictionary<AtomType, AtomType> TranslationLUT = [];

    public static void GenerateLUTs()
    {
        GenerateCayleyTable();
        GenerateDualLUT();
        GenerateHighRegenerationLUT();
        GenerateLowRegenerationLUT();
        GenerateTranslationLUT();
    }

    public static void GenerateCayleyTable()
    {
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.rei), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.nazum), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.reyja), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.chronos), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.zaryan), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.iaso), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.tano), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.maru), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.homonculum), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.lono), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.lua), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.tao), Atoms.tao);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.rei), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.nazum), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.reyja), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.chronos), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.zaryan), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.iaso), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.tano), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.maru), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.homonculum), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.lono), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.lua), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.tao), Atoms.lua);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.rei), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.nazum), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.reyja), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.chronos), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.zaryan), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.iaso), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.tano), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.maru), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.homonculum), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.lono), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.lua), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.tao), Atoms.lono);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.rei), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.nazum), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.reyja), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.chronos), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.zaryan), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.iaso), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.tano), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.maru), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.homonculum), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.lono), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.lua), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.chronos, Atoms.tao), Atoms.homonculum);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.rei), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.nazum), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.reyja), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.chronos), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.zaryan), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.iaso), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.tano), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.maru), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.homonculum), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.lono), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.lua), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.tao), Atoms.maru);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.rei), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.nazum), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.reyja), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.chronos), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.zaryan), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.iaso), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.tano), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.maru), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.homonculum), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.lono), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.lua), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.tao), Atoms.tano);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.rei), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.nazum), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.reyja), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.chronos), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.zaryan), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.iaso), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.tano), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.maru), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.homonculum), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.lono), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.lua), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.tao), Atoms.iaso);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.rei), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.nazum), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.reyja), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.chronos), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.zaryan), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.iaso), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.tano), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.maru), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.homonculum), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.lono), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.lua), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.tao), Atoms.zaryan);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.rei), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.nazum), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.reyja), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.chronos), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.zaryan), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.iaso), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.tano), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.maru), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.homonculum), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.lono), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.lua), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.homonculum, Atoms.tao), Atoms.chronos);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.rei), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.nazum), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.reyja), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.chronos), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.zaryan), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.iaso), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.tano), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.maru), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.homonculum), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.lono), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.lua), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.tao), Atoms.reyja);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.rei), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.nazum), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.reyja), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.chronos), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.zaryan), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.iaso), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.tano), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.maru), Atoms.rei);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.homonculum), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.lono), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.lua), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.tao), Atoms.nazum);

        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.rei), Atoms.tao);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.nazum), Atoms.iaso);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.reyja), Atoms.maru);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.chronos), Atoms.homonculum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.zaryan), Atoms.lono);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.iaso), Atoms.nazum);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.tano), Atoms.lua);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.maru), Atoms.reyja);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.homonculum), Atoms.chronos);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.lono), Atoms.zaryan);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.lua), Atoms.tano);
        CayleyTable.Add(new Tuple<AtomType, AtomType>(Atoms.tao, Atoms.tao), Atoms.rei);
    }

    public static void GenerateDualLUT() {
        DualLUT.Add(Atoms.rei, Atoms.rei);
        DualLUT.Add(Atoms.nazum, Atoms.reyja);
        DualLUT.Add(Atoms.reyja, Atoms.nazum);
        DualLUT.Add(Atoms.chronos, Atoms.chronos);
        DualLUT.Add(Atoms.zaryan, Atoms.tano);
        DualLUT.Add(Atoms.iaso, Atoms.lono);
        DualLUT.Add(Atoms.tano, Atoms.zaryan);
        DualLUT.Add(Atoms.maru, Atoms.lua);
        DualLUT.Add(Atoms.homonculum, Atoms.homonculum);
        DualLUT.Add(Atoms.lono, Atoms.iaso);
        DualLUT.Add(Atoms.lua, Atoms.maru);
        DualLUT.Add(Atoms.tao, Atoms.tao);
    }

    public static void GenerateHighRegenerationLUT() {
        // chronos, homonculum, tao
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.homonculum, Atoms.tao), Atoms.rei);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.tao, Atoms.homonculum), Atoms.rei);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.chronos, Atoms.tao), Atoms.rei);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.tao, Atoms.chronos), Atoms.rei);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.homonculum, Atoms.chronos), Atoms.rei);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.chronos, Atoms.homonculum), Atoms.rei);

        // rei, homonculum, tao
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.homonculum, Atoms.tao), Atoms.chronos);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.tao, Atoms.homonculum), Atoms.chronos);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.rei, Atoms.tao), Atoms.chronos);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.tao, Atoms.rei), Atoms.chronos);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.homonculum, Atoms.rei), Atoms.chronos);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.rei, Atoms.homonculum), Atoms.chronos);

        // rei, chronos, tao
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.chronos, Atoms.tao), Atoms.homonculum);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.tao, Atoms.chronos), Atoms.homonculum);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.rei, Atoms.tao), Atoms.homonculum);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.tao, Atoms.rei), Atoms.homonculum);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.chronos, Atoms.rei), Atoms.homonculum);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.tao, Atoms.rei, Atoms.chronos), Atoms.homonculum);

        // rei, chronos, homonculum
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.homonculum, Atoms.chronos), Atoms.tao);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.rei, Atoms.chronos, Atoms.homonculum), Atoms.tao);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.rei, Atoms.chronos), Atoms.tao);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.homonculum, Atoms.chronos, Atoms.rei), Atoms.tao);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.homonculum, Atoms.rei), Atoms.tao);
        HighRegenerationLUT.Add(new Tuple<AtomType, AtomType, AtomType>(Atoms.chronos, Atoms.rei, Atoms.homonculum), Atoms.tao);
    }

    public static void GenerateLowRegenerationLUT() {
        // rei, nazum, reyja
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.nazum), Atoms.reyja);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.rei), Atoms.reyja);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.reyja), Atoms.nazum);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.rei), Atoms.nazum);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.reyja, Atoms.nazum), Atoms.rei);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.nazum, Atoms.reyja), Atoms.rei);

        // rei, zaryan, tano
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.zaryan), Atoms.tano);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.rei), Atoms.tano);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.tano), Atoms.zaryan);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.rei), Atoms.zaryan);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.tano, Atoms.zaryan), Atoms.rei);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.zaryan, Atoms.tano), Atoms.rei);

        // rei, iaso, lono
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.iaso), Atoms.lono);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.rei), Atoms.lono);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.lono), Atoms.iaso);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.rei), Atoms.iaso);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.lono, Atoms.iaso), Atoms.rei);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.iaso, Atoms.lono), Atoms.rei);

        // rei, maru, lua
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.maru), Atoms.lua);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.rei), Atoms.lua);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.rei, Atoms.lua), Atoms.maru);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.rei), Atoms.maru);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.lua, Atoms.maru), Atoms.rei);
        LowRegenerationLUT.Add(new Tuple<AtomType, AtomType>(Atoms.maru, Atoms.lua), Atoms.rei);
    }

    public static void GenerateTranslationLUT() {
        if (QuintessentialLoader.IsModPresent("neuvolics"))
        {
            TranslationLUT.Add(ImportManager.NeuvolicsAtoms.GetIridium(), Atoms.reyja);
            TranslationLUT.Add(ImportManager.NeuvolicsAtoms.GetMitrum(), Atoms.nazum);
            TranslationLUT.Add(ImportManager.NeuvolicsAtoms.GetTaceum(), Atoms.lua);
            TranslationLUT.Add(ImportManager.NeuvolicsAtoms.GetAzulum(), Atoms.lono);
            TranslationLUT.Add(ImportManager.NeuvolicsAtoms.GetZephiron(), Atoms.rei);
            TranslationLUT.Add(Atoms.reyja, ImportManager.NeuvolicsAtoms.GetIridium());
            TranslationLUT.Add(Atoms.nazum, ImportManager.NeuvolicsAtoms.GetMitrum());
            TranslationLUT.Add(Atoms.lua, ImportManager.NeuvolicsAtoms.GetTaceum());
            TranslationLUT.Add(Atoms.maru, ImportManager.NeuvolicsAtoms.GetAzulum());
            TranslationLUT.Add(Atoms.rei, ImportManager.NeuvolicsAtoms.GetZephiron());
        }

        if (QuintessentialLoader.IsModPresent("sennmetals")) {
            TranslationLUT.Add(ImportManager.SennmetalsAtoms.GetEitros(), Atoms.tano);
            TranslationLUT.Add(ImportManager.SennmetalsAtoms.GetSordi(), Atoms.zaryan);
            TranslationLUT.Add(ImportManager.SennmetalsAtoms.GetRofor(), Atoms.lono);
            TranslationLUT.Add(ImportManager.SennmetalsAtoms.GetSerket(), Atoms.iaso);
            TranslationLUT.Add(Atoms.tano, ImportManager.SennmetalsAtoms.GetEitros());
            TranslationLUT.Add(Atoms.zaryan, ImportManager.SennmetalsAtoms.GetSordi());
            TranslationLUT.Add(Atoms.lono, ImportManager.SennmetalsAtoms.GetRofor());
            TranslationLUT.Add(Atoms.iaso, ImportManager.SennmetalsAtoms.GetSerket());
        }
    }
}
