using HarmonyLib;
using System;
using System.Reflection;

namespace LeaderboardCore.HarmonyPatches
{
    /// <summary>
    /// Legacy ScoreSaber (pre-3.x) only. On ScoreSaber 3.x, <see cref="Models.CustomLeaderboard.Show"/>
    /// raises <see cref="ViewActivated"/> when ScoreSaber's own custom leaderboard is shown.
    /// </summary>
    [HarmonyPatch]
    internal class PanelView_Show
    {
		public static event Action ViewActivated;

		private static bool Prepare() => TargetMethod() != null;

		private static MethodBase TargetMethod() =>
			ScoreSaberTypes.LegacyPanelView?.GetMethod("Show", BindingFlags.Instance | BindingFlags.Public);

		private static void Postfix() => Raise();

		internal static void Raise() => ViewActivated?.Invoke();
	}
}
