using HarmonyLib;
using System;
using System.Reflection;
using System.Windows;
using YukkuriMovieMaker.Plugin;

#nullable enable
namespace GroupControlApplyEffectsFirst;

public class GroupControlApplyEffectsFirstPlugin : IPlugin
{
    private static bool _initialized;

    static GroupControlApplyEffectsFirstPlugin()
    {
        if (_initialized) return;
        Initialize();
        _initialized = true;
    }

    public string Name => "グループ制御（下）トグル拡張";

    private static void Initialize()
    {
        try
        {
            var harmony = new Harmony("com.yourname.GroupControlApplyEffectsFirst");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            GroupItemContextMenuPatch.Apply(harmony);
            PropertiesEditorPatch.Apply(harmony);
            VideoPlayerPatch.Apply(harmony);    // ← 追加
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"GroupControlApplyEffectsFirst 初期化エラー:\n{ex.Message}\n\n{ex.StackTrace}",
                "GroupControlApplyEffectsFirst Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
