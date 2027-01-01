using UnityEngine;
using UnityEngine.Rendering.Universal;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Hành trình, tập luyện, nhiệm vụ ngày và cửa hàng.
    public partial class Game
    {
        Progress prog; int stage = -1, drill = -1, youAre, mateOf; string teamFor = "cup"; Transform goal; Material goalM; RenderTexture fitting;
        static int Today => (int)(System.DateTime.Now.Date - new System.DateTime(2020, 1, 1)).TotalDays;
        void Keep() { PlayerPrefs.SetString("progress", prog.Pack()); PlayerPrefs.Save(); }
        /// Huấn luyện viên là người không ở trong đội của bạn.
        int Coach(int skip = 0) { for (int i = 0; ; i++) if (i != youAre && i != mateOf && skip-- == 0) return i; }

        /// Các nút của phần mở rộng; trả về true nếu đã xử lý.
#if UNITY_WEBGL || UNITY_EDITOR
        /// Trang web gọi để nạp dữ liệu mẫu khi chụp ảnh giới thiệu (tools/store_shots.mjs).
        [UnityEngine.Scripting.Preserve] void Demo(string pack) { prog = Progress.Unpack(pack); GameConfig.Mine = prog.me; faces[0].Release(); prog.Today(Today); tips = 63; Go("menu"); }
        /// Xem trước một ngày khác trong năm, để soi đồ trang trí từng dịp lễ.
        [UnityEngine.Scripting.Preserve] void When(string day) { when = System.DateTime.Parse(day, System.Globalization.CultureInfo.InvariantCulture); Go("menu"); }
        /// Kết thúc trận ngay với tỉ số cho trước, để chụp màn kết quả.
        [UnityEngine.Scripting.Preserve] void Over(string score) { var v = score.Split('-'); sim.rules.score[0] = int.Parse(v[0]); sim.rules.score[1] = int.Parse(v[1]); sim.phase = Phase.MatchOver; Finish(sim.rules.score[0] > sim.rules.score[1]); }
#endif
        bool Extra(string a)
        {
            if (a.StartsWith("medal:")) { if (prog.TakeMedal(int.Parse(a.Substring(6))) > 0) { sfx.Chime(); Keep(); hud.ShowMedals(prog); } return true; }
            if (a.StartsWith("lang:")) { Lang.Set(a.Substring(5)); PlayerPrefs.SetString("language", Lang.code); PlayerPrefs.Save(); world.Speak(Lang.code == "vi"); Records(); hud.RefreshOptions(); return true; }
            if (CoachAct(a) || ProAct(a) || ClubAct(a)) return true;
            switch (a)
            {
                case "career": case "careernext":
                    bool next = a == "careernext"; int at = stage >= 0 ? stage + (next ? 1 : 0) : prog.Unlocked; if (screen != "career") Lobby(); hud.stageAt = Mathf.Min(at, Career.Count - 1); hud.ShowCareer(prog, youAre, mateOf); Go("career"); return true;
                case "careerplay": watch = inCup = false; drill = -1; stage = hud.stageAt; cast = Career.Get(stage, youAre, mateOf).cast; NewMatch(false); Go("play"); return true;
                case "careerteam": teamFor = "career"; stage = -1; Faces(); hud.BeginPick(2); Go("pick"); return true;
                case "practice": hud.ShowPractice(prog); Go("practice"); return true;
                case "drill0": case "drill1": watch = inCup = false; stage = -1; drill = a[5] - '0'; NewMatch(false); Go("play"); return true;
                case "tasks": prog.Today(Today); hud.ShowTasks(prog, Today); Go("tasks"); return true;
                case "gift": if (prog.TakeGift(Today) > 0) Paid(); return true;
                case "claim0": case "claim1": case "claim2": if (prog.Claim(a[5] - '0') > 0) { hud.Toast(TaskExp()); Paid(); LevelNews(); } return true;
                case "shop": hud.ShowShop(prog); Go("shop"); return true;
                case "buy": if (prog.Buy(hud.Chosen)) { prog.wear[(int)hud.Chosen.kind] = -1; sfx.Chime(); } if (prog.Use(hud.Chosen)) { Keep(); GearNews(); } hud.ShowShop(prog); return true;
                case "medals": hud.ShowMedals(prog); Go("medals"); return true;
                case "help": Go("help"); return true;
                case "feedback": Application.OpenURL(GameConfig.FeedbackUrl); return true;
                case "privacy": Application.OpenURL(GameConfig.PrivacyUrl); return true;
                case "settings": Go("settings"); return true;
            }
            return false;
        }
        void Paid() { sfx.Chime(); Keep(); hud.ShowTasks(prog, Today); }
        /// Về sảnh: trận máy tự đấu phía sau, giữ lại chặng đang chơi để bảng hành trình mở đúng chỗ.
        void Lobby() { int s = stage; stage = drill = -1; watch = inCup = false; NewMatch(true); stage = s; }

        void FinishDrill()
        {
            int n = sim.drillScore, pay = Mathf.Min(40, n / 3); bool fresh = n > prog.best[drill]; if (fresh) { prog.best[drill] = n; Confetti.Burst(transform, 7); } prog.coins += pay; prog.Track(Task.Drill, n); Keep();
            hud.Result(true, 0, 0, 0, 0, 0, 0, 0); hud.DrillResult(n, prog.best[drill], fresh); hud.Prize("+" + pay + " " + Lang.T("coins") + DrillExp(Mathf.Min(3, n / 30))); StartCoroutine(ResultSoon());
        }

        HumanRig fitRig; Camera fitCam; Wear fitKind; float fitT; const int FitLayer = 31;
        /// Nhân vật của bạn mặc thử món đang chọn, đứng xoay nhẹ và làm mẫu điệu ăn mừng.
        Texture TryOn(Item it) { var w = (int[])prog.wear.Clone(); w[(int)it.kind] = it.id; return Model(youAre, w, it.kind, it.id); }
        Texture Model(int who, int[] w, Wear kind, int id)
        {
            EndFit(); var look = Wardrobe.Own(who, out int face, out int edge); look = Wardrobe.Wearing(who, look, w, ref face, ref edge);
            fitKind = kind; fitT = 0; fitCam = new GameObject("FitCam").AddComponent<Camera>(); fitCam.enabled = false; fitCam.clearFlags = CameraClearFlags.SolidColor; fitCam.backgroundColor = new Color(0.10f, 0.42f, 0.86f); fitCam.nearClipPlane = 0.2f; fitCam.farClipPlane = 9; fitCam.cullingMask = 1 << FitLayer; var d = fitCam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.renderShadows = false;
            var r = fitRig = HumanRig.Create("fit", look, null, face, edge); r.show = true; r.pos = FitAt; r.yaw = 160; r.mood = kind == Wear.Outfit || kind == Wear.Extra || kind == Wear.Hat ? Mood.Idle : Mood.Ready; r.gesture = r.mood == Mood.Idle ? 0 : HumanRig.Cheers + id; r.lookAt = new Vector3(FitAt.x + 0.3f, 1.55f, FitAt.y - 6); r.Teleport(); for (int i = 0; i < 40; i++) r.Tick(1 / 30f); foreach (var t in r.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = FitLayer;
            if (!fitting || !fitting.IsCreated()) fitting = new RenderTexture(512, 744, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; fitCam.targetTexture = fitting; FitPose(0, true); fitCam.Render(); return fitting;
        }
        static readonly Vector2 FitAt = new Vector2(0, -420);
        void EndFit()
        {
            if (fitCam) { fitCam.targetTexture = null; Destroy(fitCam.gameObject); fitCam = null; } if (!fitRig) return;
            foreach (var m in fitRig.GetComponentsInChildren<SkinnedMeshRenderer>(true)) Destroy(m.sharedMesh); foreach (var m in fitRig.GetComponentsInChildren<MeshFilter>(true)) Destroy(m.sharedMesh); fitRig.gameObject.SetActive(false); Destroy(fitRig.gameObject); fitRig = null;
        }
        void FitPose(float dt, bool snap = false)
        {
            var r = fitRig; fitT += dt; float H = r.transform.localScale.x, sway = Mathf.Sin(fitT * 0.8f); bool feet = fitKind == Wear.Shoes, bat = fitKind == Wear.Paddle, head = fitKind == Wear.Hat, move = fitKind == Wear.Move;
            r.mood = move && fitT > 0.4f && fitT % 4.4f > 0.4f ? Mood.Happy : !bat && !move && !feet ? Mood.Idle : Mood.Ready; if (r.mood == Mood.Idle) r.gesture = 0; r.yaw = move ? 170 : 162 + sway * (feet ? 34 : 24); r.lookAt = new Vector3(FitAt.x + 0.3f, 1.55f * H, FitAt.y - 6);
            var at = new Vector3(FitAt.x, (feet ? 0.16f : head ? 1.60f : bat ? 1.06f : 0.86f) * H, FitAt.y); if (bat && r.paddle) at = Vector3.Lerp(at, r.paddle.TransformPoint(new Vector3(0, -0.18f, 0)), 0.8f);
            fitCam.fieldOfView = feet ? 16 : head ? 13 : bat ? 14 : move ? 36 : 30; float tilt = feet ? 20 : 2; var q = Quaternion.Euler(tilt, 0, 0); fitCam.transform.SetPositionAndRotation(at + Vector3.up * (feet || head || bat ? 0 : 0.06f) - q * Vector3.forward * 4.1f, q);
        }
        /// Mỗi khung hình vẽ lại người mẫu khi trang cửa hàng đang mở.
        void FitTick() { if (!fitRig) return; if (screen != "shop" && screen != "fest" && screen != "me") { EndFit(); return; } FitPose(Time.unscaledDeltaTime); fitCam.enabled = true; }
    }
}
