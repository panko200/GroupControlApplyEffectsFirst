using HarmonyLib;
using System;
using System.Reflection;

#nullable enable
namespace GroupControlApplyEffectsFirst;

/// <summary>
/// TimelineVideoPlayer のコンストラクタを Postfix パッチして
/// インスタンスを WeakReference で保持する。
///
/// GroupItemProxy.ForceVideoRefresh() から
/// isTimelineChanged フィールドを true にセットするために使う。
/// </summary>
internal static class VideoPlayerPatch
{
    // ─── TimelineVideoPlayer 関連のキャッシュ ────────────────────────────
    private static readonly Type? _playerType =
        AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
            .FirstOrDefault(t => t.FullName == "YukkuriMovieMaker.Player.TimelineVideoPlayer");

    private static readonly FieldInfo? _isTimelineChangedField =
        _playerType?.GetField("isTimelineChanged",
            BindingFlags.Instance | BindingFlags.NonPublic);

    // 複数ウィンドウ対応のため WeakReference のリストで保持
    private static readonly System.Collections.Concurrent.ConcurrentBag<WeakReference> _instances = new();

    // ─── Harmony への手動登録 ─────────────────────────────────────────────
    internal static void Apply(Harmony harmony)
    {
        if (_playerType == null)
        {
            Log("TimelineVideoPlayer 型が見つかりません。");
            return;
        }
        if (_isTimelineChangedField == null)
        {
            Log("isTimelineChanged フィールドが見つかりません。");
            return;
        }

        // コンストラクタを取得（最初のものをパッチ）
        var ctor = _playerType.GetConstructors(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (ctor.Length == 0) { Log("コンストラクタが見つかりません。"); return; }

        harmony.Patch(ctor[0], postfix: new HarmonyMethod(
            typeof(VideoPlayerPatch), nameof(CtorPostfix)));

        Log("コンストラクタパッチ適用完了。");
    }

    // コンストラクタ完了後にインスタンスを登録
    private static void CtorPostfix(object __instance)
    {
        _instances.Add(new WeakReference(__instance));
        Log($"TimelineVideoPlayer インスタンス登録: {__instance.GetHashCode()}");
    }

    // ─── 外部から呼ぶ再描画トリガー ──────────────────────────────────────
    internal static void SetTimelineChanged()
    {
        if (_isTimelineChangedField == null) return;
        bool set = false;
        foreach (var wr in _instances)
        {
            var instance = wr.Target;
            if (instance == null) continue;
            try
            {
                _isTimelineChangedField.SetValue(instance, true);
                set = true;
                Log($"isTimelineChanged = true をセット: {instance.GetHashCode()}");
            }
            catch { }
        }
        if (!set) Log("有効なインスタンスが見つかりませんでした。");
    }

    private static void Log(string msg)
        => System.Diagnostics.Debug.WriteLine($"[GroupControlApplyEffectsFirst] VideoPlayerPatch: {msg}");
}
