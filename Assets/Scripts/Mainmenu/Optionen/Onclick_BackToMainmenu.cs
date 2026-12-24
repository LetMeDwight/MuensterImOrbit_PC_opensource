using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Deaktiviert das derzeitige Panel und Aktiviert das MainMenu-Panel.
public class Onclick_BackToMainmenu : MonoBehaviour
{
    [SerializeField] private GameObject DisableThis_Panel;
    private InputSystem_Actions MeineSteuerungsBelegung; //New Input System
    [SerializeField] private Button _MyButton; //Für die UI verdunklung beim ausführen-durch-Script
    [SerializeField] private GameObject Button_StartNewGame; //Muss Deaktiviert werden damit beim zurück wechseln zum hauptmenü der Start New Game Button wieder gehighlited ist (Wichtig für Gamepad Navigation)
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    private void Awake()
    {
        MeineSteuerungsBelegung = new InputSystem_Actions(); //New Input System
    }

    [SerializeField] private GameObject obj_UINavigationFirstButton;
    private void OnEnable()
    {
        MeineSteuerungsBelegung.Enable(); //New Input System

        EventSystem.current.SetSelectedGameObject(null); //EventSystem UI-Navigation (Auserwählter Button)
        EventSystem.current.SetSelectedGameObject(obj_UINavigationFirstButton);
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
            //Setze Farbe für das drücken des Buttons durch Script (Dekorativer Zweck)
            ColorBlock cb = _MyButton.colors;
            cb.normalColor = new Color(72f / 255f, 72f / 255f, 72f / 255f);
            _MyButton.colors = cb; //      R           G           B


            _Onclick_BackToMainmenu();
        }
    }


    public void _Onclick_BackToMainmenu()
    {
        _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _ButtonSound.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.075f, 0.15f, 0.1f);
        }

        StartCoroutine("VerzoegertesAusfuehren");
    }

    private IEnumerator VerzoegertesAusfuehren()
    {
        yield return new WaitForSecondsRealtime(0.3f);

        ColorBlock cb = _MyButton.colors;
        cb.normalColor = Color.white;
        _MyButton.colors = cb;

        DisableThis_Panel.SetActive(false);
        Button_StartNewGame.SetActive(true);
    }
}