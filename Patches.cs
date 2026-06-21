using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace BroforceSandbox
{
    /// <summary>
    /// God mode. Player heroes derive from TestVanDammeAnim and each (or a base in the
    /// chain) declares its own override of
    ///   Damage(int, DamageType, float, float, int, MonoBehaviour, float, float)
    /// so we patch every such override across the hierarchy. The runtime field
    /// TestVanDammeAnim.player is non-null only for player-controlled heroes, which lets
    /// the prefix skip mooks (who share the same signature) while blocking hero damage.
    /// </summary>
    [HarmonyPatch]
    internal static class GodModePatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var result = new List<MethodBase>();
            var baseType = typeof(TestVanDammeAnim);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
                                       BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var t in baseType.Assembly.GetTypes())
            {
                if (!baseType.IsAssignableFrom(t)) continue;
                foreach (var m in t.GetMethods(flags))
                {
                    if (m.Name != "Damage" || m.IsAbstract) continue;
                    var ps = m.GetParameters();
                    if (ps.Length != 8) continue;
                    if (ps[0].ParameterType != typeof(int)) continue;
                    if (ps[1].ParameterType.Name != "DamageType") continue;
                    result.Add(m);
                }
            }
            return result;
        }

        // Returning false skips the original Damage, so the hero takes no damage.
        static bool Prefix(TestVanDammeAnim __instance)
        {
            if (Cheats.GodMode && __instance != null && __instance.player != null)
                return false;
            return true;
        }
    }

    /// <summary>
    /// Always Hero. Every hero is created through Player.InstantiateHero(heroTypeEnum, ...),
    /// including the carried-over hero spawned at the very start of a level (which bypasses
    /// HeroController.alwaysChooseHero). Rewriting the argument here forces the chosen bro on
    /// every spawn/respawn/rescue when the feature is enabled.
    /// </summary>
    [HarmonyPatch(typeof(Player), "InstantiateHero")]
    internal static class AlwaysHeroSpawnPatch
    {
        static void Prefix(ref HeroType heroTypeEnum)
        {
            if (Cheats.AlwaysHero)
                heroTypeEnum = (HeroType)Cheats.AlwaysHeroType;
        }
    }
}
