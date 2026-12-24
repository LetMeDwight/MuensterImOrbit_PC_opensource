using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using BayatGames.SaveGameFree;

// Script Beschreibung: Lädt aus einer .txt Datei die Information (int), wo der Spieler das letzte mal aufgehört hat und lädt die dementsprechende Level-Scene.
public class OnclickLadeSpiel : MonoBehaviour
{
    [SerializeField] private AudioSource _Audiosource_Button;
    [SerializeField] private AudioClip ButtonAudioFile;




    public void _Onclick_LadeSpiel()
    {
        _Audiosource_Button.clip = Resources.Load<AudioClip>("snd_KeyboardSound2");
        _Audiosource_Button.Play();


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f);
        }

        StartCoroutine("VerzoegertesAusfuehren");
    }


    private IEnumerator VerzoegertesAusfuehren()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        bool ExistiertEinLevelSpeicherDatei = SaveGame.Exists("LevelSpeicherstand.txt");
        if (ExistiertEinLevelSpeicherDatei == true)
        {
            SaveGame.Encode = true;
            int ablagewert = SaveGame.Load<int>("LevelSpeicherstand.txt");
            bool hardcoremode_bool = SaveGame.Load<bool>("0HardcoreMode.txt");
            SaveGame.Encode = false;


            if (ablagewert < 10) //Falls der Spieler noch keinen Bosskampf erwarten muss (lvl10).
            {
                SceneManager.LoadScene(ablagewert);
            }
            else //Falls Doch Bosskampf, dann lade das jeweilige Level, bassierend ob der Hardcoremode aktiviert ist oder nicht.
            {
                if (hardcoremode_bool == true)
                {
                    SaveGame.Encode = true;
                    SaveGame.Save<int>("LevelSpeicherstand.txt", 11);
                    SaveGame.Encode = false;
                    SceneManager.LoadScene(11); //"11" = "Hardcore Bosslevel"
                }
                else
                {
                    SaveGame.Encode = true;
                    SaveGame.Save<int>("LevelSpeicherstand.txt", 10);
                    SaveGame.Encode = false;
                    SceneManager.LoadScene(10); //"10" = "Standard Bosslevel"
                }
            }
        }
        else
        {
            print("Keine Speicherstand-Datei zum laden gefunden!");
        }      
    }
}