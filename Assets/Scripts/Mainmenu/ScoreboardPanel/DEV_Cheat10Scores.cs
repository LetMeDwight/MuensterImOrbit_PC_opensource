using UnityEngine;
using System.Collections.Generic;
using BayatGames.SaveGameFree;

// Script Beschreibung: Cheatet und speichert 10 Werte für das Highscore-Board dessen einziger nutzen der ausfüllung des Highscore-Boards ist für Test-Zwecke.
public class DEV_Cheat10Scores : MonoBehaviour
{ 
    // "DevOnly" Funktionen sind nur dazu da, die Arbeit für den Entwickler und Spieletester zu erleichtern und ist nicht für denn Spieler gedacht!

    [Header("Optionen")]
    [SerializeField] private bool Realistische_Werte = false; // Diese Toggle ist vom Inspektor einsehbar und der Wert dient für realistische Werte die man von einem Spieler eher vermuten würde.

    [SerializeField] private InitializeHighscorePanel_OnActive InitializeHighscorePanel_OnActiveSCRIPT; // Für direktes UI-Update.




    private void Start()
    {
        if (InitializeHighscorePanel_OnActiveSCRIPT == null)
        {
            Debug.LogWarning("DEV_Cheat10Scores: Kein Highscore-Panel zugewiesen.");
        }
    }

    
    public void OnClick_Cheat10RandomScores()  // Diese Funktion mit einem UI-Button verbinden.
    {
        List<float> randomScores = new List<float>();

        for (int i = 0; i < 10; i++)
        {
            float randomTime;

            if (Realistische_Werte)
            {
                // Realistische Speedrun-Zeit: maximal 00:01:59:99 = 119.99 Sekunden
                randomTime = Random.Range(20f, 119.99f); // Optional: Untergrenze 20 Sekunden
            }
            else
            {
                // Volle Range: 99:59:59:99 = 359999.99 Sekunden
                randomTime = Random.Range(0f, 359999.99f);
            }

            randomScores.Add(randomTime);
        }

        randomScores.Sort();

        SaveGame.Encode = true;
        SaveGame.Save("Top10Highscores.txt", randomScores);
        SaveGame.Encode = false;

        Debug.Log("DEV_Cheat10Scores: 10 " + (Realistische_Werte ? "realistische" : "zufällige") + " Highscores generiert und gespeichert.");

        if (InitializeHighscorePanel_OnActiveSCRIPT != null)
        {
            InitializeHighscorePanel_OnActiveSCRIPT.ForceReloadHighscores();
        }
    }
}