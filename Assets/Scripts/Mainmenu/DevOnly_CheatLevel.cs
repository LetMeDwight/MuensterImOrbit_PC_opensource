using BayatGames.SaveGameFree;
using UnityEngine;

// Script Beschreibung: Entwicklerwerkzeug zum schnellen ercheaten von Level 10 (10 reicht aus weil es größer als 9 sein muss...
//...egal ob für Endboss lvl-10 oder ExpertMode Endboss lvl-11)
public class DevOnly_CheatLevel : MonoBehaviour
{
    // "DevOnly" Funktionen sind nur dazu da, die Arbeit für den Entwickler und Spieletester zu erleichtern und ist nicht für denn Spieler gedacht!


    public void OnClick_CheatLevel()
    {
        print("Level10 wurde ercheatet.");

        SaveGame.Encode = true;
        SaveGame.Save<int>("LevelSpeicherstand.txt", 10);
        SaveGame.Encode = false;
    }
}