using HarmonyLib;
using System.Reflection;

#nullable enable
namespace GroupControlApplyEffectsFirst;

// 右クリックメニューへの追加は無効化（プロパティパネルのToggleで代替）
// [HarmonyPatch] 属性を外すことで PatchAll() の対象から除外される
internal static class GroupItemContextMenuPatch
{
    internal static void Apply(Harmony harmony) { } // 何もしない
}