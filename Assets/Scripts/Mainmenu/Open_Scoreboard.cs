using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using BayatGames.SaveGameFree;

// Script Beschreibung: Das Aktivieren des Scoreboard-Panels und das festlegen des hervorgehobenen Buttons.
// (Das hervorheben von eienm Button macht das ein Gamepad von diesem BUtton aus Navigieren kann)
public class Open_Scoreboard : MonoBehaviour
{
    [SerializeField] private GameObject ScoreboardPanel;
    [SerializeField] private GameObject Button_StartNewGame;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    public void _Onclick_AktiviereScoreboardPanel()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f); //vibriere das Gamepad
        }

        StartCoroutine("VerzoegertesAusfuehren");
    }


    private IEnumerator VerzoegertesAusfuehren()
    {
        yield return new WaitForSecondsRealtime(0.3f);

        ScoreboardPanel.SetActive(true);
        Button_StartNewGame.SetActive(false);
    }



    [SerializeField] private GameObject obj_UINavigationFirstButton;
    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(null); //EventSystem UI-Navigation (Auserwählter Button der gehighlighted werden soll und von dem man mit dem Gamepad navigieren kann)
        EventSystem.current.SetSelectedGameObject(obj_UINavigationFirstButton);
    }
}