using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Project.Items;

#nullable enable
namespace GroupControlApplyEffectsFirst;

internal static class PropertiesEditorPatch
{
    private static readonly Type _editorType = typeof(PropertiesEditor);

    private static readonly FieldInfo? _currentTargetsField =
        _editorType.GetField("currentTargets",
            BindingFlags.Instance | BindingFlags.NonPublic);

    // GetEditableProperties(item, target, parentGroup, parentOrder, parentPath, propertiesCache)
    // propertiesCache はデフォルト null なので null を渡せばよい
    private static readonly MethodInfo? _getEditablePropertiesMethod =
        _editorType.GetMethod("GetEditableProperties",
            BindingFlags.Static | BindingFlags.NonPublic);

    private static readonly MethodInfo? _attachMethod =
        typeof(PropertiesEditor.EditorCache).GetMethod("Attach",
            BindingFlags.Instance | BindingFlags.Public);

    internal static void Apply(Harmony harmony)
    {
        var target = AccessTools.Method(_editorType, "RefreshControls");
        if (target == null)
        {
            Log("RefreshControls が見つかりません。スキップします。");
            return;
        }

        if (_currentTargetsField == null || _getEditablePropertiesMethod == null
            || _attachMethod == null)
        {
            Log("必要なメンバが見つかりません。スキップします。");
            return;
        }

        harmony.Patch(target, postfix: new HarmonyMethod(
            typeof(PropertiesEditorPatch), nameof(Postfix)));

        Log("パッチ適用完了。");
    }

    private static void Postfix(PropertiesEditor __instance)
    {
        try
        {
            var targets = _currentTargetsField!.GetValue(__instance) as object[];
            var groupItem = targets?.OfType<GroupItem>().FirstOrDefault();
            if (groupItem == null) return;

            const string injectedTag = "GroupControlApplyEffectsFirst_IsPreApply_Injected";
            if (__instance.Groups.Any(g =>
                    g.Items.Any(pair => pair.EditorCache.Control.Tag as string == injectedTag)))
                return;

            var proxy = new GroupItemProxy(groupItem);

            // propertiesCache に null を渡す（デフォルト引数）
            var editableProperties = (IEnumerable<PropertiesEditor.EditableProperty>)
                _getEditablePropertiesMethod!.Invoke(null,
                    new object?[] { proxy, proxy, null, 0, null, null })!;

            var propList = editableProperties.ToList();
            if (propList.Count == 0) return;

            // 「制御対象」グループを探す
            var targetGroup = __instance.Groups
                .FirstOrDefault(g => g.Name == "制御対象"
                                  || g.Name.Contains("制御対象"));

            if (targetGroup == null)
            {
                targetGroup = new PropertiesEditor.EditorGroup { Name = "制御対象" };
                __instance.Groups.Add(targetGroup);
            }

            foreach (var editableProp in propList)
            {
                var attr = editableProp.PropertyEditorAttribute;
                if (attr == null) continue;

                var cache = new PropertiesEditor.EditorCache(attr);
                cache.Control.Tag = injectedTag;

                _attachMethod!.Invoke(cache,
                    new object[] { (IEnumerable<PropertiesEditor.EditableProperty>)
                        new[] { editableProp } });

                targetGroup.Items.Add(
                    new PropertiesEditor.EditablePropertyAndEditorCachePair(editableProp, cache));
            }
        }
        catch (Exception ex)
        {
            Log($"Postfix エラー: {ex}");
        }
    }

    private static void Log(string msg)
        => System.Diagnostics.Debug.WriteLine($"[GroupControlApplyEffectsFirst] PropertiesEditorPatch: {msg}");
}