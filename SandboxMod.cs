using HarmonyLib;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(BroforceSandbox.SandboxMod), "Broforce Sandbox", "1.0.0", "ridusaladaris")]
[assembly: MelonGame("Free Lives", "Broforce")]

namespace BroforceSandbox
{
    public class SandboxMod : MelonMod
    {
        private const int MaxPlayers = 4;
        private const int LivesTopUp = 99;
        private const int MaxHeroValue = 51; // HeroType.Rambro(0) .. DemolitionBro(51); Final(52) is a sentinel

        private Rect _window = new Rect(20f, 20f, 230f, 0f);

        public override void OnInitializeMelon()
        {
            Cheats.Init();
            HarmonyInstance.PatchAll(typeof(SandboxMod).Assembly);
            LoggerInstance.Msg("Broforce Sandbox loaded. Press F1 for the menu.");
        }

        public override void OnUpdate()
        {
            // Hotkeys
            if (Input.GetKeyDown(KeyCode.F1)) Cheats.MenuVisible = !Cheats.MenuVisible;
            if (Input.GetKeyDown(KeyCode.F2)) { Cheats.GodMode = !Cheats.GodMode; Cheats.Save(); }
            if (Input.GetKeyDown(KeyCode.F3)) { Cheats.InfiniteLives = !Cheats.InfiniteLives; Cheats.Save(); }
            if (Input.GetKeyDown(KeyCode.F4)) { Cheats.InfiniteSpecials = !Cheats.InfiniteSpecials; Cheats.Save(); }
            if (Input.GetKeyDown(KeyCode.F5)) { Cheats.AlwaysHero = !Cheats.AlwaysHero; Cheats.Save(); }

            // The game hides and locks the hardware cursor every frame for gameplay, which
            // leaves the IMGUI window with no movable pointer (can't click or drag). While the
            // menu is open, force the cursor back on each frame so it wins against the game.
            if (Cheats.MenuVisible)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }

            // Continuous enforcement (covers all local co-op players, not just player 1)
            EnforceCheats();
        }

        private void EnforceCheats()
        {
            // Backstop for environmental/instakill paths the Damage patch may not cover.
            HeroController.forceInvulnerability = Cheats.GodMode;

            // Always-hero: GetHeroType returns alwaysChooseHero verbatim when it isn't
            // None/Random, so every future spawn/respawn uses the chosen bro. None restores
            // the normal (rescue-cycle) behaviour.
            HeroController.alwaysChooseHero = Cheats.AlwaysHero
                ? (HeroType)Cheats.AlwaysHeroType
                : HeroType.None;

            var players = HeroController.players;
            if (players == null) return;

            int count = players.Length < MaxPlayers ? players.Length : MaxPlayers;
            for (int pn = 0; pn < count; pn++)
            {
                if (!HeroController.IsPlaying(pn)) continue;

                if (Cheats.InfiniteLives && HeroController.GetPlayerLives(pn) < LivesTopUp)
                    HeroController.SetLives(pn, LivesTopUp);

                if (Cheats.InfiniteSpecials)
                {
                    var p = players[pn];
                    var character = p != null ? p._character : null;
                    if (character != null && !character.IsAmmoFull())
                        character.AddSpecialAmmo();
                }
            }
        }

        public override void OnGUI()
        {
            if (!Cheats.MenuVisible) return;
            _window = GUILayout.Window(0xB2_0F, _window, DrawWindow, "Broforce Sandbox");
        }

        private void DrawWindow(int id)
        {
            GUILayout.Label("Toggles (hotkey)");
            Cheats.GodMode = GUILayout.Toggle(Cheats.GodMode, " God mode  [F2]");
            Cheats.InfiniteLives = GUILayout.Toggle(Cheats.InfiniteLives, " Infinite lives  [F3]");
            Cheats.InfiniteSpecials = GUILayout.Toggle(Cheats.InfiniteSpecials, " Infinite specials  [F4]");

            GUILayout.Space(6f);
            GUILayout.Label("Always Hero  [F5]");
            Cheats.AlwaysHero = GUILayout.Toggle(Cheats.AlwaysHero, " Always spawn this bro");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("<", GUILayout.Width(28f))) CycleHero(-1);
            GUILayout.Label("  " + HeroName(Cheats.AlwaysHeroType));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(">", GUILayout.Width(28f))) CycleHero(+1);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("Switch all players to it now")) ApplyHeroNow();

            GUILayout.Space(6f);
            GUILayout.Label("Actions");
            if (GUILayout.Button("Give $5000")) GiveMoney();
            if (GUILayout.Button("All bros: steroids")) Steroids();
            if (GUILayout.Button("Spawn facehugger at P1")) SpawnFacehugger();

            GUILayout.Space(6f);
            if (GUILayout.Button("Close  [F1]")) Cheats.MenuVisible = false;

            GUI.DragWindow();
        }

        private static string HeroName(int heroValue)
        {
            string name = System.Enum.GetName(typeof(HeroType), heroValue);
            return string.IsNullOrEmpty(name) ? ("Hero " + heroValue) : name;
        }

        private void CycleHero(int dir)
        {
            int v = Cheats.AlwaysHeroType + dir;
            if (v < 0) v = MaxHeroValue;
            else if (v > MaxHeroValue) v = 0;
            Cheats.AlwaysHeroType = v;
            Cheats.Save();
        }

        private void ApplyHeroNow()
        {
            try
            {
                var heroType = (HeroType)Cheats.AlwaysHeroType;
                for (int pn = 0; pn < MaxPlayers; pn++)
                    if (HeroController.IsPlaying(pn))
                        HeroController.ChangeBro(pn, heroType);
            }
            catch (System.Exception e) { LoggerInstance.Warning("Switch hero failed: " + e.Message); }
        }

        private void GiveMoney()
        {
            try { PlayerInventory.AddDollars(5000); }
            catch (System.Exception e) { LoggerInstance.Warning("Give money failed: " + e.Message); }
        }

        private void Steroids()
        {
            try { HeroController.AllBrosUseSteroids(); }
            catch (System.Exception e) { LoggerInstance.Warning("Steroids failed: " + e.Message); }
        }

        private void SpawnFacehugger()
        {
            try
            {
                if (HeroController.players == null || !HeroController.IsPlaying(0)) return;
                Vector3 pos = HeroController.GetPlayerPos(0);
                Map.SpawnFaceHugger(pos.x, pos.y + 4f, 0f, 0f);
            }
            catch (System.Exception e) { LoggerInstance.Warning("Spawn facehugger failed: " + e.Message); }
        }
    }
}
