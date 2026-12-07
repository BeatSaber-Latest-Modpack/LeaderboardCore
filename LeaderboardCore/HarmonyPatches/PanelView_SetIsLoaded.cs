using HarmonyLib;
using System;
using System.Reflection;

namespace LeaderboardCore.HarmonyPatches
{
    /// <summary>
    /// Legacy ScoreSaber (pre-3.x) only. ScoreSaber 3.x's panel inherits
    /// <see cref="Models.UI.ViewControllers.BasicPanelViewController.isLoaded"/>, whose setter raises
    /// <see cref="IsLoadedChanged"/> directly.
    /// </summary>
	[HarmonyPatch]
    internal class PanelView_SetIsLoaded
    {
		public static event Action<bool> IsLoadedChanged;

		private static bool Prepare() => TargetMethod() != null;

		private static MethodBase TargetMethod() =>
			ScoreSaberTypes.LegacyPanelView?.GetMethod("set_isLoaded", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetField);

		private static void Postfix(bool ____isLoaded) => Raise(____isLoaded);

		internal static void Raise(bool isLoaded) => IsLoadedChanged?.Invoke(isLoaded);
	}
}
