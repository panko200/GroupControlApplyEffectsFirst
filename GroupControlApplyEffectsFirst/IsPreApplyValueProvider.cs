using Newtonsoft.Json.Serialization;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// Newtonsoft.Json が GroupItem を JSON に書き出す・読み込む際に使う
/// カスタム IValueProvider。
///
/// GroupItem の実際のフィールドではなく、GroupItemTable（ConditionalWeakTable）
/// に対して読み書きする。これにより GroupItem のソースを変えずに
/// 仮想的なプロパティを JSON 層に追加できる。
/// </summary>
internal sealed class IsPreApplyValueProvider : IValueProvider
{
    /// <summary>
    /// JSON 読み込み時: パースされた bool 値を GroupItemTable に書き込む
    /// </summary>
    public void SetValue(object target, object? value)
    {
        if (target is GroupItem item && value is bool b)
            GroupItemTable.SetIsPreApply(item, b);
    }

    /// <summary>
    /// JSON 書き出し時: GroupItemTable から bool 値を読み取る
    /// </summary>
    public object? GetValue(object target)
        => target is GroupItem item ? GroupItemTable.GetIsPreApply(item) : (object?)false;
}
