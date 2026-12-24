using UnityEngine;
using BayatGames.SaveGameFree;

// Script Beschreibung: Lege fest wie laut Button-Audio, Game-Audio und BGM-Audio sein soll beim Start eines Levels.
public class InitializeAll3AudiosAtStart : MonoBehaviour
{
    [SerializeField] private AudioSource ButtonAudioSource, BGMAudioSource, GameAudioSource1, GameAudioSource2, GameAudioSource3;



    private void Awake()
    {
        #region BUTTON_AUDIO_SOURCE
        //Hier wird überprüft, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider1FloatDatei = SaveGame.Exists("1ButtonAudio.txt");
        if (ExistiertEineSlider1FloatDatei == false)
        {
            ButtonAudioSource.volume = 0.6f;

        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            ButtonAudioSource.volume = SaveGame.Load<float>("1ButtonAudio.txt");
        }
        #endregion


        #region GAME_AUDIO_SOURCE
        //Hier wird überprüft, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider2FloatDatei = SaveGame.Exists("2GameAudio.txt");
        if (ExistiertEineSlider2FloatDatei == false)
        {
            GameAudioSource1.volume = 0.2f;
            GameAudioSource2.volume = 0.2f;
            GameAudioSource3.volume = 0.2f;

        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            GameAudioSource1.volume = SaveGame.Load<float>("2GameAudio.txt");
            GameAudioSource2.volume = SaveGame.Load<float>("2GameAudio.txt");
            GameAudioSource3.volume = SaveGame.Load<float>("2GameAudio.txt");
        }
        #endregion


        #region BGM_AUDIO_SOURCE
        //Hier wird überprüft, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider3FloatDatei = SaveGame.Exists("3BGMAudio.txt");
        if (ExistiertEineSlider3FloatDatei == false)
        {
            BGMAudioSource.volume = 0.1f;

        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            BGMAudioSource.volume = SaveGame.Load<float>("3BGMAudio.txt");
        }
        #endregion


        #region Player_Movement_Speed
        bool ExistiertEineSlider1IntDatei = SaveGame.Exists("4PlayerMovementSpeed.txt");
        if (ExistiertEineSlider1IntDatei == false)
        {
            //Setze Standardwert, falls keine Datei existiert:
            SaveGame.Encode = false;
            SaveGame.Save<float>("4PlayerMovementSpeed.txt", 3f);
        }
        #endregion
    }
}