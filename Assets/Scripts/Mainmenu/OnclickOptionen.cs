using UnityEngine;
using System.Collections;
using BayatGames.SaveGameFree;

// Script Beschreibung: Aktiviert den Option-Panel und deaktiviert dne Start button wegenes eines Bugs der auftritt wenn dieser nicht dabei deaktiviert wird, nach dem zurück kehren (Onclick_BackToMainmenu.cs)
public class OnclickOptionen : MonoBehaviour
{
    [SerializeField] private GameObject OptionenPanel;
    [SerializeField] private GameObject Button_StartNewGame;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    public void _Onclick_AktiviereOptionenPanel()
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

        OptionenPanel.SetActive(true); //Enable das Optionen Panel
        Button_StartNewGame.SetActive(false); //Muss Deaktiviert werden damit beim zurück wechseln zum hauptmenü der Start New Game Button wieder gehighlited ist (Wichtig für Gamepad Navigation!)
    }
}