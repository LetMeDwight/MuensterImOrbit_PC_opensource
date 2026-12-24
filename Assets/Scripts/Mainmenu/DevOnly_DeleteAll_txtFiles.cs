using BayatGames.SaveGameFree;
using UnityEngine;

// Script Beschreibung: Entwicklerwerkzeug zum ausradieren sämtlicher .txt Dateien die existieren oder existieren könnten.
public class DevOnly_DeleteAll_txtFiles : MonoBehaviour
{
    // "DevOnly" Funktionen sind nur dazu da, die Arbeit für den Entwickler und Spieletester zu erleichtern und ist nicht für denn Spieler gedacht!
    // Das hier soll sicherheitshalber alles an Speicher-Dateien löschen um sicher zu gehen das es keine veralteten Variablen darin gibt.



    public void OnClick_DeleteAll_TXTfiles()
    {
        SaveGame.Delete("0HardcoreMode.txt");
        SaveGame.Delete("GameCompleted.txt");
        SaveGame.Delete("LevelSpeicherstand.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime.txt");
        SaveGame.Delete("SpeedrunTimer_SavedTime_FinalCopy.txt");
        SaveGame.Delete("SpeedrunTimerAktiv.txt");
        SaveGame.Delete("Top10Highscores.txt");
        
        SaveGame.Delete("1ButtonAudio.txt");
        SaveGame.Delete("2GameAudio.txt");
        SaveGame.Delete("3BGMAudio.txt");
        SaveGame.Delete("4PlayerMovementSpeed.txt");
        SaveGame.Delete("HapticFeedbackEnabled.txt");
    }
}