using TinyRoadTrip.Gameplay.Core;
using TMPro;
using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Best distance and coin balance on the main menu's signpost, plus the version line in Settings.
    public class MenuStats : MonoBehaviour
    {
        [SerializeField] private TMP_Text bestText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text versionText;
        [Tooltip("Same key as RunStats.")]
        [SerializeField] private string bestDistanceKey = "TinyRoadTrip.BestDistanceMeters";
        [Tooltip("Same key as CoinManager.")]
        [SerializeField] private string coinsKey = "TinyRoadTrip.TotalCoins";

        private void Start()
        {
            if (bestText != null) bestText.SetText("BEST " + DistanceFormat.Kilometers(PlayerPrefs.GetFloat(bestDistanceKey, 0f)) + "<size=65%> KM</size>");
            if (coinsText != null) coinsText.SetText("{0}", PlayerPrefs.GetInt(coinsKey, 0));
            if (versionText != null) versionText.SetText("VERSION " + Application.version);
        }
    }
}
