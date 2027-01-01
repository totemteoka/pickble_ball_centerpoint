using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Pickle.EditorTools
{
    /// Cấu hình project và build bằng dòng lệnh (tools/unity.sh).
    public static class Builder
    {
        const string Scene = "Assets/Scenes/Game.unity", Id = "com.nicepeople.pickleball.center.point", Version = "1.2.0"; const int BuildNo = 5;   // mỗi lần nộp lên store phải tăng BuildNo

        [MenuItem("Pickle/Setup project")]
        public static void setup()
        {
            Directory.CreateDirectory("Assets/Settings"); Directory.CreateDirectory("Assets/Scenes");
            const string rp = "Assets/Settings/Renderer.asset", ap = "Assets/Settings/URP.asset";
            var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rp);
            if (!rd)
            {
                rd = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(rd, rp); ResourceReloader.ReloadAllNullIn(rd, "Packages/com.unity.render-pipelines.universal");
                var pd = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset"); rd.postProcessData = pd;
                var ao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>(); ao.name = "SSAO"; AssetDatabase.AddObjectToAsset(ao, rd); rd.rendererFeatures.Add(ao);
                var so = new SerializedObject(ao); void F(string n, float v) { var q = so.FindProperty("m_Settings." + n); if (q != null) q.floatValue = v; else Debug.LogWarning("[BUILD] thiếu " + n); }
                F("Intensity", 1.5f); F("Radius", 0.28f); F("DirectLightingStrength", 0.22f); F("Falloff", 60); so.FindProperty("m_Settings.Downsample").boolValue = true; so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rd); AssetDatabase.SaveAssets();
            }
            var ur = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(ap); if (!ur) { ur = UniversalRenderPipelineAsset.Create(rd); AssetDatabase.CreateAsset(ur, ap); }
            ur.supportsHDR = true; ur.msaaSampleCount = 4; ur.shadowDistance = 46; ur.shadowCascadeCount = 3; ur.cascade3Split = new Vector2(0.38f, 0.62f); ur.mainLightShadowmapResolution = 4096; ur.shadowDepthBias = 0.6f; ur.shadowNormalBias = 0.5f; ur.renderScale = 1; ur.supportsCameraDepthTexture = false; ur.supportsCameraOpaqueTexture = false;
            var us = new SerializedObject(ur); var ss = us.FindProperty("m_SoftShadowsSupported"); if (ss != null) ss.boolValue = true; var sq = us.FindProperty("m_SoftShadowQuality"); if (sq != null) sq.intValue = 3; us.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(ur);
            GraphicsSettings.defaultRenderPipeline = ur; int q0 = QualitySettings.GetQualityLevel(); for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = ur; } QualitySettings.SetQualityLevel(q0, false);
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cam.tag = "MainCamera"; new GameObject("Game", typeof(Game)); EditorSceneManager.SaveScene(sc, Scene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
            PlayerSettings.companyName = "Hong Hoa"; PlayerSettings.productName = "Pickleball Center Point"; PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.bundleVersion = "0.1.0";
            foreach (var t in new[] { NamedBuildTarget.iOS, NamedBuildTarget.Android, NamedBuildTarget.Standalone }) PlayerSettings.SetApplicationIdentifier(t, Id);
            Orientation(); PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP); PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 960; PlayerSettings.runInBackground = true;
            var ps = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); var ih = ps.FindProperty("activeInputHandler"); if (ih != null) ih.intValue = 0; ps.ApplyModifiedPropertiesWithoutUndo();
            Textures(); AssetDatabase.SaveAssets(); Debug.Log("[BUILD] setup ok");
        }

        static void Orientation()
        {
            var o = GameConfig.Orientation; PlayerSettings.defaultInterfaceOrientation = o == ScreenMode.Portrait ? UIOrientation.Portrait : UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToPortrait = o != ScreenMode.Landscape;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = o != ScreenMode.Portrait;
        }

        static void Textures()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g); var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (!ti) continue; bool ui = p.Contains("/UI/"), data = p.EndsWith("noise.png") || p.EndsWith("waves.png") || p.EndsWith("court_text.png");
                ti.textureType = TextureImporterType.Default; ti.sRGBTexture = !data; ti.mipmapEnabled = true; ti.alphaIsTransparency = ui; ti.anisoLevel = ui ? 1 : 8; ti.wrapMode = data && !p.EndsWith("court_text.png") || p.EndsWith("ball.png") && !ui ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.npotScale = TextureImporterNPOTScale.None; ti.textureCompression = ui || data ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ; ti.SaveAndReimport();
            }
        }

        /// Vào Play mode không cần cửa sổ, Game tự chụp rồi thoát (cần -shots <thư mục>).
        public static void shots() { EditorSceneManager.OpenScene(Scene); EditorApplication.EnterPlaymode(); }

        public static void win() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/PickleBeach.exe");
        public static void ios() => Build(BuildTarget.iOS, "Builds/iOS");
        /// Bản cài thử dùng quảng cáo thử của Google; chỉ bản AAB mới mang mã thật.
        public static void android() { adTest = true; EditorUserBuildSettings.buildAppBundle = false; Build(BuildTarget.Android, "Builds/Android/PickleBeach.apk"); }
        static bool adTest;
        static string[] Defines(BuildTarget t)
        {
            bool phone = t == BuildTarget.Android || t == BuildTarget.iOS; var l = new System.Collections.Generic.List<string>(); bool On(string n) => (E(n) ?? (phone ? "1" : "")) == "1"; if (On("PACKS")) l.Add("PICKLE_PACKS"); if (On("ADS")) l.Add("PICKLE_ADS"); if ((!phone || E("SHOPTEST") == "1") && E("POPS") == "1") l.Add("PICKLE_POPS"); if (adTest) l.Add("PICKLE_ADS_TEST"); if (adTest && E("SHOPTEST") == "1") l.Add("PICKLE_SHOP_TEST"); return l.ToArray();
        }
        static string E(string n) => System.Environment.GetEnvironmentVariable(n);
        /// Bản nộp Google Play. PICKLE_ID, PICKLE_BUILDNO, PICKLE_VERSION: đóng riêng cho một mã app khác (cập nhật app đã có trên Play), không đổi cấu hình gốc. Khoá ký lấy từ biến môi trường PICKLE_KEYSTORE, PICKLE_KEYALIAS, PICKLE_KEYPASS; thiếu thì ký tạm bằng khoá thử, chỉ để kiểm tra.
        public static void aab()
        {
            bool signed = !string.IsNullOrEmpty(E("PICKLE_KEYSTORE")); PlayerSettings.Android.useCustomKeystore = signed;
            if (signed) { PlayerSettings.Android.keystoreName = E("PICKLE_KEYSTORE"); PlayerSettings.Android.keyaliasPass = E("PICKLE_KEYPASS"); PlayerSettings.Android.keystorePass = E("PICKLE_STOREPASS") ?? E("PICKLE_KEYPASS"); PlayerSettings.Android.keyaliasName = E("PICKLE_KEYALIAS") ?? "upload"; }
            Debug.Log("[BUILD] khoá ký " + (signed ? "thật" : "THỬ, chưa nộp được")); EditorUserBuildSettings.buildAppBundle = true; Build(BuildTarget.Android, string.IsNullOrEmpty(E("PICKLE_ID")) ? "Builds/Android/PickbleBallCenterPoint.aab" : "Builds/Android/" + E("PICKLE_ID") + ".aab"); EditorUserBuildSettings.buildAppBundle = false; PlayerSettings.Android.useCustomKeystore = false;
        }
        /// Bản web chạy thử: không nén để máy chủ tĩnh nào cũng mở được.
        public static void webgl()
        {
            PlayerSettings.WebGL.template = "PROJECT:Full"; PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.nameFilesAsHashes = false;
            // tải nhanh: mã gọn thay vì nhanh nhất, bỏ phần Unity không dùng
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High); PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
            UnityEditor.WebGL.UserBuildSettings.codeOptimization = UnityEditor.WebGL.WasmCodeOptimization.DiskSize;
            Build(BuildTarget.WebGL, "Builds/WebGL");
            // gắn dấu phiên bản để trình duyệt không dùng lại file cũ sau mỗi lần cập nhật
            var page = "Builds/WebGL/index.html"; var html = System.IO.File.ReadAllText(page); var stamp = System.DateTime.UtcNow.ToString("yyMMddHHmmss");
            System.IO.File.WriteAllText(page, System.Text.RegularExpressions.Regex.Replace(html, @"(Build/WebGL\.[a-z.]+|logo\.png|icon\.png)(?=['""])", "$1?v=" + stamp));
        }
        /// Logo riêng thay logo Unity. Bản web đã có logo ở trang tải nên không cần thêm màn hình mở đầu.
        static void Brand(bool web)
        {
            Texture2D Tex(string n, bool sprite)
            {
                var p = "Assets/Brand/" + n + ".png"; var ti = (TextureImporter)AssetImporter.GetAtPath(p); var want = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
                if (ti.textureType != want || ti.textureCompression != TextureImporterCompression.Uncompressed || ti.mipmapEnabled) { ti.textureType = want; if (sprite) ti.spriteImportMode = SpriteImportMode.Single; ti.mipmapEnabled = false; ti.alphaIsTransparency = true; ti.npotScale = TextureImporterNPOTScale.None; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport(); }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            Tex("logo", true); var icon = Tex("icon", false); var bg = Tex("icon_bg", false); var fg = Tex("icon_fg", false);
            PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.show = !web; PlayerSettings.SplashScreen.backgroundColor = new Color32(13, 42, 69, 255); PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
            PlayerSettings.SplashScreen.logos = web ? new PlayerSettings.SplashScreenLogo[0] : new[] { PlayerSettings.SplashScreenLogo.Create(2f, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Brand/logo.png")) };
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var set = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind); foreach (var i in set) if (i.maxLayerCount >= 2) i.SetTextures(bg, fg); else i.SetTexture(icon);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, set);
            }
        }

        /// Gắn thư viện quảng cáo vào project Xcode (Swift Package, Xcode tự tải khi mở) và các mục Info.plist mà AdMob bắt buộc.
        static void AdMob(string path)
        {
            var pp = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path); var x = new UnityEditor.iOS.Xcode.PBXProject(); x.ReadFromFile(pp); var fw = x.GetUnityFrameworkTargetGuid();
            x.AddRemotePackageFrameworkToProject(fw, "GoogleMobileAds", x.AddRemotePackageReferenceAtVersionUpToNextMajor("https://github.com/googleads/swift-package-manager-google-mobile-ads.git", "13.13.0"), false);
            x.AddRemotePackageFrameworkToProject(fw, "GoogleUserMessagingPlatform", x.AddRemotePackageReferenceAtVersionUpToNextMajor("https://github.com/googleads/swift-package-manager-google-user-messaging-platform.git", "3.1.0"), false);
            x.AddRemotePackageFrameworkToProject(fw, "FirebaseMessaging", x.AddRemotePackageReferenceAtVersionUpToNextMajor("https://github.com/firebase/firebase-ios-sdk.git", "12.19.3"), false);
            const string conf = "GoogleService-Info.plist"; if (File.Exists("firebase/" + conf)) { File.Copy("firebase/" + conf, path + "/" + conf, true); x.AddFileToBuild(x.GetUnityMainTargetGuid(), x.AddFile(conf, conf)); } else Debug.LogWarning("[BUILD] thiếu firebase/" + conf + ": bản này không có thông báo đẩy");
            x.AddBuildProperty(fw, "OTHER_LDFLAGS", "-ObjC"); x.WriteToFile(pp);
            var cap = new UnityEditor.iOS.Xcode.ProjectCapabilityManager(pp, "pickle.entitlements", null, x.GetUnityMainTargetGuid()); cap.AddPushNotifications(true); cap.WriteToFile();
            var ip = path + "/Info.plist"; var d = new UnityEditor.iOS.Xcode.PlistDocument(); d.ReadFromFile(ip); d.root.SetBoolean("FirebaseMessagingAutoInitEnabled", false); d.root.SetString("GADApplicationIdentifier", "ca-app-pub-1336792636417695~4967449589"); d.root.SetString("NSUserTrackingUsageDescription", "This lets us show ads that are more relevant to you and keeps the game free.");
            var l = d.root.CreateArray("SKAdNetworkItems"); foreach (var id in File.ReadAllLines("Assets/Editor/skadnetwork.txt")) if (id.Trim() != "") l.AddDict().SetString("SKAdNetworkIdentifier", id.Trim()); d.WriteToFile(ip);
        }

        static void Build(BuildTarget t, string path)
        {
            PlayerSettings.productName = "Pickleball Center Point"; Brand(t == BuildTarget.WebGL); Orientation(); PlayerSettings.bundleVersion = Version; PlayerSettings.Android.bundleVersionCode = BuildNo; PlayerSettings.iOS.buildNumber = BuildNo.ToString(); PlayerSettings.iOS.appleEnableAutomaticSigning = true; PlayerSettings.iOS.requiresFullScreen = true; PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad; PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36; bool other = t == BuildTarget.Android && !string.IsNullOrEmpty(E("PICKLE_ID"));
            if (other) { PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, E("PICKLE_ID")); if (int.TryParse(E("PICKLE_BUILDNO"), out int no)) PlayerSettings.Android.bundleVersionCode = no; if (!string.IsNullOrEmpty(E("PICKLE_VERSION"))) PlayerSettings.bundleVersion = E("PICKLE_VERSION"); Debug.Log("[BUILD] mã app " + E("PICKLE_ID") + ", versionCode " + PlayerSettings.Android.bundleVersionCode + ", phiên bản " + PlayerSettings.bundleVersion); }
            AssetDatabase.SaveAssets();
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, target = t, locationPathName = path, extraScriptingDefines = Defines(t) }); Debug.Log($"[BUILD] {t} {r.summary.result} {r.summary.totalSize / 1048576}MB lỗi={r.summary.totalErrors} {r.summary.totalTime.TotalSeconds:0}s");
            if (other) { PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, Id); PlayerSettings.Android.bundleVersionCode = BuildNo; PlayerSettings.bundleVersion = Version; AssetDatabase.SaveAssets(); }
            if (t == BuildTarget.Android) { PlayerSettings.Android.useCustomKeystore = false; PlayerSettings.Android.keystoreName = PlayerSettings.Android.keyaliasName = ""; AssetDatabase.SaveAssets(); }   // không để lại đường dẫn khoá trong cấu hình
            if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
            if (t == BuildTarget.iOS) AdMob(path);
            if (t == BuildTarget.iOS) { var pl = path + "/Info.plist"; var x = File.ReadAllText(pl); if (!x.Contains("ITSAppUsesNonExemptEncryption")) File.WriteAllText(pl, x.Insert(x.IndexOf("<dict>") + 6, "\n    <key>ITSAppUsesNonExemptEncryption</key>\n    <false/>")); x = File.ReadAllText(pl); if (!x.Contains("NSPhotoLibraryAddUsageDescription")) File.WriteAllText(pl, x.Insert(x.IndexOf("<dict>") + 6, "\n    <key>NSPhotoLibraryAddUsageDescription</key>\n    <string>Save your match picture to Photos.</string>")); x = File.ReadAllText(pl); x = System.Text.RegularExpressions.Regex.Replace(x, @"\s*<key>CFBundleLocalizations</key>\s*<array>.*?</array>", "", System.Text.RegularExpressions.RegexOptions.Singleline); File.WriteAllText(pl, x.Insert(x.IndexOf("<dict>") + 6, "\n    <key>CFBundleLocalizations</key>\n    <array>" + "<string>" + string.Join("</string><string>", "en", "vi", "es", "pt-BR", "fr", "de", "ja", "ko", "id") + "</string>" + "</array>")); }
        }
    }
}
