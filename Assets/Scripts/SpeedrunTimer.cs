using BayatGames.SaveGameFree;
using UnityEngine;
using UnityEngine.UI;

// Script Beschreibung: Das Hauptscript das für die Zählung der Zeit des Speedrun-Timers zuständig ist und das ganze in einem Intervall auf die Festplatte speichert.
public class SpeedrunTimer : MonoBehaviour
{
    [HideInInspector] public bool bool_SpeedrunTimer_Aktiv = false;
    [HideInInspector] public float float_CurrentTime = 0f, float_SavedTime;
    private int milliseconds, seconds, minutes, hours;
    private Text _timerText;
    private float startTime;
    [SerializeField] private GameObject obj_Timer;
    [HideInInspector] public bool PausiereDennTimer;
    private float SpeedrunSekundenBackupTimer = 0f;




    private void Awake()
    {
        bool ExistiertEinSpeedrunTimerAktivDatei = SaveGame.Exists("SpeedrunTimerAktiv.txt");
        if (ExistiertEinSpeedrunTimerAktivDatei == true)
        {
            SaveGame.Encode = true;
            bool_SpeedrunTimer_Aktiv = SaveGame.Load<bool>("SpeedrunTimerAktiv.txt"); //Weil manche Scripts wissen wollen, ob Speedrun Aktiv ist und das man es von hier einlesen kann.
            SaveGame.Encode = false;
        }


        if (bool_SpeedrunTimer_Aktiv == false) //Deaktiviert dieses Script, bevor private void Start eine chance hat, falls der SpeedrunTimer nicht aktiv ist und deaktiviert auch den UI Text.
        {
            obj_Timer.SetActive(false);
        }
        else
        {
            startTime = Time.time; // startTime macht das dass Zeitsystem dieses Spieles nicht durch verstellen der Uhrzeit vom Handy oder vom Computer manipulliert werden kann.
        }
    }

    private void Start()
    {
        PausiereDennTimer = false; // Der Timer darf weiter gehen.
        _timerText = GetComponent<Text>();//Weil der Text im selben Gameobject wie dieses Script ist, daher auch kein Serialize Field.


        bool ExistiertEinSpeedrunTimer_SavedTimeDatei = SaveGame.Exists("SpeedrunTimer_SavedTime.txt");

        if (ExistiertEinSpeedrunTimer_SavedTimeDatei == true) //Lade letzten float-Wert um dort auch weiter zu machen.
        {
            SaveGame.Encode = true;
            float_SavedTime = SaveGame.Load<float>("SpeedrunTimer_SavedTime.txt");
            SaveGame.Encode = false;
        }
        else //Ueberschreibe SavedTime-Datei mit neuem Wert: "0f", weil wir im Fall von Level 1 anscheinend von Vorne anfangen.
        {
            float_SavedTime = 0f; //Reset des Float Wertes, weil wir bei Level 1 anfangen.

            SaveGame.Encode = true;
            SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", float_SavedTime);
            SaveGame.Encode = false;
        }
    }


    private void Update()
    {
        if (bool_SpeedrunTimer_Aktiv)
        {
            //Speichert den Speedruntimer Permanent in jeder Sekunde, um externes Ausschalten vorzubeugen.
            SpeedrunSekundenBackupTimer += Time.deltaTime;
            if (SpeedrunSekundenBackupTimer > 6.7361f) // "6.7361" entspricht die Zeit die es braucht, bevor wieder ein TimerBackup passiert - Schoen krum die Zahl das es schwer zum einschätzen ist.
            {
                SaveGame.Encode = true;
                SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", float_CurrentTime); //Speichere den Wert beim Sieg, damit der Spieler nicht später ständig lvl10 neustarten kann um seinen Speedruntimer wert zu verbessern, ohne die vorherigen Level neu zu spielen. (SpeedrunTimer abuse verhinderung).
                SaveGame.Encode = false;

                SpeedrunSekundenBackupTimer = 0f;
            }

            // Berechnet die verstrichene Zeit seit Spielstart, unabhängig von der Systemzeit
            if (PausiereDennTimer == false)
            {
                float_CurrentTime = Time.time - startTime + float_SavedTime;
            }

            // Berechnet die Stunden, Minuten, Sekunden und Millisekunden
            hours = Mathf.FloorToInt((float_CurrentTime / (60f * 60f)) % 24); // 1 Stunde = 60 min * 60 sek
            minutes = Mathf.FloorToInt((float_CurrentTime / 60f) % 60); // 1 Minute = 60 Sekunden
            seconds = Mathf.FloorToInt(float_CurrentTime % 60f); // Restliche Sekunden
            milliseconds = Mathf.FloorToInt((float_CurrentTime * 100f) % 100f); // Millisekunden (2 Stellen)


            //// Wenn Stunden und Minuten noch nicht erreicht sind, zeige nur Sekunden und Millisekunden an:
            if (hours == 0 && minutes == 0)
            {
                string formattedTime = "      "; // 6 Leerzeichen vor dem Text

                formattedTime += $"{seconds:D2}:{milliseconds:D2}"; // Format: "Sekunden:Millisekunden"

                _timerText.text = formattedTime;
            }
            else if (hours == 0) //// Wenn nur Stunden noch nicht erreicht sind, zeige Minuten:Sekunden:Millisekunden an:
            {
                string formattedTime = "    "; // 4 Leerzeichen vor dem Text  
                formattedTime += $"{minutes:D2}:{seconds:D2}:{milliseconds:D2}";

                _timerText.text = formattedTime;
            }
            else //// Andernfalls, zeige Stunden:Minuten:Sekunden:Millisekunden an:
            {
                string formattedTime = "  "; // 2 Leerzeichen vor dem Text
                formattedTime += $"{hours:D2}:{minutes:D2}:{seconds:D2}:{milliseconds:D2}";

                _timerText.text = formattedTime;
            }
        }
    }
}