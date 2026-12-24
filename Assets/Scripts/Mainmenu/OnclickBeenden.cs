using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;

// Script Beschreibung: Beendet einfach nur das Spiel mit ein bischen hübscher Verzögerung, Button-Klick Sound und Vibration falls Gamepad vorhanden.
public class OnclickBeenden : MonoBehaviour
{
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    public void _Onclick_BeendeSpiel()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f); // vibriere das Gamepad
        }

        StartCoroutine("VerzoegertesEnde");
    }

    private IEnumerator VerzoegertesEnde() //Beende das Spiel ein bischen verzögert
    {
        yield return new WaitForSecondsRealtime(0.7f);

        Application.Quit();
    }
}