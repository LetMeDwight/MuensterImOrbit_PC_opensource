using UnityEngine;
using BayatGames.SaveGameFree;
using UnityEngine.UI;
using System.Collections;

// Script Beschreibung: Dieses Script kümmert sich um die Haptic Feedback Toggle, ihre Eingabe abzuspeichern und die korrekte visuelle Darstellung der Toggle (Haken, Ja/Nein?) beim öffnen des Option-Panels.
public class onclick_HapticFeedback : MonoBehaviour
{
    [SerializeField] private Toggle HapticFeedback_toggle;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    #region UIToggle_UND_SavingLoadingSystem 
    void Awake() //Erstellt selber eine HapticFeedback-Datei, falls noch keine existieren sollte.
    {

        // Mache einen optischen Haken in die HapticFeedBack-Toggle bassierend auf ihren zuletzt gespeicherten Wert oder setze einen Standardwert und speichere diesen, falls die .txt noch nicht existiert.
        bool ExistiertEinHardcodeCheckboxDatei = SaveGame.Exists("HapticFeedbackEnabled.txt");
        if (ExistiertEinHardcodeCheckboxDatei == false)
        {
            SaveGame.Save<bool>("HapticFeedbackEnabled.txt", true); // Speichert eine HapticFeedbackEnabled.txt Datei mit dem Standardwert-Status "Aktiv"
        }
        else //Andernfalls wenn eine .txt existieren tut, dann lade ihren wert und lass die if entscheiden:
        {
            SaveGame.Encode = false;
            HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");

            if (HapticFeedback_Aktiv == true)
            {
                HapticFeedback_toggle.isOn = true;
            }
            else
            {
                HapticFeedback_toggle.isOn = false;
            }
        }


        StartCoroutine("VerzoegertesAusfuehren");
    }



    private bool HapticFeedback_Aktiv = true;
    public void HapticFeedback_TogglePRESSED() //Bei jedem mal drücken wird der Status von "HardcoreMode" geändert:
    {
        if (AntiAutoChangeFor_IsOn == false)
        {
            SaveGame.Encode = false;
            HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");

            if (HapticFeedback_Aktiv == true)
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play(); //Sound: "Click"

                HapticFeedback_Aktiv = false;
            }
            else
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play();

                HapticFeedback_Aktiv = true;
            }


            SaveGame.Save<bool>("HapticFeedbackEnabled.txt", HapticFeedback_Aktiv);
            StartCoroutine("LongVibrate");
        }
    }


    private bool AntiAutoChangeFor_IsOn = true;
    private IEnumerator VerzoegertesAusfuehren() //Beende das Spiel ein bischen verzögert:
    {
        yield return new WaitForSecondsRealtime(0.3f); // Eine verzögerung, Damit die "Awake" Funktion den "IsOn" Wert der Toggle ändern kann, ohne das die Toggle das als Button Interaktion gleichzeitig betrachtet.
        AntiAutoChangeFor_IsOn = false;
    }
    #endregion


    private IEnumerator LongVibrate()
    {
        yield return new WaitForSecondsRealtime(0f);

        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.1f, 0.5f, 0.75f);
        }
    }
}