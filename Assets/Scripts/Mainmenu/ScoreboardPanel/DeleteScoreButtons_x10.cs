using BayatGames.SaveGameFree;
using System.Collections.Generic;
using UnityEngine;

// Script Beschreibung: Löscht den jeweiligen Scoreboard-Eintrag neben dem gedrückten roten X-Button des jeweiligen Scores und lässt das Gamepad vibrieren falls es etwas zum löschen gab. 
public class DeleteScoreButtons_x10 : MonoBehaviour
{
    [SerializeField] private int scoreIndexToDelete; // 0 bis 9
    [SerializeField] private InitializeHighscorePanel_OnActive InitializeHighscorePanel_OnActiveSCRIPT;
    private bool HapticFeedback_Aktiv = true;
    [SerializeField] private AudioSource _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    private void Start()
    {
        SaveGame.Encode = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
    }

    public void OnClick_DeleteThisScore()
    {
        if (InitializeHighscorePanel_OnActiveSCRIPT == null)
        {
            Debug.LogWarning("InitializeHighscorePanel_OnActiveSCRIPT ist nicht gesetzt!");
            return;
        }

        // Lade die aktuelle Highscore Liste aus dem Script.
        // Falls nicht, lade sie hier nochmal:
        List<float> highscoreList = GetCurrentHighscoreList();

        bool existiertScoreVorLoeschen = false;

        //Diese 2 if mit "existiertScoreVorLoeschen" dient dazu nur das Gamepad zu vibrieren wenn auch wirklich etwas zu löschen da war und lässt das Gamepad NICHT vibrieren wenn der jeweilige Eintrag noch Leer ist.
        // Existiert eine HighscoreListe?  &&  Ist der Zu-löschende-Score mindestens 0?  &&  Und Ist der Zu-löschende-Score kleiner als die maximalen Eintragemöglichkeiten der Liste?
        if (highscoreList != null && scoreIndexToDelete >= 0 && scoreIndexToDelete < highscoreList.Count)
        {
            if (highscoreList[scoreIndexToDelete] > 0f)
            {
                existiertScoreVorLoeschen = true;
            }
        }

        _ButtonSound.clip = ButtonAudioFile; //make a Button sound
        _ButtonSound.Play();

        // Wenn Haptic Feedback aktiv und Score-Eintrag vorhanden, vibrieren:
        if (HapticFeedback_Aktiv && existiertScoreVorLoeschen)
        {
            RumbleManager.instance.RumblePulse(0.2f, 0.75f, 0.9f);
        }

        // Dann den Score löschen:
        InitializeHighscorePanel_OnActiveSCRIPT.DeleteScoreAtIndex(scoreIndexToDelete);
    }

    private List<float> GetCurrentHighscoreList()
    {
        // Versuche die Highscore Liste aus SaveGame zu laden
        if (!SaveGame.Exists("Top10Highscores.txt")) return null;

        SaveGame.Encode = true;
        List<float> list = SaveGame.Load<List<float>>("Top10Highscores.txt");
        SaveGame.Encode = false;
        return list;
    }
}
