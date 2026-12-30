using UnityEngine;
using Pickle.View;

namespace Pickle
{
    /// Độ nặng của hình: tự chỉnh theo máy, hoặc theo lựa chọn trong Cài đặt.
    public partial class Game
    {
        static readonly string[] GfxNames = { "Auto", "High", "Light" }; int gfxOpt; Tuner tuner; UnityEngine.Rendering.VolumeProfile post; Vector2Int gfxSeen;
        void GfxStart() { gfxOpt = Mathf.Clamp(PlayerPrefs.GetInt("gfx", 0), 0, 2); GfxSet(); }
        void GfxSet()
        {
            // mức đã dò được chỉ dùng cho đúng phiên bản đó, bản mới dò lại
            int auto = PlayerPrefs.GetString("gfxFor", "") == Application.version ? Mathf.Clamp(PlayerPrefs.GetInt("gfxTier", 0), 0, Tuner.Low) : Gfx.Guess(); tuner = gfxOpt == 0 ? new Tuner(auto) : null; Gfx.Apply(gfxOpt == 0 ? auto : gfxOpt == 1 ? 0 : 2, post);
        }
        void GfxTick()
        {
            var s = new Vector2Int(Screen.width, Screen.height); if (s != gfxSeen) { gfxSeen = s; Gfx.Apply(Gfx.Now, post); }
            if (tuner == null || screen != "play" || paused || shooting || !Application.isFocused || !tuner.Frame(Time.unscaledDeltaTime)) return;
            Gfx.Apply(tuner.tier, post); PlayerPrefs.SetInt("gfxTier", tuner.tier); PlayerPrefs.SetString("gfxFor", Application.version); PlayerPrefs.Save(); Debug.Log("[GFX] mức " + tuner.tier + " vì " + tuner.last.ToString("0") + " hình/giây");
        }
        bool GfxAct(string a)
        {
            if (a.StartsWith("gfx:")) { tuner = null; Gfx.Apply(a[4] - '0', post); return true; }   // giữ cứng một mức để chụp hình và so sánh
            if (a != "gfx") return false; gfxOpt = (gfxOpt + 1) % 3; PlayerPrefs.SetInt("gfx", gfxOpt); PlayerPrefs.Save(); GfxSet(); hud.RefreshOptions(); return true;
        }
    }
}
