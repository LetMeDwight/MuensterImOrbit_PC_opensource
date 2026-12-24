using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Script Beschreibung: Lädt die Level-1 Scene und resetet den hervorgehobenen Button. 
public class OnclickStarteSpiel : MonoBehaviour
{
    [Header("Audio")]
    [Header("UI Navigation")]
    [SerializeField] private GameObject obj_UINavigationFirstButton; //Damit ist der Button in dieser Scene noch gemeint (Hauptmenü)
    [SerializeField] private AudioSource _Audiosource_Button;
    [SerializeField] private AudioClip ButtonAudioFile;




    private void OnEnable()
    {
        // Verzögert den Button setzen, damit das mit dem selected-UIElement auch wirklich funktioniert.
        StartCoroutine(SetFirstSelectedButton());
    }

    private void Start()
    {
        // Falls Start() zuerst aufgerufen wird (selected-UIElement auswählen).
        StartCoroutine(SetFirstSelectedButton());
    }

    private IEnumerator SetFirstSelectedButton()
    {
        yield return null; // warte einen Frame
        yield return new WaitForEndOfFrame(); // Nochmal weil, better safe than sorry...

        if (obj_UINavigationFirstButton != null && obj_UINavigationFirstButton.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null); // Resete das derzeitige Selected-UIElement.
            EventSystem.current.SetSelectedGameObject(obj_UINavigationFirstButton); // Setze den Button der hier im SerializedField angegeben ist, als Selected-UIElement.
        }
        else
        {
            Debug.LogWarning("UI-Navigation Button ist null oder nicht aktiv!");
        }
    }

    public void _Onclick_StarteNeuesSpiel()
    {
        _Audiosource_Button.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _Audiosource_Button.Play();

        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f); //Vibriere das Gamepad, wenn vibrieren erlaubt ist.
        }

        StartCoroutine(VerzoegertesAusfuehren());
    }

    private IEnumerator VerzoegertesAusfuehren()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        // Speicherstände löschen.
        SaveGame.Delete("LevelSpeicherstand.txt");
        SaveGame.Delete("GameCompleted.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime_FinalCopy.txt");

        SceneManager.LoadScene(1); // Lade Level1...
    }
}
