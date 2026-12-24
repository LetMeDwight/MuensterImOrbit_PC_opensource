using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script übernimmt denn Wert des Sliders bei Eingabe in die Audiosource-Volume und speichert diesen in einer 3BGMAudio.txt
public class Slider_BGMVolume : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource_BGMVolume;
    [SerializeField] private GameObject obj_Audiosource, obj_Slider;
    private Slider SliderValue; // "private" auch nur weil es zwar ein Slider ist, aber nur ein temporärer Slider für dieses Script alleine:




    private void Awake()
    {
        SliderValue = obj_Slider.GetComponent<Slider>();

        //Hier wird überprüt, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider3FloatDatei = SaveGame.Exists("3BGMAudio.txt");
        if (ExistiertEineSlider3FloatDatei == false)
        {
            SliderValue.value = 0.1f;
        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            SliderValue.value = SaveGame.Load<float>("3BGMAudio.txt");
            audiosource_BGMVolume.volume = SliderValue.value;
        }
    }


    // "Slidervol" ist die value vom Slider:
    public void SetVolume(float Slidervol)
    {
        // SAVING VALUE // - Speichert den gewechselten Wert sofort ein:
        SaveGame.Encode = false;
        SaveGame.Save<float>("3BGMAudio.txt", Slidervol);


        // INFO: Macht das dass audio auch wirklich aus ist und nicht nur leise weiter läuft!
        if (Slidervol > 0.01f)
        {
            audiosource_BGMVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_BGMVolume.volume = Slidervol;
        }
        else
        {
            audiosource_BGMVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_BGMVolume.volume = 0f;
        }
    }
}