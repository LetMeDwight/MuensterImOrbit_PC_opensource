using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script übernimmt denn Wert des Sliders bei Eingabe in die Audiosource-Volume und speichert diesen in einer 1ButtonAudio.txt
public class Slider_ButtonVolume : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource_ButtonVolume;
    [SerializeField] private GameObject obj_Audiosource, obj_Slider;
    private Slider SliderValue; // "private" auch nur weil es zwar ein Slider ist, aber nur ein temporärer Slider für dieses Script alleine:




    private void Awake()
    {
        SliderValue = obj_Slider.GetComponent<Slider>();

        //Hier wird überprüft, ob überhaupt eine GameSave Speicherdatei existiert:
        bool ExistiertEineSlider1FloatDatei = SaveGame.Exists("1ButtonAudio.txt");
        if (ExistiertEineSlider1FloatDatei == false)
        {
            SliderValue.value = 0.6f;
        }
        else
        {
            //Hier wird der Sliderwert eingetragen, aus der GameSaveSpeicherdatei:
            SaveGame.Encode = false;
            SliderValue.value = SaveGame.Load<float>("1ButtonAudio.txt");
            audiosource_ButtonVolume.volume = SliderValue.value;
        }
    }


    // "Slidervol" ist die value vom Slider:
    public void SetVolume(float Slidervol)
    {
        // SAVING VALUE // - Speichert den gewechselten Wert sofort ein:
        SaveGame.Encode = false;
        SaveGame.Save<float>("1ButtonAudio.txt", Slidervol);


        // INFO: Macht dass das Audio auch wirklich vollständig aus ist und nicht nur ganz leise, weil man die absolute Null mit dem Slider nicht erwischt.
        if (Slidervol > 0.01f)
        {
            audiosource_ButtonVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_ButtonVolume.volume = Slidervol;
        }
        else
        {
            audiosource_ButtonVolume = obj_Audiosource.GetComponent<AudioSource>();
            audiosource_ButtonVolume.volume = 0f;
        }
    }
}