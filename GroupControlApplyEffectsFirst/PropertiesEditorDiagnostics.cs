using System;
using System.Linq;
using System.Reflection;
using YukkuriMovieMaker.Controls;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// PropertiesEditorPatch の初期化に失敗した原因を特定するための診断クラス。
/// GroupControlApplyEffectsFirstPlugin.Initialize() の先頭で Diagnose() を呼ぶ。
/// 結果は Debug.WriteLine → Visual Studio の出力ウィンドウ、
/// またはメッセージボックスで確認できる。
/// </summary>
internal static class PropertiesEditorDiagnostics
{
    internal static void Diagnose()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== PropertiesEditorPatch 診断 ===");

        var editorType = typeof(PropertiesEditor);
        sb.AppendLine($"PropertiesEditor 型: {editorType.FullName}");
        sb.AppendLine($"  Assembly: {editorType.Assembly.FullName}");

        // 1. currentTargets フィールド
        var f = editorType.GetField("currentTargets",
            BindingFlags.Instance | BindingFlags.NonPublic);
        sb.AppendLine($"currentTargets field: {(f == null ? "NULL" : "OK")}");

        // 2. GetEditableProperties メソッド
        var m = editorType.GetMethod("GetEditableProperties",
            BindingFlags.Static | BindingFlags.NonPublic);
        sb.AppendLine($"GetEditableProperties method: {(m == null ? "NULL" : "OK")}");
        if (m == null)
        {
            // 全 private static メソッドを列挙して候補を探す
            var candidates = editorType
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                .Select(x => x.Name)
                .ToArray();
            sb.AppendLine($"  PrivateStatic methods: [{string.Join(", ", candidates)}]");
        }

        // 3. PropertiesCache 型（複数の名前空間候補を試す）
        string[] cacheNames =
        {
            "YukkuriMovieMaker.Controls.PropertiesCache",
            "YukkuriMovieMaker.ItemEditor.PropertiesCache",
            "YukkuriMovieMaker.Controls.PropertiesEditor+PropertiesCache",
        };
        foreach (var name in cacheNames)
        {
            // PropertiesEditor と同じ Assembly 内で探す
            var t = editorType.Assembly.GetType(name);
            sb.AppendLine($"PropertiesCache [{name}]: {(t == null ? "NULL" : "OK → " + t.FullName)}");
        }
        // ネストクラスとして探す
        var nested = editorType.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public)
            .FirstOrDefault(x => x.Name == "PropertiesCache" || x.Name.Contains("PropertiesCache"));
        sb.AppendLine($"PropertiesCache (nested): {(nested == null ? "NULL" : "OK → " + nested.FullName)}");

        // 4. EditorCache.Attach
        var a = typeof(PropertiesEditor.EditorCache).GetMethod("Attach",
            BindingFlags.Instance | BindingFlags.Public);
        sb.AppendLine($"EditorCache.Attach: {(a == null ? "NULL" : "OK")}");

        string result = sb.ToString();
        System.Diagnostics.Debug.WriteLine(result);

        // YMM4 起動直後に確認できるよう MessageBox にも出す
        System.Windows.MessageBox.Show(result, "GroupControlApplyEffectsFirst 診断",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);
    }
}
