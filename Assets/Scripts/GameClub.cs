using UnityEngine;
using Pickle.UI;
using Pickle.View;

namespace Pickle
{
    /// Quản lý sân và nâng cấp bản thân.
    public partial class Game
    {
        bool ClubAct(string a)
        {
            var c = prog.club; if (a.StartsWith("up:")) { if (c.Upgrade(int.Parse(a.Substring(3)), prog)) { sfx.Chime(); Keep(); } hud.ShowClub(prog, Today); return true; }
            if (a.StartsWith("train:")) { if (Training.Train(prog, int.Parse(a.Substring(6)))) { sfx.Chime(); Keep(); } hud.ShowSelf(prog); return true; }
            switch (a)
            {
                case "club": hud.ShowClub(prog, Today); Go("club"); return true;
                case "self": hud.ShowSelf(prog); Go("self"); return true;
                case "clubprice": if (!hud.ClubBusy) { c.price = (c.price + 1) % 3; Keep(); hud.ShowClub(prog, Today); } return true;
                case "clubopen": if (hud.ClubBusy) return true; if (c.Pending || c.Open(Today, new System.Random()) != null) { hud.RunDay(c); sfx.Clap(0.5f); } return true;
                case "cluba": case "clubb": if (c.today == null || c.today.done) return true; c.Close(a == "cluba", prog); Keep(); hud.ResumeDay(); return true;
                case "clubdone": sfx.Chime(); if (c.today != null && c.today.cup && c.today.net > 15) Confetti.Burst(transform, 7); hud.ShowClub(prog, Today); return true;
            }
            return false;
        }
    }
}
