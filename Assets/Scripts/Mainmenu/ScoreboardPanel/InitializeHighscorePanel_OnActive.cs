using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Aktuallisiert und Enabled das Highscore-Panel und prüft ob eine neue Highscore-Zeit abgeschlossen wurde.
public class InitializeHighscorePanel_OnActive : MonoBehaviour
{
    [SerializeField] private Text[] text_Top10Highscores_Array;  // UI-Texte für die 10 Highscore-Plätze
    private List<float> highscoreList = new List<float>();  // Gespeicherte Zeiten (Normaler Modus)
    private List<bool> hardcoreModeList = new List<bool>(); // Gespeicherte Zeiten (Hardcore Modus bzw. "Expert Mode")
    private int newScoreIndex = -1;




    private void Awake()
    {
        // Highscores laden und direkt im UI anzeigen
        LoadHighscores();
        UpdateUI();
    }


    // Lädt die gespeicherten Highscores und sortiert direkt eine neue Zeit ein, falls eine vorhanden ist:
    private void LoadHighscores()
    {
        // Gespeicherte Zeiten und Hardcore-Infos aus den Dateien holen
        if (SaveGame.Exists("Top10Highscores.txt"))
        {
            SaveGame.Encode = true;
            highscoreList = SaveGame.Load<List<float>>("Top10Highscores.txt");
            SaveGame.Encode = false;
        }

        if (SaveGame.Exists("Top10Highscores_HardcoremodeBoolArray.txt"))
        {
            SaveGame.Encode = true;
            hardcoreModeList = SaveGame.Load<List<bool>>("Top10Highscores_HardcoremodeBoolArray.txt");
            SaveGame.Encode = false;
        }

        // Sicherstellen, dass beide Listen (Zeiten und Expert-Status) gleich lang sind, falls mal was aus dem Takt geraten ist
        while (hardcoreModeList.Count < highscoreList.Count)
            hardcoreModeList.Add(false);

        while (hardcoreModeList.Count > highscoreList.Count)
            hardcoreModeList.RemoveAt(hardcoreModeList.Count - 1);

        // Prüfen, ob ein neuer abgeschlossener Run gespeichert wurde:
        if (SaveGame.Exists("SpeedrunTimer_SavedTime_FinalCopy.txt"))
        {
            SaveGame.Encode = true;
            float newTime = SaveGame.Load<float>("SpeedrunTimer_SavedTime_FinalCopy.txt");
            SaveGame.Encode = false;

            // Nur eintragen, wenn genau diese Zeit nicht schon in der Liste steht
            if (!highscoreList.Contains(newTime))
            {
                // Nachschauen, ob der Run im Expert/Hardcore-Modus gespielt wurde:
                bool isHardcore = false;
                if (SaveGame.Exists("0HardcoreMode.txt"))
                {
                    SaveGame.Encode = true;
                    isHardcore = SaveGame.Load<bool>("0HardcoreMode.txt");
                    SaveGame.Encode = false;
                }

                // Passenden Platz in der Liste suchen (schnellere Zeit = weiter oben)
                int insertIndex = highscoreList.FindIndex(score => newTime < score);
                if (insertIndex == -1)
                {
                    // Langsamer als die bisherigen Zeiten: hinten anhängen oder Platz 10 ersetzen
                    if (highscoreList.Count < 10)
                    {
                        highscoreList.Add(newTime);
                        hardcoreModeList.Add(isHardcore); 
                        newScoreIndex = highscoreList.Count - 1;
                    }
                    else
                    {
                        highscoreList[9] = newTime;
                        hardcoreModeList[9] = isHardcore;
                        newScoreIndex = 9;
                    }
                }
                else
                {
                    // An der besseren Stelle einfügen und alles über Platz 10 rauswerfen
                    highscoreList.Insert(insertIndex, newTime);
                    hardcoreModeList.Insert(insertIndex, isHardcore);
                    newScoreIndex = insertIndex;

                    if (highscoreList.Count > 10)
                    {
                        highscoreList.RemoveAt(10);
                        hardcoreModeList.RemoveAt(10);
                    }
                }

                SaveHighscores();
            }
        }
    }


    // Speichert beide Highscore-Listen verschlüsselt ab:
    private void SaveHighscores()
    {
        SaveGame.Encode = true;
        SaveGame.Save("Top10Highscores.txt", highscoreList);
        SaveGame.Save("Top10Highscores_HardcoremodeBoolArray.txt", hardcoreModeList);
        SaveGame.Encode = false;
    }


    private string FormatTime(float timeInSeconds)
    {
        // Sekunden in Stunden, Minuten, Sekunden und Hundertstel umrechnen
        int hours = Mathf.FloorToInt(timeInSeconds / 3600f);
        int minutes = Mathf.FloorToInt((timeInSeconds % 3600f) / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int hundredths = Mathf.FloorToInt((timeInSeconds * 100f) % 100f);

        // Format: Stunden:Minuten:Sekunden:Hundertstel
        return string.Format("{0:00}:{1:00}:{2:00}:{3:00}", hours, minutes, seconds, hundredths);
    }

    // Aktualisiert alle 10 Textzeilen im Highscore-Panel
    public void UpdateUI()
    {
        for (int i = 0; i < text_Top10Highscores_Array.Length; i++)
        {
            if (i < highscoreList.Count)
            {
                // Bei Expert-Mode Zeiten wird ein "E" davor gesetzt und die Zeit lesbar formatiert.
                string prefix = (i < hardcoreModeList.Count && hardcoreModeList[i]) ? "E " : "  ";
                string timeText = prefix + FormatTime(highscoreList[i]);

                // Platz eintragen und den frisch erreichten Score grün einfärben.
                text_Top10Highscores_Array[i].text = "#" + (i + 1) + "  " + timeText;
                text_Top10Highscores_Array[i].color = (i == newScoreIndex) ? Color.green : Color.white;
            }
            else
            {
                // Freie Plätze ohne gespeicherte Zeit als leer anzeigen.
                text_Top10Highscores_Array[i].text = "#" + (i + 1) + "  <none>";
                text_Top10Highscores_Array[i].color = Color.white;
            }
        }
    }


// Löscht einen Eintrag (Zeit und Expert-Status), speichert die Änderung und aktualisiert direkt das UI:
    public void DeleteScoreAtIndex(int index)
    {
        if (index >= 0 && index < highscoreList.Count)
        {
            // Grüne Markierung anpassen, falls der neue Score selbst gelöscht wird oder nach oben rutscht
            if (index == newScoreIndex)
            {
                newScoreIndex = -1;
            }
            else if (index < newScoreIndex)
            {
                newScoreIndex--;
            }

            // Eintrag aus Normalen und Expert Score entfernen und Änderung speichern
            highscoreList.RemoveAt(index);
            if (index < hardcoreModeList.Count)
            {
                hardcoreModeList.RemoveAt(index);
            }

            SaveHighscores();
            UpdateUI();
        }
    }


    public void ForceReloadHighscores()  //Wird für "DEV_Cheat10Scores.cs" gebraucht und dient für zukünftiges testen des Scoreboards ohne alles selber erspielen zu müssen als Entwickler oder Spieletester.
    {
        newScoreIndex = -1;
        LoadHighscores();
        UpdateUI();
    }
}