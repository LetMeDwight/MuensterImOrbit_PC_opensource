using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Script Beschreibung: Aktiviere das Credits-Panel und deaktiviere das Mainmenu-Panel  ODER  Aktivieren Mainmenu-Panel und deaktiviere das Credits-Panel.
public class EnableDisable_CreditsPanel : MonoBehaviour
{
    [SerializeField] private GameObject Panel_Mainmenu, Panel_Credits, gameobject_CreditImagePosition;
    [SerializeField] private GameObject obj_UINavigationFirstButton;
    private InputSystem_Actions MeineSteuerungsBelegung; //New Input System
    [SerializeField] private AudioSource snd_BGM_Ausgabe, _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;




    #region InputSystemInizializing
    private void Awake()
    {
        MeineSteuerungsBelegung = new InputSystem_Actions(); //New Input System
    }
    private void OnEnable()
    {
        MeineSteuerungsBelegung.Enable(); //New Input System

        EventSystem.current.SetSelectedGameObject(null); //EventSystem UI-Navigation (Ausgewählter Button, Startpunkt zum Navigieren mit Gamepad)
        EventSystem.current.SetSelectedGameObject(obj_UINavigationFirstButton);
    }
    private void OnDisable()
    {
        MeineSteuerungsBelegung.Disable(); //New Input System
    }
    #endregion


    public void OnClick_PanelCredits()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f);
        }

        StartCoroutine("VerzoegertesAusfuehrenA");
    }

    private IEnumerator VerzoegertesAusfuehrenA()
    {
        yield return new WaitForSecondsRealtime(0.3f);

        // Put your music files in "Assets/Audios/Resources/" and replace the exact filenames below (without file extension).
        // Main Menu track:
        if (snd_BGM_Ausgabe.clip != null && snd_BGM_Ausgabe.isPlaying && snd_BGM_Ausgabe.clip.name == "Landing - Godmode")
        {
          // Credits track:
         snd_BGM_Ausgabe.clip = Resources.Load<AudioClip>("Wehrmut - Godmode");
         snd_BGM_Ausgabe.Play();
        }


        Panel_Credits.SetActive(true);
        Panel_Mainmenu.SetActive(false);
    }

    ///------------------------------------------------------------------------------------///
    
    public void OnClick_PanelMainmenu()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.075f, 0.15f, 0.1f);
        }

        StartCoroutine("VerzoegertesAusfuehrenB");
    }

    private IEnumerator VerzoegertesAusfuehrenB()
    {
        yield return new WaitForSecondsRealtime(0.3f);


        //Importent: "Wehrmut - Godmode" and every other music was removed from the Resources Folder because of Licensing reasons!!
        // Credits Music: - Put your music file in "Assets/Audios/Resources/" and replace below: ---> "Wehrmut - Godmode" with the name of your music you want to play in the credits panel (without file extension).
        if (snd_BGM_Ausgabe.clip != null && snd_BGM_Ausgabe.isPlaying && snd_BGM_Ausgabe.clip.name == "Wehrmut - Godmode")
        {
          // Main Menu track:
          snd_BGM_Ausgabe.clip = Resources.Load<AudioClip>("Landing - Godmode");
          snd_BGM_Ausgabe.Play();
        }


        Panel_Mainmenu.SetActive(true);
        Panel_Credits.SetActive(false);
    }


    private void Update()
    {
        bool bool_ExitToMainmenu = MeineSteuerungsBelegung.SpielerSteuerung.ExitToMainmenu.WasPressedThisFrame(); //New Input System -- Eingabe wird aus der InputAction-Liste gelesen.

        if (bool_ExitToMainmenu == true)
        {
            OnClick_PanelMainmenu();
        }
    }
}