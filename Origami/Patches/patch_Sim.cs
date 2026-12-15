using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;
using Quintessential;
using System;

#pragma warning disable IDE1006
#pragma warning disable IDE0051

class patch_Sim
{
    [MonoModPublic]
    [MonoModIgnore]
    public float simDeltaTime;
}

#pragma warning restore IDE1006
#pragma warning restore IDE0051
