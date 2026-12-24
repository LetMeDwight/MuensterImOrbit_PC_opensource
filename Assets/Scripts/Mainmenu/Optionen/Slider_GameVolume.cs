using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script übernimmt denn Wert des Sliders bei Eingabe in die Audiosource-Volume und speichert diesen in einer 2GameAudio.txt
public class Slider_GameVolume : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource_GameVolume;
    [SerializeField] private GameObject obj_Audiosource, obj_Slider;
    private Slider SliderValue; // "private" auch nur weil es zwar ein Slider ist, aber nur ein temporärer Slider für dieses Script alleine:



    private void Awake()
    {
        SliderValue = obj_Slider.GetComponent<Slider>();


        //Hier wird überprüft, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider2FloatDatei = SaveGame.Exists("2GameAudio.txt");
        if (ExistiertEineSlider2FloatDatei == false)
        {
            SliderValue.value = 0.2f;
        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            SliderValue.value = SaveGame.Load<float>("2GameAudio.txt");
            audiosource_GameVolume.volume = SliderValue.value;
        }
    }
    

    // "Slidervol" ist die value vom Slider:
    public void SetVolume(float Slidervol)
    {
        // SAVING VALUE // - Speichert den gewechselten Wert sofort ein:
        SaveGame.Encode = false;
        SaveGame.Save<float>("2GameAudio.txt", Slidervol);


        // INFO: Macht das dass Audio auch wirklich aus ist und nicht nur leise weiter läuft!
        if (Slidervol > 0.01f)
        {
            audiosource_GameVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_GameVolume.volume = Slidervol;
        }
        else
        {
            audiosource_GameVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_GameVolume.volume = 0f;
        }
    }
}