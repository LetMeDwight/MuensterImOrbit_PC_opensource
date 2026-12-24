using BayatGames.SaveGameFree;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Script Beschreibung: Prüft den gespeicherten Bool-Wert vom HardcoreMode, falls keiner vorhanden dann erstelle einen...
//...falls doch vorhanden dan beim drücken des Buttons seinen derzeitigen Wert umkehren ("True" wird zu "False" oder "False" wird zu "True").
public class OnClickHardcoreMode : MonoBehaviour
{
    private bool HapticFeedback_Aktiv = true;
    private bool HardcoreMode;
    private int LevelSpeicherstand;
    [SerializeField] private Toggle _toggleHardcoremode;
    [SerializeField] private Image _Image_HardcoremodeCheckmark;
    [SerializeField] private GameObject _obj_DeleteYourGameSave_hardcoremode;
    private bool AntiAutoChange_WhileInitialization = true;
    [SerializeField] private Toggle_SpeedrunTimer Toggle_SpeedrunTimerSCRIPT;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;




    private void Start()  //"private void Start()", weil bis dahin Awake sicher schon fertig ist bei den anderen Scripts
    {
        SaveGame.Encode = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");


        //Erstellt selber eine HardcoreMode Datei, falls noch keine existieren sollte.
        bool ExistiertEinHardcodeCheckboxDatei = SaveGame.Exists("0HardcoreMode.txt");
        if (ExistiertEinHardcodeCheckboxDatei == false)
        {
            SaveGame.Encode = true;
            SaveGame.Save<bool>("0HardcoreMode.txt", false);
            SaveGame.Encode = false;
        }
        else //Andernfalls, markiere die Toggle Checkbox, fuer denn Fall das es true sein sollte, weil es standardmäßig aus ist.
        {
            SaveGame.Encode = true;
            HardcoreMode = SaveGame.Load<bool>("0HardcoreMode.txt");
            SaveGame.Encode = false;

            if (HardcoreMode == true)
            {
                _toggleHardcoremode.isOn = true;
            }
            else
            {
                _toggleHardcoremode.isOn = false;
            }


            // Entscheide ob der Hardcoremode Text ausgegraut werden soll je nachdem ob der Spieler schon weiter ist als Level1.
            #region HardcoreModeTextAusgrauer
            bool ExistiertEinLevelSpeicherstandDatei = SaveGame.Exists("LevelSpeicherstand.txt");
            if (ExistiertEinLevelSpeicherstandDatei == true)
            {
                SaveGame.Encode = true;
                LevelSpeicherstand = SaveGame.Load<int>("LevelSpeicherstand.txt");
                SaveGame.Encode = false;

                if (LevelSpeicherstand > 1)
                {
                    _toggleHardcoremode.interactable = false;
                    _Image_HardcoremodeCheckmark.color = new Color32(71, 71, 71, 255);  // Dieser RGB-Wert entspricht den Hex-Wert: "474747".
                    _obj_DeleteYourGameSave_hardcoremode.SetActive(true);
                }
                else
                {
                    _toggleHardcoremode.interactable = true;
                    _Image_HardcoremodeCheckmark.color = new Color32(255, 71, 81, 255);  // Dieser RGB-Wert entspricht den Hex-Wert: "FF4751".
                    _obj_DeleteYourGameSave_hardcoremode.SetActive(false);
                }
            }
            else
            {
                _toggleHardcoremode.interactable = true;
                _Image_HardcoremodeCheckmark.color = new Color32(255, 71, 81, 255);  // Dieser RGB-Wert entspricht den Hex-Wert: "FF4751".
                _obj_DeleteYourGameSave_hardcoremode.SetActive(false);
            }
            #endregion
        }

        AntiAutoChange_WhileInitialization = false;
    }



    public void HardcoreMode_TogglePRESSED() //Bei jedem mal druecken wird der Status von "HardcoreMode" geändert.
    {
        if (AntiAutoChange_WhileInitialization == false)
        {
            SaveGame.Encode = true;
            HardcoreMode = SaveGame.Load<bool>("0HardcoreMode.txt");
            SaveGame.Encode = false;

            if (HardcoreMode == true)
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play(); //Sound: "Click"

                HardcoreMode = false;
            }
            else
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play();

                HardcoreMode = true;
            }
            SaveGame.Encode = true;
            SaveGame.Save<bool>("0HardcoreMode.txt", HardcoreMode);
            SaveGame.Encode = false;


            HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
            StartCoroutine("LongVibrate");


            Toggle_SpeedrunTimerSCRIPT.ShowcasingTheSpeedrunTimer_InTheMainmenu();
        }
    }

    private IEnumerator LongVibrate()
    {
        yield return new WaitForSecondsRealtime(0f);

        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.2f, 0.25f, 0.25f);
        }
    }
}