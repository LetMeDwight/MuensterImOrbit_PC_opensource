using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Script Beschreibung: Dieses Script speichert denn Wert des Sliders bei Eingabe in die Datei: "4PlayerMovementSpeed.txt" und macht dazu ein Click-geräusch mit Gamepad vibrierung.
public class Slider_PlayerMovementSpeed : MonoBehaviour
{
    [SerializeField] private Slider SliderValue;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip SliderPlayerMovement_AudioFile, ResetAllOptions_AudioFile;




    private void Awake()
    {
        bool ExistiertEineSlider1IntDatei = SaveGame.Exists("4PlayerMovementSpeed.txt");
        if (ExistiertEineSlider1IntDatei == false)
        {
            //Setze Standardwert, falls keine Datei existiert:
            SliderValue.value = 3f;
            SaveGame.Encode = false;
            SaveGame.Save<float>("4PlayerMovementSpeed.txt", 3f);
        }
        else
        {
            //Lade Wert, falls doch einer existiert:
            SaveGame.Encode = false;
            SliderValue.value = SaveGame.Load<float>("4PlayerMovementSpeed.txt");
        }
    }


    private bool AntiInstandStart_cooldown = true; //Verhindert das man ein ungewolltes "Click" geräusch hört beim laden der Mainmenu-Scene
    [HideInInspector] public bool ResetAllOptionsButton_Aktiv = false;
    public void SetSliderValue_PlayerMovementSpeed()
    {

        //Der Cooldown, damit das Audio-Click nicht sofort automatisch beim öffnen auslößt:
        if (AntiInstandStart_cooldown == false)
        {

            //Erlaubt es erst denn bool freizuschalten, wenn der Sound von ResetAllOptions fertig ist.
            if (!_ButtonSound.isPlaying && _ButtonSound.clip == ResetAllOptions_AudioFile)
            { // Das wiederfreischalten der Bool.
                ResetAllOptionsButton_Aktiv = false;
            }
            if (ResetAllOptionsButton_Aktiv == false)
            {
                _ButtonSound.clip = SliderPlayerMovement_AudioFile;
                _ButtonSound.Play();
            }


            bool HapticFeedback_Aktiv = false;
            HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
            if (HapticFeedback_Aktiv)
            {
                RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f); //Gamepad vibriert
            }
        }
        SaveGame.Encode = false;
        SaveGame.Save<float>("4PlayerMovementSpeed.txt", SliderValue.value);
    }
    // ^
    // |
    // |
    // |                               
    // Das hier unten Sorgt dafür, das dass Click Geräusch nicht automatisch beim öffnen abspielen kann,
    // indem ein Cooldown der nur ganz kurz geht dafür sorgt, das die AntiInstandStart_Cooldown noch nicht bereit ist! (das ist sowas wie ein work-around wegen eines bugs)
    private void OnEnable()
    {
        StartCoroutine("VerzoegertesAusfuehren");
    }

    private IEnumerator VerzoegertesAusfuehren()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        AntiInstandStart_cooldown = false;
    }
}