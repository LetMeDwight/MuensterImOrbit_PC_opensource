using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Setzt alle Lautstärke-Slider und PlayerMovement-Speed zurück auf ihre Standard-Werte.
public class Btn_ResetAllOptions : MonoBehaviour
{
    [SerializeField] private Slider[] SliderArrays;
    [SerializeField] private Slider_PlayerMovementSpeed Slider_PlayerMovementSpeedSCRIPT;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ResetAllOptions_ButtonAudioFile;



    public void OnClickBtn_ResetMovementSpeed()
    {
        Slider_PlayerMovementSpeedSCRIPT.ResetAllOptionsButton_Aktiv = true;
        _ButtonSound.clip = ResetAllOptions_ButtonAudioFile;
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f); //vibriere das Gamepad
        }

        SliderArrays[0].value = 0.6f; //Button Volume
        SliderArrays[1].value = 0.2f; //Game Volume
        SliderArrays[2].value = 0.1f; //BGM Volume
        SliderArrays[3].value = 3f; // Bewegungsgeschwindigkeit - Resetet den Wert der Spieler-MovementSpeed zurueck auf den Standard (Mitte)
    }
}