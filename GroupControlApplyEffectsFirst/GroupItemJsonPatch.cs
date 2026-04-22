using HarmonyLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Reflection;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// DefaultContractResolver.CreateProperties を Postfix パッチして
/// GroupItem の JSON スキーマに "_isPreApply" フィールドを追加する。
///
/// ─ なぜこの方法か ─────────────────────────────────────────────────────────
/// Newtonsoft.Json は対象クラスの public プロパティを CreateProperties() で
/// 収集し、その結果リストを基に JSON の読み書きを行う。
/// このリストに手動で JsonProperty を追加すれば、実際のプロパティがなくても
/// JSON に任意のフィールドを追加できる。
///
/// YMM4 の保存・読み込みはすべてこの経路を通るため、
/// Timeline の保存処理を直接パッチする必要がない。
/// ──────────────────────────────────────────────────────────────────────────
/// </summary>
[HarmonyPatch]
internal static class GroupItemJsonPatch
{
    // CreateProperties(Type, MemberSerialization) のオーバーロードを対象にする
    private static MethodBase TargetMethod()
        => AccessTools.Method(
            typeof(DefaultContractResolver),
            "CreateProperties",
            new[] { typeof(Type), typeof(MemberSerialization) });

    private static void Postfix(Type type, ref IList<JsonProperty> __result)
    {
        // GroupItem 以外はスルー
        if (type != typeof(GroupItem)) return;

        // 既に注入済みならスキップ（二重適用防止）
        foreach (var p in __result)
            if (p.PropertyName == "_isPreApply") return;

        var injected = new JsonProperty
        {
            PropertyName  = "_isPreApply",          // JSON フィールド名
            PropertyType  = typeof(bool),
            DeclaringType = typeof(GroupItem),
            ValueProvider = new IsPreApplyValueProvider(),
            Readable      = true,
            Writable      = true,
            Required      = Required.Default,       // 古いファイルにフィールドがなくてもOK
            NullValueHandling  = NullValueHandling.Ignore,
            DefaultValueHandling = DefaultValueHandling.Populate,
            DefaultValue  = false,
        };

        __result.Add(injected);
    }
}
