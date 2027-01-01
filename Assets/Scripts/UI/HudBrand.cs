using UnityEngine;
using UnityEngine.UI;
using Pickle.View;

namespace Pickle.UI
{
    /// Bảng đặt tên và ghép logo sân; đổi tới đâu thấy ngay trên cổng tới đó.
    public partial class Hud
    {
        GameObject brandBox; Text clubTitle; ClubLogo clubLogo, brandLogo; InputField nameIn; readonly Image[][] brandL = new Image[4][];
        public bool Branding => brandBox.activeSelf; public string TypedName => nameIn.text;
        void BuildBrand(RectTransform b)
        {
            foreach (var t in b.GetComponentsInChildren<Text>(true)) if (t.transform.parent == b && t.font == wide) clubTitle = t; var hit = R("title", b, Mid, new Vector2(0, 190), new Vector2(420, 48)); Img(hit, null, Color.clear, true); hit.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("brand")); Tall(hit, 0, 385);
            clubLogo = ClubLogo.Create(b, new Vector2(-222, 196), 46); clubLogo.gameObject.AddComponent<Image>().color = Color.clear; clubLogo.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("brand")); Tall(clubLogo, 0, 442, 1.05f);
            Tall(Icon(b, "Name and logo", new Vector2(-410, 18), new Vector2(110, 50), null, new Color32(43, 108, 163, 255), () => Do("brand"), 19), -170, 294);
            var box = R("brand", b, Mid, new Vector2(288, -20), new Vector2(360, 388)); Img(box, "round", new Color32(12, 44, 76, 255), true); brandBox = box.gameObject; Tall(box, 0, -306, 1, 470, 332);
            brandLogo = ClubLogo.Create(box, new Vector2(-140, 145), 66); Tall(brandLogo, -192, 114);
            var f = R("in", box, Mid, new Vector2(10, 145), new Vector2(214, 46)); var bg = Img(f, "round", Color.white, true); nameIn = f.gameObject.AddComponent<InputField>(); var tx = Tx(f, "", 22, Ink, Mid, Vector2.zero, new Vector2(192, 38), TextAnchor.MiddleLeft, shadow: false); Destroy(tx.GetComponent<FitText>()); tx.supportRichText = false; tx.horizontalOverflow = HorizontalWrapMode.Wrap; var ph = Tx(f, "Name your club", 20, new Color(0.35f, 0.42f, 0.5f), Mid, Vector2.zero, new Vector2(192, 38), TextAnchor.MiddleLeft, shadow: false);
            nameIn.targetGraphic = bg; nameIn.textComponent = tx; nameIn.placeholder = ph; nameIn.characterLimit = Club.NameMax; nameIn.lineType = InputField.LineType.SingleLine; nameIn.customCaretColor = true; nameIn.caretColor = Ink; nameIn.caretWidth = 2; nameIn.onValidateInput = (s, i, c) => c == '|' || c == '<' || c == '>' || char.IsControl(c) || !wide.HasCharacter(c) ? '\0' : c; nameIn.onEndEdit.AddListener(_ => Do("clubname")); Tall(f, -22, 114, 1, 250, 48);
            var id = Icon(box, "Idea", new Vector2(148, 145), new Vector2(52, 46), null, Teal, () => Do("clubidea"), 18); Tall(id, 165, 114, 1, 96, 48);
            // bốn hàng: khung, hình, màu nền, màu hình
            for (int p = 0; p < 4; p++)
            {
                int n = p == 0 ? Club.Shapes.Length : p == 1 ? Club.Symbols.Length : Club.Colors.Length; brandL[p] = new Image[n]; for (int i = 0; i < n; i++)
                {
                    int pp = p, ii = i; Vector2 at, size, up, us; if (p == 0) { at = new Vector2((i - 2.5f) * 56, 84); size = new Vector2(50, 50); up = new Vector2((i - 2.5f) * 74, 58); us = new Vector2(68, 50); } else if (p == 1) { at = new Vector2((i % 6 - 2.5f) * 56, 27 - i / 6 * 54); size = new Vector2(50, 48); up = new Vector2((i - 5.5f) * 38, 4); us = new Vector2(35, 46); } else { at = new Vector2((i - 5) * 31.5f, -93 - (p - 2) * 60); size = new Vector2(29, 38); up = new Vector2((i - 5) * 41.5f, -57 - (p - 2) * 62); us = new Vector2(38, 38); }
                    var r = R("b" + p + "_" + i, box, Mid, at, size); if (p < 2) { Img(r, "round", new Color(1, 1, 1, 0.10f), true); Img(R("i", r, Mid, Vector2.zero, Vector2.one * (p == 0 ? 36 : 30)), p == 0 ? Club.Shapes[i] : Club.Symbols[i], Color.white).sprite = Sp(p == 0 ? Club.Shapes[i] : Club.Symbols[i]); } else Img(r, "round", MeshKit.Hex(Club.Colors[i]), true);
                    brandL[p][i] = Img(Fill("l", r, -3), "round_line", Gold); r.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("logo:" + pp + ":" + ii)); Tall(r, up.x, up.y, 1, us.x, us.y);
                }
            }
            Tall(Line(box, "Background", 15, Pale, 0, -63, 340), 0, -28); Tall(Line(box, "Symbol", 15, Pale, 0, -123, 340), 0, -90); brandBox.SetActive(false);
        }
        public void ShowBrand(Club c, bool on)
        {
            brandBox.SetActive(on); if (!on) return; if (!nameIn.isFocused) nameIn.SetTextWithoutNotify(c.name); brandLogo.Set(c.logo); for (int p = 0; p < 4; p++) for (int i = 0; i < brandL[p].Length; i++) brandL[p][i].enabled = c.logo[p] == i;
        }
    }
}
