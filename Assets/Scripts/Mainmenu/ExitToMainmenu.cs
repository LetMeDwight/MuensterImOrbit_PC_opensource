using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script dient zum verlassen des aktiven Spieles (Level 1-10), um zurück in das Hauptmenü zu kommen.
public class ExitToMainmenu : MonoBehaviour
{
    [SerializeField] private Button _MyButton;
    private InputSystem_Actions MeineSteuerungsBelegung; //New Input System
    [SerializeField] private SpeedrunTimer SpeedrunTimerSCRIPT;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;




    private void Awake()
    {
        MeineSteuerungsBelegung = new InputSystem_Actions(); //New Input System
    }
    private void OnEnable()
    {
        MeineSteuerungsBelegung.Enable(); //New Input System
    }
    private void OnDisable()
    {
        MeineSteuerungsBelegung.Disable(); //New Input System
    }


    private void Update()
    {
        bool bool_ExitToMainmenu = MeineSteuerungsBelegung.SpielerSteuerung.ExitToMainmenu.WasPressedThisFrame(); //New Input System -- Eingabe wird aus der InputAction-Liste gelesen.

        if (bool_ExitToMainmenu == true)
        {
            ColorBlock cb = _MyButton.colors;
            cb.normalColor = Color.gray; //Kann man so machen, weil ein grünes Image überfärbt sich anderst als ein grün-farbiger-Button...
            _MyButton.colors = cb;

            _Onclick_BackToMainmenu();
        }
    }


    //i: Wird vom UI-Exitbutton und vom private void Update abgerufen:
    public void _Onclick_BackToMainmenu()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.075f, 0.15f, 0.1f); // vibriere das Gamepad
        }

        StartCoroutine("VerzoegertesEnde");
    }

    private IEnumerator VerzoegertesEnde() //Beende das Spiel ein bischen verzögert:
    {
        yield return new WaitForSecondsRealtime(0.7f);

        SaveGame.Encode = true;
        SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", SpeedrunTimerSCRIPT.float_CurrentTime); //Speichere den Wert beim Sieg, damit der Spieler nicht später ständig lvl10 neustarten kann...
        SaveGame.Encode = false;                                                                    //...um seinen Speedruntimer wert zu verbessern, ohne die vorherigen Level neu zu spielen. (SpeedrunTimer abuse verhindern).

        SceneManager.LoadScene(0); //"0" = "1Mainmenu" Scene...
    }
}