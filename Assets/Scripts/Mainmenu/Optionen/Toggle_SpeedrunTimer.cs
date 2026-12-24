using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script reagiert auf den jeweiligen Status der SpeedrunTimer-Toggle und projeziert dementsprechend einen Speedrun-Timer links oben im Hauptmenü...
//... und ob es ein leerer roter Text "00:00:00:00", ein angefangener roter Text oder ein abgeschlossener grüner Text ist.
public class Toggle_SpeedrunTimer : MonoBehaviour
{
    [SerializeField] private Toggle SpeedrunTimer_toggle;
    [HideInInspector] public bool bool_SpeedrunTimer_Aktiv = false; //Das ist ein Einsehbarer Wert, der nicht Verschlüsselt sein muss (SaveGame.Encode = false)
    private bool AntiAutochange_IsOn = true;
    [SerializeField] private GameObject TextMitteilung_SpeedrunToggle;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    private void Awake()  //Andernfalls, Lade die Einstellung in der Datei.
    {

        bool ExistiertEinSpeedrunTimerAktivDatei = SaveGame.Exists("SpeedrunTimerAktiv.txt");
        if (ExistiertEinSpeedrunTimerAktivDatei == true)
        {
            SaveGame.Encode = true;
            bool_SpeedrunTimer_Aktiv = SaveGame.Load<bool>("SpeedrunTimerAktiv.txt");
            SaveGame.Encode = false;

        }
        else //Falls Datei nicht vorhanden, dann erstelle setzte die Toggle zu "false" und speichere diesen Wert.
        {
            bool_SpeedrunTimer_Aktiv = false;

            SaveGame.Encode = true;
            SaveGame.Save<bool>("SpeedrunTimerAktiv.txt", bool_SpeedrunTimer_Aktiv);
            SaveGame.Encode = false;
        }


        ShowcasingTheSpeedrunTimer_InTheMainmenu();
        StartCoroutine("VerzoegertesAusfuehren");
    }


    private void OnEnable() // WerteSetzung, Sobald das Inizialize Gameobject als OnEnabled zählt...
    {

        if (bool_SpeedrunTimer_Aktiv == true) //Allgemeine Regel, die unten auch noch überschrieben werden kann.
        {
            SpeedrunTimer_toggle.isOn = true;
        }
        else
        {
            SpeedrunTimer_toggle.isOn = false;
        }


        bool ExistiertEinLevelSpeicherstandDatei = SaveGame.Exists("LevelSpeicherstand.txt");
        if (ExistiertEinLevelSpeicherstandDatei == true)
        {

            SaveGame.Encode = true;
            int _LevelSpeicherstand = SaveGame.Load<int>("LevelSpeicherstand.txt");
            SaveGame.Encode = false;

            //Der SpeedrunTimer darf AUS-geschaltet werden, aber nicht mehr AN-geschaltet. - Solange der Spieler kein neues Spiel anfängt!
            if (_LevelSpeicherstand > 1)
            {

                if (bool_SpeedrunTimer_Aktiv == false)
                {

                    SpeedrunTimer_toggle.interactable = false; // Greyout the SpeedrunTimer-Toggle in OptionsPanel.
                    SpeedrunTimer_toggle.isOn = false;
                    TextMitteilung_SpeedrunToggle.SetActive(true);
                }
                else
                {
                    SpeedrunTimer_toggle.interactable = true;
                    TextMitteilung_SpeedrunToggle.SetActive(false);
                }
            }
            else
            {
                SpeedrunTimer_toggle.interactable = true;
                TextMitteilung_SpeedrunToggle.SetActive(false);
            }
        }

    }


