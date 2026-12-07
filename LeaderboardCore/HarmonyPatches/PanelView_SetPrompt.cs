using HarmonyLib;
using System;
using System.Reflection;
using TMPro;

namespace LeaderboardCore.HarmonyPatches
{
    /// <summary>
    /// Detects ScoreSaber's "Score uploaded" prompt. Targets ScoreSaber 3.x's
    /// <c>PanelView.SetPrompt(string, bool, float)</c>, falling back to the legacy panel.
    /// </summary>
    [HarmonyPatch]
    internal class PanelView_SetPrompt
    {
		private const string ScoreUploadedText = "Score uploaded";

		public static event Action ScoreUploaded;

		private static bool Prepare() => TargetMethod() != null;

		private static MethodBase TargetMethod() =>
			(ScoreSaberTypes.PanelView ?? ScoreSaberTypes.LegacyPanelView)?.GetMethod("SetPrompt", BindingFlags.Instance | BindingFlags.Public);

		private static void Postfix(object __instance, object[] __args)
		{
			// ScoreSaber 3.x passes the message as the first argument; read it there so the
			// notification still fires when the user has hidden ScoreSaber's status text.
			var text = __args.Length > 0 ? __args[0] as string : null;

			// Legacy panel: read the prompt text component after the call, as before.
			text ??= Traverse.Create(__instance).Field("_promptText").GetValue() is TMP_Text promptText ? promptText.text : null;

			if (text == null || !text.Contains(ScoreUploadedText))
				return;

			ScoreUploaded?.Invoke();
		}
	}
}
