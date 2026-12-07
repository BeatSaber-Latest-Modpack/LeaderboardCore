using System;
using System.Reflection;

namespace LeaderboardCore.HarmonyPatches
{
    /// <summary>
    /// Resolves ScoreSaber types across versions. ScoreSaber 3.x moved its panel to
    /// <see cref="PanelViewName"/> and built it on LeaderboardCore's own panel base class,
    /// and registers itself as a regular <see cref="Models.CustomLeaderboard"/>.
    /// </summary>
    internal static class ScoreSaberTypes
    {
        internal const string LegacyPanelViewName = "ScoreSaber.UI.Leaderboard.PanelView";
        internal const string PanelViewName = "ScoreSaber.Features.Leaderboards.UI.PanelView";

        internal static Assembly Assembly => Plugin.Instance?.scoreSaber?.Assembly;

        internal static Type LegacyPanelView => Assembly?.GetType(LegacyPanelViewName);

        internal static Type PanelView => Assembly?.GetType(PanelViewName);

        internal static bool IsFromScoreSaber(object obj)
        {
            var assembly = Assembly;
            return obj != null && assembly != null && obj.GetType().Assembly == assembly;
        }
    }
}
