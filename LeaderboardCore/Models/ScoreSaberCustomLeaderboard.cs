using LeaderboardCore.Interfaces;
using UnityEngine;
using Zenject;

namespace LeaderboardCore.Models
{
    internal class ScoreSaberCustomLeaderboard :  INotifyScoreSaberActivate
    {
        [Inject]
        private readonly PlatformLeaderboardViewController platformLeaderboardViewController = null!;

        private Transform ssLeaderboardElementsTransform;
        private Vector3 ssLeaderboardElementsPosition;

        private Transform ssPanelScreenTransform;
        private Vector3 ssPanelScreenPosition;

        private Vector3 hiddenPosition;

        public void OnScoreSaberActivated()
        {
            hiddenPosition = new Vector3(-999, -999, -999);

            // These only exist on legacy ScoreSaber. ScoreSaber 3.x is a regular custom leaderboard
            // that LeaderboardCore shows/hides itself, so there is nothing to move out of the way.
            if (ssLeaderboardElementsTransform == null)
            {
                ssLeaderboardElementsTransform = platformLeaderboardViewController.transform.Find("ScoreSaberLeaderboardElements");
                if (ssLeaderboardElementsTransform != null)
                {
                    ssLeaderboardElementsPosition = ssLeaderboardElementsTransform.localPosition;
                }
            }

            if (ssPanelScreenTransform == null)
            {
                ssPanelScreenTransform = platformLeaderboardViewController.transform.Find("ScoreSaberPanelScreen");
                if (ssPanelScreenTransform != null)
                {
                    ssPanelScreenPosition = ssPanelScreenTransform.localPosition;
                }
            }
        }

        public void YeetSS()
        {
            if (ssLeaderboardElementsTransform != null && ssPanelScreenTransform != null && ssLeaderboardElementsTransform.localPosition != hiddenPosition)
            {
                ssLeaderboardElementsTransform.localPosition = hiddenPosition;
                ssPanelScreenTransform.localPosition = hiddenPosition;
            }
        }

        public void UnYeetSS()
        {
            if (ssLeaderboardElementsTransform != null && ssPanelScreenTransform != null && ssLeaderboardElementsTransform.localPosition != ssLeaderboardElementsPosition)
            {
                ssLeaderboardElementsTransform.localPosition = ssLeaderboardElementsPosition;
                ssPanelScreenTransform.localPosition = ssPanelScreenPosition;
            }
        }
    }
}
