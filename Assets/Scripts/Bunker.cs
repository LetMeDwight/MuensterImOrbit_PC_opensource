using UnityEngine;
using System.Collections;
using BayatGames.SaveGameFree;

// Script Beschreibung: Bunker sind die aufgeklappten Bücher die die Schüsse von Spieler und Invaders abhalten, aber durch jeden Schuss egal ob Spieler oder Invaders, schaden davon trägt.
public class Bunker : MonoBehaviour
{
    [SerializeField] private Sprite[] spr_Bunker;
    private SpriteRenderer BunkerImageComponent;
    private int BunkerHP = 130;
    [SerializeField] private AudioSource _GameSound;
    private BoxCollider2D _boxcollider2d;
    public Player PlayerSCRIPT;
    private bool HapticFeedback_Aktiv = true;



    private void Start()
    {
        BunkerImageComponent = GetComponent<SpriteRenderer>();
        _boxcollider2d = GetComponent<BoxCollider2D>();


        // Hardcore Mode Bunker vorbeschädigung:
        SaveGame.Encode = true;
        bool hardcoremode_bool = SaveGame.Load<bool>("0HardcoreMode.txt");
        SaveGame.Encode = false;

        if (hardcoremode_bool == true)
        {
            // Bunker werden vorbeschädigt, damit es für Hardcore-Mode schwerer ist
            BunkerHP = 40;
            BunkerImageComponent.sprite = spr_Bunker[1];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Zerstört die Bunker, sobald die Invader tief genug sind:
        if (other.gameObject.layer == LayerMask.NameToLayer("Invader"))
        {
            BunkerImageComponent.enabled = false;
            _GameSound.clip = Resources.Load<AudioClip>("snd_BunkerDestroyed");
            _GameSound.Play();
            _boxcollider2d.enabled = false;
        }

        // (Beschädigt) den jeweiligen Bunker bei jedem getroffenen Invader-Schuss:
        // Die Interaktion und HP-Reduzierung ist auf das jeweilige Gameobjekt bezogen, wo dieses Script enthalten ist.
        if (other.gameObject.layer == LayerMask.NameToLayer("Missle") || other.gameObject.layer == LayerMask.NameToLayer("Laser"))
        {
            if (HapticFeedback_Aktiv == true && other.gameObject.layer == LayerMask.NameToLayer("Laser"))
            {
                PlayerSCRIPT.StartCoroutine("Vibrate__Invader_and_Book"); //Ruft die Vibrierungsfunktion von "Player.cs" auf, die genau die richtige art vibration für Invader und Bunker hat. 
            }


            BunkerHP = BunkerHP - 10; //Der entstandene Schaden durch den Schuss des Spielers oder des Invaders

            switch (BunkerHP)
            {
                case 70:
                    BunkerImageComponent.sprite = spr_Bunker[0]; //Medium Damaged Bunker
                    break;
                case 30:
                    BunkerImageComponent.sprite = spr_Bunker[1]; //Hard Damaged Bunker
                    break;
                case 0:
                    _GameSound.clip = Resources.Load<AudioClip>("snd_BunkerDestroyed");
                    _GameSound.Play();

                    StartCoroutine("VerzoegertesAusschalten"); //Bei 0 HP wird (dieser) Bunker ausgeschalten
                    break;
            }
        }
    }

    private IEnumerator VerzoegertesAusschalten()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        gameObject.SetActive(false); //Turn off this Bunker
    }
}