using System.Runtime.CompilerServices;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// GroupItem インスタンスごとの IsPreApply フラグを管理する静的テーブル。
///
/// ConditionalWeakTable はキーの GC を妨げないため、
/// GroupItem が破棄されれば自動的にエントリも消える。
/// </summary>
internal static class GroupItemTable
{
    // bool は値型なので参照型でラップする
    private sealed class BoolBox { public bool Value; }

    private static readonly ConditionalWeakTable<GroupItem, BoolBox> _table = new();

    /// <summary>
    /// 指定インスタンスの IsPreApply フラグを取得する（デフォルト: false）
    /// </summary>
    public static bool GetIsPreApply(GroupItem item)
        => _table.TryGetValue(item, out var box) && box.Value;

    /// <summary>
    /// 指定インスタンスの IsPreApply フラグを設定する
    /// </summary>
    public static void SetIsPreApply(GroupItem item, bool value)
    {
        var box = _table.GetOrCreateValue(item);
        box.Value = value;
    }
}
