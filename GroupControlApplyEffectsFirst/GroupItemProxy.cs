using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

internal sealed class GroupItemProxy : INotifyPropertyChanged
{
    private readonly GroupItem _source;

    public GroupItemProxy(GroupItem source) { _source = source; }

    [Display(
        GroupName   = "制御対象",
        Name        = "エフェクトを先に適用",
        Description = "グループのエフェクトを子アイテムのエフェクトより先（下）に適用します",
        Order       = 250)]
    [ToggleSlider]
    public bool IsPreApply
    {
        get => GroupItemTable.GetIsPreApply(_source);
        set
        {
            if (GroupItemTable.GetIsPreApply(_source) == value) return;
            GroupItemTable.SetIsPreApply(_source, value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPreApply)));

            // TimelineVideoPlayer.isTimelineChanged = true → 次の 16ms サイクルで再描画
            Application.Current.Dispatcher.BeginInvoke(
                VideoPlayerPatch.SetTimelineChanged);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
