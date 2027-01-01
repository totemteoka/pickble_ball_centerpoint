using UnityEngine;
using Pickle.View;

namespace Pickle
{
    /// Nhân vật của bạn đứng đón ở màn chính: ngắm máy quay, thỉnh thoảng làm điệu, chạm vào thì ăn mừng. Trận nền vẫn đánh trong sân phía sau.
    public partial class Game
    {
        HumanRig hero; float heroT, heroCheer, heroNext; static Vector2 HeroAt = new Vector2(5.0f, -5.0f); static float heroTurn = -51;   // ngoài biên, đối diện ghế trọng tài: trận nền chạy phía sau mà không lẫn với bạn
        void HeroOn()
        {
            HeroOff(); var look = Wardrobe.Own(youAre, out int face, out int edge); look = Wardrobe.Wearing(youAre, look, prog.wear, ref face, ref edge); if (air.sky == Sky.Snow) look = Wardrobe.Warm(look, fest.kind);
            hero = HumanRig.Create("hero", look, transform, face, edge); hero.show = true; hero.pos = HeroAt; hero.yaw = 180; hero.mood = Mood.Idle; hero.lookAt = new Vector3(0, 1.5f, -14); hero.Teleport(); heroT = heroCheer = 0; heroNext = 3.5f;
            hud.heroTap = () => { if (!hero) return; heroCheer = 2.8f; heroNext = heroT + 9; hero.mood = Mood.Idle; hero.gesture = Random.Range(0, 3); sfx.Chime(); };
        }
        void HeroOff()
        {
            if (!hero) return; foreach (var m in hero.GetComponentsInChildren<SkinnedMeshRenderer>(true)) Destroy(m.sharedMesh); foreach (var m in hero.GetComponentsInChildren<MeshFilter>(true)) Destroy(m.sharedMesh); hero.gameObject.SetActive(false); Destroy(hero.gameObject); hero = null;
        }
        /// Máy quay ngang tầm người, xoay chậm quanh nhân vật và chừa chỗ cho nút bấm hai bên.
        bool HeroCam(ref Vector3 p, ref float pitch, ref float yaw)
        {
            if (!hero) return false; float dt = Time.unscaledDeltaTime; heroT += dt; if (heroCheer > 0 && (heroCheer -= dt) <= 0) hero.mood = Mood.Idle; else if (heroCheer > 0) hero.mood = Mood.Happy; else if (heroT > heroNext) { heroNext = heroT + 9; heroCheer = 2.4f; hero.gesture = Random.Range(0, 3); }
            bool tall = cam.aspect < 0.95f; const float fov = 36; cam.fieldOfView = fov; float t = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad); float box = tall ? Mathf.Min(1, cam.aspect * 2) : Mathf.Min(1, cam.aspect / (960f / 450)), x = (tall ? 0 : -0.33f) * box * (960f / 450) / (tall ? 1 : cam.aspect), feet = (tall ? 0.03f : -0.60f) * box, frac = (tall ? 0.315f : 0.70f) * box, d = 1.80f / (2 * frac * t), h = 1.25f;
            float a = Mathf.Atan(h / d) + Mathf.Atan(feet * t), turn = heroTurn + Mathf.Sin(heroT * 0.35f) * 5, side = -x * d * t * cam.aspect; var q = Quaternion.Euler(0, turn, 0); var at = new Vector3(HeroAt.x, 0, HeroAt.y);
            p = at - q * Vector3.forward * d + q * Vector3.right * side + Vector3.up * h; pitch = a * Mathf.Rad2Deg; yaw = turn; hero.lookAt = new Vector3(p.x - side * 0.6f, 1.5f, p.z); hero.yaw = turn + 180 + (tall ? 0 : 6); return true;
        }
    }
}
