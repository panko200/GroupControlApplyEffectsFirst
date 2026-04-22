using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

#nullable enable
namespace GroupControlApplyEffectsFirst;

[HarmonyPatch]
internal static class EffectedItemSourcePatch
{
    private static MethodBase? TargetMethod()
    {
        try
        {
            var type = AccessTools.TypeByName(
                "YukkuriMovieMaker.Player.Video.EffectedItemSource");
            if (type == null) { Log("型なし"); return null; }
            var method = AccessTools.Method(type, "UpdateEffects");
            if (method == null) { Log("メソッドなし"); return null; }
            return method;
        }
        catch (Exception ex) { Log($"TargetMethod例外: {ex.Message}"); return null; }
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        var tsaepType = AccessTools.TypeByName(
            "YukkuriMovieMaker.Player.Video.TimeSourceAndEffectPair");

        var reorderGeneric = typeof(GroupBottomHelper)
            .GetMethod(nameof(GroupBottomHelper.ReorderAndConcat),
                BindingFlags.Static | BindingFlags.Public);

        if (tsaepType == null || reorderGeneric == null)
        {
            Log("tsaepType or reorderGeneric が null。スキップ。");
            foreach (var c in codes) yield return c;
            yield break;
        }

        MethodInfo? reorderMethod = null;
        try { reorderMethod = reorderGeneric.MakeGenericMethod(tsaepType); }
        catch (Exception ex) { Log($"MakeGenericMethod失敗: {ex.Message}"); }

        if (reorderMethod == null)
        {
            foreach (var c in codes) yield return c;
            yield break;
        }

        bool patched = false;
        for (int i = 0; i < codes.Count; i++)
        {
            var code = codes[i];
            if (!patched &&
                (code.opcode == OpCodes.Call || code.opcode == OpCodes.Callvirt) &&
                code.operand is MethodInfo mi)
            {
                // ① 元の Enumerable.Concat
                // ② Test64 が先にパッチ済みの場合の ReorderAndConcat（どの namespace でも可）
                bool isConcat = mi.Name == "Concat" && mi.DeclaringType == typeof(Enumerable);
                bool isReorderAndConcat = mi.Name == "ReorderAndConcat";

                if (isConcat || isReorderAndConcat)
                {
                    Log($"ターゲット発見 at {i}: {mi.DeclaringType?.FullName}.{mi.Name} → GroupControlApplyEffectsFirst版に差し替え");
                    yield return new CodeInstruction(OpCodes.Call, reorderMethod)
                        .WithLabels(code.labels)
                        .WithBlocks(code.blocks);
                    patched = true;
                    continue;
                }
            }
            yield return code;
        }

        if (!patched)
            Log("ターゲットが見つかりませんでした。パッチ未適用。");
        else
            Log("パッチ適用完了。");
    }

    private static void Log(string msg)
        => System.Diagnostics.Debug.WriteLine($"[GroupControlApplyEffectsFirst] EffectedItemSourcePatch: {msg}");
}