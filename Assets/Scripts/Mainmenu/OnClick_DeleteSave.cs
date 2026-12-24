using UnityEngine;
using System.Collections;
using BayatGames.SaveGameFree;
using UnityEngine.UI;

// Script Beschreibung: Löscht den Spielfortschritt und derzeitigen Speedrun-Timer, (fertige Highscores sind davon nicht betroffen).
public class OnClick_DeleteSave : MonoBehaviour
{
    private bool HapticFeedback_Aktiv = true;
    private bool ExistiertEineLevelSpeicherstandDatei = false;
    [SerializeField] private Toggle _toggleHardcoremode;
    [SerializeField] private Image _Image_HardcoremodeCheckmark;
    [SerializeField] private GameObject _obj_DeleteYourGameSave_hardcoremode;
    [SerializeField] private Toggle_SpeedrunTimer Toggle_SpeedrunTimerSCRIPT;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;




    private void Start()
    {
        SaveGame.Encode = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
    }


    public void Btn_OnClick_DeleteSave()
    {
        ExistiertEineLevelSpeicherstandDatei = SaveGame.Exists("LevelSpeicherstand.txt"); //Soll nur Vibrieren, wenn auch wirklich was zu löschen da ist
        StartCoroutine("LongVibrate");

        _ButtonSound.clip = ButtonAudioFile;
        _ButtonSound.Play();

        //Ziehe dir die neueste Information, ob jetzt immernoch die Vibration erlaubt ist oder nicht:
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");


        // HardcoreMode Togge:
        _toggleHardcoremode.interactable = true;
        _Image_HardcoremodeCheckmark.color = new Color32(255, 71, 81, 255);  // Dieser RGB-Wert entspricht denn Hex-Wert: "FF4751"
        _obj_DeleteYourGameSave_hardcoremode.SetActive(false); //Deaktiviere Hinweis Text neben der Hardcoremode Toggle

        //Löschungen:
        SaveGame.Delete("LevelSpeicherstand.txt");
        SaveGame.Delete("GameCompleted.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime_FinalCopy.txt");


        Toggle_SpeedrunTimerSCRIPT.ProjeziereLeerenSpeedrunWert();
    }


    private IEnumerator LongVibrate()
    {
        yield return new WaitForSecondsRealtime(0f);

        if (HapticFeedback_Aktiv && ExistiertEineLevelSpeicherstandDatei)
        {
            RumbleManager.instance.RumblePulse(0.2f, 0.75f, 0.9f); //vibriere das Gamepad
        }
    }
}