using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Spielt einen Podcast-Ausschnitt ab und zeigt dabei einen Fortschrittsbalken an.
public class SprechstundeButtonVoiceline : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private GameObject _sliderOBJ;
    [SerializeField] private AudioSource _gameAudio, _ButtonSound;
    [SerializeField] private AudioClip ButtonAudioFile;



    public void _Onclick_ButtonSprechstundeButton()
    {
        if (!_gameAudio.isPlaying)
        {
            _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");  //Tasten-Click-Geräusch
            _ButtonSound.Play(); //Sound: "Click"

            //(ACHTUNG: Diese Audio ist nicht von der MIT-Lizenz betroffen!!) - info: Audio-Voiceclip aus dem Stabile Sprechstunde Podcast...
            _gameAudio.clip = Resources.Load<AudioClip>("voice_StabileSprechStunde");
            _gameAudio.Play();

            _sliderOBJ.SetActive(true);
        }
        else
        {
            _ButtonSound.clip = Resources.Load<AudioClip>("snd_KeyboardSound1");
            _ButtonSound.Play(); //Sound: "Click"

            _gameAudio.Stop();
        }


        bool HapticFeedback_Aktiv = false;
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt"); //Eine Speicherdatei die nur für das erlauben von Vibration zuständig ist. (Also die bloße existenz der Datei, nicht der Wert in ihr, falls sie überhaupt einen inneren Wert hat)
        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 0.3f, 0.1f);
        }
    }

    private void Update()
    { 
        
        //Erlaubt es den Slider zu fuellen, solange die Audio Aktiv ist:
        if (_gameAudio.isPlaying)
        { 
            // Max. SliderPunkte // Länge der Audio // multiplizieren mit einer stabilen Konstanten
            _slider.value = _slider.value + 400f / 47.8f * Time.deltaTime;
        }
        else
        { 
            //reset Slider Wert und Sichtbarkeit...
            _slider.value = 0;
            _sliderOBJ.SetActive(false);
        }
    }
}