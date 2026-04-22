using HarmonyLib;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// BaseItem.GetClone() を Postfix パッチして、
/// クローン先の GroupItem にも IsPreApply フラグをコピーする。
///
/// GetClone() は JSON シリアライズ経由でクローンを作るため、
/// GroupItemJsonPatch が適用済みであれば自動的にフラグが引き継がれる。
/// このパッチは JSON パッチが何らかの理由で効かない場合のフォールバック。
///
/// また BaseItem.Split() は内部で GetClone() を2回呼ぶため、
/// 分割時のフラグ引き継ぎもこれで自動的にカバーされる。
/// </summary>
[HarmonyPatch(typeof(BaseItem), nameof(BaseItem.GetClone))]
internal static class GroupItemClonePatch
{
    private static void Postfix(BaseItem __instance, ref IItem __result)
    {
        // GroupItem でなければスキップ
        if (__instance is not GroupItem src) return;
        if (__result is not GroupItem dst) return;

        // JSON パッチが正常に動いていれば既にコピー済みのはずだが、
        // 念のためここでも明示的にコピーする
        GroupItemTable.SetIsPreApply(dst, GroupItemTable.GetIsPreApply(src));
    }
}
