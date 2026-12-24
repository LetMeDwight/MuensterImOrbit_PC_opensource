using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Script Beschreibung: Dieses Script wechselt zur Sieges-Musik + Sound-Effekt, lässt einen Du-hast-Gewonnen Text An/Aus blinken und lädt doe Hauptmenü Scene.
public class congratulationVerzoegerungMitText : MonoBehaviour
{
    [SerializeField] private GameObject obj_Text;
    [SerializeField] private AudioSource _FirstGameSound, _SecondGameSound, _BGMAudio;
    [SerializeField] private GameObject _HellPortal;



    private IEnumerator VerzoegertesEnde() //Beende das Spiel ein bischen verzögert:
    {
        _BGMAudio.Stop(); //Stoppe die BGM damit sie bei der EndingMusic nicht stört.

        _FirstGameSound.clip = Resources.Load<AudioClip>("snd_PlayerDied"); //Endboss ist gestorben Sound
        _FirstGameSound.Play();

        //(ACHTUNG: Diese Audio ist nicht von der MIT-Lizenz betroffen!!) - info: Die ikonische Melodie die bei Tommys Lehrreiche Lehrfilme immer am Ende seiner Videos damals kam.
        _SecondGameSound.clip = Resources.Load<AudioClip>("TrollwutEndingMusic");
        _SecondGameSound.Play();
        _HellPortal.SetActive(false);

        yield return new WaitForSecondsRealtime(0.7f);
        obj_Text.SetActive(true);
        yield return new WaitForSecondsRealtime(1.3f);
        obj_Text.SetActive(false);
        yield return new WaitForSecondsRealtime(0.7f);
        obj_Text.SetActive(true);
        yield return new WaitForSecondsRealtime(1.3f);
        obj_Text.SetActive(false);
        yield return new WaitForSecondsRealtime(0.7f);
        obj_Text.SetActive(true);
        yield return new WaitForSecondsRealtime(1.3f);
        obj_Text.SetActive(false);
        yield return new WaitForSecondsRealtime(0.7f);
        obj_Text.SetActive(true);
        yield return new WaitForSecondsRealtime(1.3f);
        obj_Text.SetActive(false);

        yield return new WaitForSecondsRealtime(0.85f);
        SceneManager.LoadScene(0); //Du hast alle Levels abgeschlossen!
    }
}