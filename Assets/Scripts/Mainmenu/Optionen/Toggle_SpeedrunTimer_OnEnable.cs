using UnityEngine;
using UnityEngine.UI;
using BayatGames.SaveGameFree;

// Script Beschreibung: Dieses Script kümmert sich nur um die optische darstellung der SpeedrunTimer-Toggle beim öffnen des Option-Panels.
// Es regelt nur ob ein Haken bereits in der Toggle dargestellt werden muss und ob die Toggle ausgegraut werden muss falls der Level-Speicherstand größer als "1" ist.
public class Toggle_SpeedrunTimer_OnEnable : MonoBehaviour
{
    [SerializeField] private Toggle_SpeedrunTimer Toggle_SpeedrunTimerSCRIPT;
    [SerializeField] private Toggle _SpeedrunTimer_toggle;
    [SerializeField] private GameObject TextMitteilung_SpeedrunToggle;



    //Erste optische Darstellung nach aktivierung des Option-Panels
    private void OnEnable()
    {

        //Auslesen des gespeicherten Wertes und das Anwenden in die UI Toggle "Speedrun Timer":
        if (Toggle_SpeedrunTimerSCRIPT.bool_SpeedrunTimer_Aktiv == true)
        {
            _SpeedrunTimer_toggle.isOn = true;
        }
        else
        {
            _SpeedrunTimer_toggle.isOn = false;
        }


        bool ExistiertEinLevelSpeicherstandDatei = SaveGame.Exists("LevelSpeicherstand.txt");
        if (ExistiertEinLevelSpeicherstandDatei == true)
        {
            SaveGame.Encode = true;
            int _LevelSpeicherstand = SaveGame.Load<int>("LevelSpeicherstand.txt");
            SaveGame.Encode = false;


            // Der SpeedrunTimer darf jederzeit AUS-geschaltet werden, aber nicht mehr Ein-geschalten, nach dem Level 1 erfolgreich abgeschlossen wurde. (Damit der Spieler nicht denn Speedrun Timer mitten im Spiel erst einschaltet und schummelt).
            if (_LevelSpeicherstand > 1)
            {

                if (Toggle_SpeedrunTimerSCRIPT.bool_SpeedrunTimer_Aktiv == false)
                {

                    _SpeedrunTimer_toggle.interactable = false; // Ausgrauen des SpeedrunTimer-Toggles im OptionsPanel.
                    _SpeedrunTimer_toggle.isOn = false;
                    TextMitteilung_SpeedrunToggle.SetActive(true);
                }
                else
                {
                    _SpeedrunTimer_toggle.interactable = true;
                    TextMitteilung_SpeedrunToggle.SetActive(false);
                }
            }
            else
            {
                _SpeedrunTimer_toggle.interactable = true;
                TextMitteilung_SpeedrunToggle.SetActive(false);
            }

        }
        else
        {
            _SpeedrunTimer_toggle.interactable = true;
            TextMitteilung_SpeedrunToggle.SetActive(false);
        }

    }
}