using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

internal static class GroupBottomHelper
{
    private const string GroupedDrawingEffectTypeName =
        "YukkuriMovieMaker.Project.Effects.GroupedDrawingEffect";

    private static class PropCache<T>
    {
        public static readonly PropertyInfo? TimeSourceProp =
            typeof(T).GetProperty("TimeSource");
        public static readonly PropertyInfo? EffectItemProp =
            typeof(T).GetProperty("EffectItem");
    }

    public static IEnumerable<T> ReorderAndConcat<T>(
        IEnumerable<T> childEffects,
        IEnumerable<T> parentEffects) where T : class
    {
        try
        {
            var parentList = parentEffects.ToList();

            var timeSourceProp = PropCache<T>.TimeSourceProp;
            if (timeSourceProp == null)
            {
                Log("TimeSourceProp が null");
                return childEffects.Concat(parentList);
            }

            GroupItem? groupItem = null;
            foreach (var p in parentList)
            {
                var ts = timeSourceProp.GetValue(p);
                if (ts is GroupItem gi)
                {
                    groupItem = gi;
                    break;
                }
                // TimeSource が GroupItem でない場合、型名をログ出力
                Log($"TimeSource の型: {ts?.GetType().FullName ?? "null"}");
            }

            if (groupItem == null)
            {
                Log($"GroupItem が見つからない。parentList.Count={parentList.Count}");
                return childEffects.Concat(parentList);
            }

            bool flag = GroupItemTable.GetIsPreApply(groupItem);
            Log($"GroupItem 発見。IsPreApply={flag}, HashCode={groupItem.GetHashCode()}");

            if (!flag)
                return childEffects.Concat(parentList);

            // PreApply モード
            var effectItemProp = PropCache<T>.EffectItemProp;
            if (effectItemProp == null)
                return childEffects.Concat(parentList);

            var groupEffects = parentList
                .Where(p =>
                {
                    var e = effectItemProp.GetValue(p);
                    return e != null && !IsTransformEffect(e);
                }).ToList();

            var transformEffects = parentList
                .Where(p => IsTransformEffect(effectItemProp.GetValue(p)))
                .ToList();

            Log($"並び替え実行: group={groupEffects.Count}, transform={transformEffects.Count}");
            return groupEffects.Concat(childEffects).Concat(transformEffects);
        }
        catch (System.Exception ex)
        {
            Log($"例外: {ex.Message}");
            return childEffects.Concat(parentEffects);
        }
    }

    private static bool IsTransformEffect(object? effect)
        => effect?.GetType().FullName == GroupedDrawingEffectTypeName;

    private static void Log(string msg)
        => System.Diagnostics.Debug.WriteLine($"[GroupControlApplyEffectsFirst] GroupBottomHelper: {msg}");
}