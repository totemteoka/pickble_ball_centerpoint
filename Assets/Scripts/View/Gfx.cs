using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Pickle.View
{
    /// Bốn mức hình: 0 đẹp nhất, 3 nhẹ nhất. Chữ và nút luôn nét vì vẽ riêng.
    public static class Gfx
    {
        public static int Now { get; private set; }
        /// Mức mở đầu theo bộ nhớ của máy Android; máy khác bắt đầu ở mức đẹp nhất.
        public static int Guess() { if (Application.platform != RuntimePlatform.Android) return 0; int m = SystemInfo.systemMemorySize; return m < 3200 ? 2 : m < 4800 ? 1 : 0; }
        public static void Apply(int tier, VolumeProfile post)
        {
            Now = tier; if (Application.isEditor) return; var a = UniversalRenderPipeline.asset; if (!a) return;
            // màn hình quá dày điểm thì vẽ sân ở 1200 điểm là đủ nét
            int side = Mathf.Min(Screen.width, Screen.height); float cap = Application.platform == RuntimePlatform.Android && side > 1200 ? 1200f / side : 1;
            a.renderScale = cap * (tier < 2 ? 1 : tier == 2 ? 0.8f : 0.64f); a.msaaSampleCount = tier == 0 ? 4 : 2; a.mainLightShadowmapResolution = tier == 0 ? 4096 : tier == 3 ? 1024 : 2048; a.shadowCascadeCount = tier == 0 ? 3 : 2; a.shadowDistance = tier == 3 ? 34 : 46;
            foreach (var d in a.rendererDataList) if (d) foreach (var f in d.rendererFeatures) if (f is ScreenSpaceAmbientOcclusion) f.SetActive(tier == 0);
            if (post && post.TryGet(out Bloom b)) b.active = tier < 2;
        }
    }
}
