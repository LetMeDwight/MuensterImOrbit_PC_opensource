using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Script Beschreibung: "Player" ist für das Bewegen, Schießen und Sterben des Spielers zuständig.
public class Player : MonoBehaviour
{
    private float speed;
    public Projectile laserPrefab;
    private bool _laserActive;
    [SerializeField] private AudioSource _GameSound;
    private SpriteRenderer DieserSpriteRenderer;
    [SerializeField] private GameObject obj_TEXTYouDied;

    private InputSystem_Actions MeineSteuerungsBelegung; //New Input System

    private bool HapticFeedback_Aktiv = false;
    [SerializeField] private SpeedrunTimer SpeedrunTimerSCRIPT;
    [SerializeField] private Button btn_BackToMainmenu;




    private void Awake()
    {
        HapticFeedback_Aktiv = SaveGame.Load<bool>("HapticFeedbackEnabled.txt");

        DieserSpriteRenderer = GetComponent<SpriteRenderer>();

        int i;
        SaveGame.Encode = false;
        i = (int)SaveGame.Load<float>("4PlayerMovementSpeed.txt");

        switch (i)
        {
            case 0:
                speed = 3f;
                break;
            case 1:
                speed = 3.5f;
                break;
            case 2:
                speed = 4f;
                break;
            case 3:  //Case = Slider Position und speed "4.5" ist der Standard wert
                speed = 4.5f;
                break;
            case 4:
                speed = 5f;
                break;
            case 5:
                speed = 5.5f;
                break;
            case 6:
                speed = 6f;
                break;
        }

        MeineSteuerungsBelegung = new InputSystem_Actions(); //New Input System
    }


    private void OnEnable()
    {
        MeineSteuerungsBelegung.Enable(); //New Input System
    }
    private void OnDisable()
    {
        MeineSteuerungsBelegung.Disable(); //New Input System
    }


    private float speedV2; //Macht eine Kopie von der vorgegebenen Geschwindigkeits-Angabe.
    private bool bool_WurdeShootTasteGedrueckt_InDiesemFrame;
    private void Update()
    {
        float float_movementInput = MeineSteuerungsBelegung.SpielerSteuerung.PlayerMovement.ReadValue<float>(); //New Input System -- Eingabe wird aus der InputAction-Liste gelesen.
        float float_shootInput = MeineSteuerungsBelegung.SpielerSteuerung.PlayerShoot.ReadValue<float>();
        bool_WurdeShootTasteGedrueckt_InDiesemFrame = MeineSteuerungsBelegung.SpielerSteuerung.PlayerShoot.WasPressedThisFrame();

        ////////////////////////////////////////
        //////////////// MOVE /////////////////
        speedV2 = speed * float_movementInput; //Macht eine Kopie, die man auch verändern kann, ohne Auswirkungen auf das Original zu haben.


        if (float_movementInput < -0.01f) //Bewege dich nach Links
        {
            if (this.transform.position.x > -13.3f)
            {
                speedV2 = Mathf.Abs(speedV2); //Entfernt das "Minus" aus der Zahl  und macht aus einer "-4.5f" eine "4.5f"... Weil wir wollen uns ja POSITIV in die Rechte Richtung bewegen durch die Positions Verschiebung.
                this.transform.position += Vector3.left * this.speedV2 * Time.deltaTime;
            }
        }
        if (float_movementInput > 0.01f) //Bewege dich nach Rechts
        {
            if (this.transform.position.x < 3f)
            {
                this.transform.position += Vector3.right * this.speedV2 * Time.deltaTime;
            }
        }


        if (float_shootInput > 0.5f) //Schieße, wenn irgend ein Wert grösser ist als die 0.5, Buttons sind sofort 1.0f und Trigger lösen erst auf halben wege aus
        {
            if (DieserSpriteRenderer.enabled == true)
            {
                Shoot();
            }
        }
    }



    ////////////////////////////////////////
    //////////////// SHOOT ////////////////
    private void Shoot()
    {
        if(bool_WurdeShootTasteGedrueckt_InDiesemFrame == true)
        {
            if (!_laserActive) //Entweder der Cooldown wurde abgewartet oder der Laser wurde zerstört. + Zusätzlich muss man ständig den Button erneut drücken zum schießen.
            {
                _GameSound.clip = Resources.Load<AudioClip>("snd_PlayerLaser");
                _GameSound.Play();


                var laser = Instantiate(laserPrefab, this.transform.position, UnityEngine.Quaternion.identity);
                Vector3 pos = laser.transform.position;
                pos.z = 0f;
                laser.transform.position = pos;
                laser.destroyed += LaserDestroyed;
                _laserActive = true;
            }
        }
    }


    private void LaserDestroyed()
    {
        _laserActive = false;
    }

    [HideInInspector] public bool PlayerWonLvL10 = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Invader") || other.gameObject.layer == LayerMask.NameToLayer("Missle"))
        {
            if (PlayerWonLvL10 == false && obj_TEXTYouDied.activeSelf == false)
            {
                //Spieler ist gestorben durch Invader Missle:
                DieserSpriteRenderer.enabled = false; //deaktiviert die Spieler UI-Grafik, ohne die Scripte in diesem Objekt ebenfalls zu deaktivieren...
                _GameSound.clip = Resources.Load<AudioClip>("snd_PlayerDied");
                _GameSound.Play();
                obj_TEXTYouDied.SetActive(true);
                btn_BackToMainmenu.interactable = false; //Macht das während des Todes der Spieler nichts ins Hauptmenu flüchten kann.

                StartCoroutine("Vibrate__PlayerDied");
                StartCoroutine("VerzoegertesLevelRestart");
            }
        }
    }


    //////////////////////////////////////////////////////////////////////////
    /////////// Beende das Spiel ein bischen verzögert //////////////////////
    private IEnumerator VerzoegertesLevelRestart()
    {
        yield return new WaitForSecondsRealtime(1.6f);

        if (PlayerWonLvL10 == false) //Damit der Spieler doch noch gewinnt, falls er in letzter Sekunde den Boss tötet.
        {
            SaveGame.Encode = true;
            SpeedrunTimerSCRIPT.float_SavedTime = SpeedrunTimerSCRIPT.float_CurrentTime;
            SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", SpeedrunTimerSCRIPT.float_SavedTime);
            SaveGame.Encode = false;
            btn_BackToMainmenu.interactable = true;

            SceneManager.LoadScene(SceneManager.GetActiveScene().name); //Ladet DIESE Scene neu.
        }
    }




    //////////////////////////////////////////////////////////////////////////////////////////////////////
    ///////////////////////////////////// Gamepad Vibration /////////////////////////////////////////////
    private IEnumerator Vibrate__Invader_and_Book()
    {
        yield return new WaitForSecondsRealtime(0f);

        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.3f, 0.15f, 0.15f); //Die Optimale Vibration für die tötung oder zerstörung eines (Invaders) oder (Bunkers)
        }
    }

    private IEnumerator Vibrate__PlayerDied()
    {
        yield return new WaitForSecondsRealtime(0f);

        if (HapticFeedback_Aktiv)
        {
            RumbleManager.instance.RumblePulse(0.15f, 1f, 1.3f); //Die Optimale Vibration für den gerade gestorbenen (Spieler)
        }
    }
}