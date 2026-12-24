using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// Script Beschreibung: Falls die Invader es schaffen sollten den Boden zu berühren ohne denn Spieler vorher zu töten, dann wird von hier ein "Game Over" ausgelöst.
public class ScreenBorder : MonoBehaviour
{
    [SerializeField] private AudioSource _GameSound;
    [SerializeField] private GameObject obj_TEXTGameOver;



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Invader")) //Invader Haben Boden berührt, GAME OVER!
        {
            _GameSound.clip = Resources.Load<AudioClip>("snd_InvaderLanding");
            _GameSound.Play();
            obj_TEXTGameOver.SetActive(true);

            StartCoroutine("VerzoegertesLevelRestart");
        }
    }

    private IEnumerator VerzoegertesLevelRestart() //Beende das Spiel ein bischen verzögert:
    {
        yield return new WaitForSecondsRealtime(2f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name); //Lädt (diese) Scene neu.
    }
}