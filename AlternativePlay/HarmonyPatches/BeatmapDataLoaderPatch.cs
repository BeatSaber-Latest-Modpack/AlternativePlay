using HarmonyLib;

namespace AlternativePlay.HarmonyPatches
{
    /// <summary>
    /// The game keeps the notes of the last map for when it's played again. Loads them again if <see cref="GameModifiersBehavior"/> changed them.
    /// </summary>
    [HarmonyPatch(typeof(BeatmapDataLoader), nameof(BeatmapDataLoader.CreateOrGetTransformedBeatmapDataAsync))]
    internal class BeatmapDataLoaderPatch
    {
        internal static bool NotesChanged { get; set; }

        private static void Prefix(BeatmapDataLoader __instance)
        {
            if (!NotesChanged) { return; }

            __instance.ClearLastUsedBeatmapCache();
            NotesChanged = false;
        }
    }
}