    public void SpeedrunTimer_TogglePRESSED()
    {

        if (AntiAutochange_IsOn == false)
        {
            SaveGame.Encode = true;
            bool_SpeedrunTimer_Aktiv = SaveGame.Load<bool>("SpeedrunTimerAktiv.txt");
            SaveGame.Encode = false;

            if (bool_SpeedrunTimer_Aktiv == true)
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play(); //Sound: "Click"

                bool_SpeedrunTimer_Aktiv = false;

                _timerText.text = " ";
            }
            else
            {
                _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
                _ButtonSound.Play();

                bool_SpeedrunTimer_Aktiv = true;


                ShowcasingTheSpeedrunTimer_InTheMainmenu();
            }

            SaveGame.Encode = true;
            SaveGame.Save<bool>("SpeedrunTimerAktiv.txt", bool_SpeedrunTimer_Aktiv);
            SaveGame.Encode = false;


            bool HapticFeedback_Aktiv = false;
            HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
            if (HapticFeedback_Aktiv)
            {
                RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f);
            }
        }
    }


    private IEnumerator VerzoegertesAusfuehren() //Beende das Spiel ein bischen verzoegert:
    {
        yield return new WaitForSecondsRealtime(0.5f); // Eine verzoegerung, Damit die "Awake" Funktion den "IsOn" Wert der Toggle aendern kann, ohne das die Toggle das als Button Interaktion gleichzeitig betrachtet.
        AntiAutochange_IsOn = false;
    }




    //private int milliseconds, seconds, minutes, hours;
    [SerializeField] private GameObject obj_Timer;
    [SerializeField] private Text _timerText;

    public void ShowcasingTheSpeedrunTimer_InTheMainmenu() // Die Darstellung des Timers und was darin angezeigt wird.
    {

        if (bool_SpeedrunTimer_Aktiv == true)
        {
            //Erschaffe eine GameCompleted.txt, FALLS noch KEINE existiert:
            bool ExistiertEinGameCompletedDatei = SaveGame.Exists("GameCompleted.txt");
            if (!ExistiertEinGameCompletedDatei)
            {
                SaveGame.Encode = true;
                SaveGame.Save<bool>("GameCompleted.txt", false);
                SaveGame.Encode = false;
            }

            SaveGame.Encode = true;
            bool bool_GameCompleted = SaveGame.Load<bool>("GameCompleted.txt"); //Prüft später unten, ob das Spiel schon "completed" wurde...
            SaveGame.Encode = false;


            //Versuche es garnicht erst mit "ProjeziereText_MitGewonnenAngaben", falls keine SavedTime.txt existiert!
            bool ExistiertEinSpeedrunTimer_SavedTime_FinalCopyDatei = SaveGame.Exists("SpeedrunTimer_SavedTime_FinalCopy.txt");
            if (ExistiertEinSpeedrunTimer_SavedTime_FinalCopyDatei == true && bool_GameCompleted == true)
            {

                ProjeziereText_MitGewonnenAngaben(); //falls JA, Projeziere die Gewonnen-Angabe im Mainmenu.
            }

            ProjeziereLeerenSpeedrunWert();
        }
    }


    public void ProjeziereLeerenSpeedrunWert()
    {

        SaveGame.Encode = true;
        bool bool_GameCompleted = SaveGame.Load<bool>("GameCompleted.txt"); //Prüft später unten, ob das Spiel schon "completed" wurde...
        SaveGame.Encode = false;

        if (bool_GameCompleted == false && bool_SpeedrunTimer_Aktiv == true) //falls NEIN, Projeziere nur 00:00:00:00 - um zu zeigen das SpeedrunTimer zwar Aktiv ist, aber das spiel noch nicht durchgespielt wurde.
        {

            SaveGame.Encode = true;
            float float_SavedTime = SaveGame.Load<float>("SpeedrunTimer_SavedTime.txt"); //"SpeedrunTimer_SavedTime_FinalCopy.txt" ist das zusammengerechnete Ergebnis wenn Level 10 oder 11 gewonnen wurde.
            SaveGame.Encode = false;


            // Maximalzeit berechnen für 99:59:59:99
            float maxHours = 99f;
            float maxMinutes = 59f;
            float maxSeconds = 59f;
            float maxHundredths = 99f;

            float maxTotalSeconds = maxHours * 3600f + maxMinutes * 60f + maxSeconds + (maxHundredths / 100f);

            if (float_SavedTime > maxTotalSeconds)
            {
                float_SavedTime = maxTotalSeconds;
            }

            int hours = Mathf.FloorToInt(float_SavedTime / 3600f);
            int minutes = Mathf.FloorToInt((float_SavedTime / 60f) % 60);
            int seconds = Mathf.FloorToInt(float_SavedTime % 60f);
            int hundredths = Mathf.FloorToInt((float_SavedTime * 100f) % 100f);

            if (hours > 99) hours = 99; // Sicherheit, falls float_SavedTime knapp darüber liegt


            bool isHardcoreA = false;
            if (SaveGame.Exists("0HardcoreMode.txt"))
            {
                SaveGame.Encode = true;
                isHardcoreA = SaveGame.Load<bool>("0HardcoreMode.txt");
                SaveGame.Encode = false;
            }

            string formattedTime = $"{hours:D2}:{minutes:D2}:{seconds:D2}:{hundredths:D2}";

            if (isHardcoreA)
            {
                formattedTime = "E  " + formattedTime;
            }

            _timerText.color = Color.red;
            _timerText.text = formattedTime;
        }
    }


    private void ProjeziereText_MitGewonnenAngaben() // Wird 2x verwendet.
    {

        SaveGame.Encode = true;
        float float_SavedTime = SaveGame.Load<float>("SpeedrunTimer_SavedTime_FinalCopy.txt"); //"SpeedrunTimer_SavedTime_FinalCopy.txt" ist das zusammengerechnete Ergebnis wenn Level 10 oder 11 gewonnen wurde.
        SaveGame.Encode = false;


        // Maximalzeit berechnen für 99:59:59:99
        float maxHours = 99f;
        float maxMinutes = 59f;
        float maxSeconds = 59f;
        float maxHundredths = 99f;

        float maxTotalSeconds = maxHours * 3600f + maxMinutes * 60f + maxSeconds + (maxHundredths / 100f);

        if (float_SavedTime > maxTotalSeconds)
        {
            float_SavedTime = maxTotalSeconds;
        }

        int hours = Mathf.FloorToInt(float_SavedTime / 3600f);
        int minutes = Mathf.FloorToInt((float_SavedTime / 60f) % 60);
        int seconds = Mathf.FloorToInt(float_SavedTime % 60f);
        int hundredths = Mathf.FloorToInt((float_SavedTime * 100f) % 100f);

        if (hours > 99) hours = 99; // Sicherheit, falls float_SavedTime knapp darüber liegt


        bool isHardcoreB = false;
        if (SaveGame.Exists("0HardcoreMode.txt"))
        {
            SaveGame.Encode = true;
            isHardcoreB = SaveGame.Load<bool>("0HardcoreMode.txt");
            SaveGame.Encode = false;
        }

        string formattedTime = $"{hours:D2}:{minutes:D2}:{seconds:D2}:{hundredths:D2}";

        if (isHardcoreB)
        {
            formattedTime = "E  " + formattedTime;
        }

        _timerText.color = Color.green;
        _timerText.text = formattedTime; //Ausgabe in den Text: (Echte Gewonnen Werte)
    }
}