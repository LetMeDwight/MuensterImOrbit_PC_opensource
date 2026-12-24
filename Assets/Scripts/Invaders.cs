using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using BayatGames.SaveGameFree;

// Script Beschreibung: Invaders ist der Parrent indem alle Invader stecken Invaders bestimmt durch Inspector eingabem woe viele Indader in der Länge und wie viele in der Höhe erstellt werden sollen.
// Enthalten hier sind außerdem noch die Bewegung des Blockes mit allen Invadern, das schießen wo und welcher Invader schießt und das Laden des nächsten Levels sobald der letzte Invader tot ist.
public class Invaders : MonoBehaviour
{
    private int level;
    public Invader[] prefabs;
    public int rows;
    public int columns;

    public AnimationCurve speed; //Wert befindet sich im Inspector
    public Projectile misslePrefab;
    public float missleAttackRate; //Die Menge an missles die auftauchen (je weniger Invader, desto mehr Missles)
    public int amountKilled {get; private set;}
    public int amountAlive => this.totalInvaders - this.amountKilled;
    public int totalInvaders => this.rows * this.columns;
    public float percentKilled => (float)this.amountKilled / (float)this.totalInvaders;
    private Vector3 _direction = Vector2.right;
    [SerializeField] private AudioSource _SecondGameSound;
    [SerializeField] private Player PlayerSCRIPT;




    private void Awake()
    {
        bool ExistiertEinLevelSpeicherDatei = SaveGame.Exists("LevelSpeicherstand.txt"); //Prüft ob eine LevelSpeicherstand-Datei existiert
        if (ExistiertEinLevelSpeicherDatei == false)
        {  //wenn noch keine existiert, dann beginne bei Level 1 und speichere eine .txt Datei:
            level = 1;
            SaveGame.Encode = true;
            SaveGame.Save<int>("LevelSpeicherstand.txt", level);
            SaveGame.Encode = false;
        }
        else
        { //Falls eine existiert, lade die information welches Level (int) sich in ihr befindet:
            SaveGame.Encode = true;
            level = SaveGame.Load<int>("LevelSpeicherstand.txt");
            SaveGame.Encode = false;
        }


        // Grafische Anordnung der Invader UI Elemente in höhe und breite:
        for (int row = 0; row < this.rows; row++)
        {
            float width = 2f * (this.columns - 1);
            float height = 2f * (this.rows - 1);
            Vector3 centering = new Vector3(-width / 2, -height / 2);
            Vector3 rowPosition = new Vector3(centering.x, centering.y + (row * 1.3f), 0f);

            for (int col = 0; col < this.columns; col++)
            {
                Invader invader = Instantiate(this.prefabs[row], this.transform);
                invader.killed += InvaderKilled;
                Vector3 position = rowPosition;
                position.x += col * 1.3f;
                invader.transform.localPosition = position;
            }
        }
    }


    private void Start()
    {
        #region HardcoreMode_MissleAttackRate_Verstellung
        SaveGame.Encode = true;
        bool hardcoremode_bool = SaveGame.Load<bool>("0HardcoreMode.txt");
        SaveGame.Encode = false;

        if (hardcoremode_bool == true)
        {                             //Der missleAttackRate-Wert wird aus dem Inspektor vom Gameobjekt "Invaders" herausgelesen und represnentiert die Normale MissleAttackRate wenn Expert Mode deaktiviert ist.
            switch (missleAttackRate) //Die letzte Ziffer in jeder case-float und in dem "Invaders" Gameobjekt, ist sowohl die normale MissleAttachRate und die hintere ziffer representiert das jeweilige level und verhindert zusätzlich Doppelnamen falls mehrere Level die gleiche geschwindigkeit hätten.
            {                         // z.b. 0.60002f und 0.60003f sind nahezu gleich schnell aber nicht das gleiche Zahl wegen der hintersten Ziffer:
                case 0.70001f:
                    missleAttackRate = 0.13f;
                    break;

                case 0.60002f:                  //Falls du die Geschwindigkeit ändern möchtest kannst du das gerne tun solange der Case Wert mit dem jeweiligen Level übereinstimmt z.b. um es noch langsamer zu machen: "0.90002f" oder "1.00002f"
                    missleAttackRate = 0.13f;   //Vergiss aber nicht die abgeänderte Zahl 1:1 in die jeweilige Level-Scene, in denn "Invaders" Gameobjekt, im Inspector ebenfalls rein zu schreiben weil sonst das finden der Expert-Mode-MissleAttachRate nicht funktioniert!
                    break;                      //Wegen der Gleitkomma-Ungenauigkeit nicht mehr als 5 Stellen hinter dem Komma, lieber eine 0 weniger in mitten der Zahl bei bedarf einer neuen Stelle, anstatt eine Null länger!

                case 0.60003f:
                    missleAttackRate = 0.12f;
                    break;

                case 0.29004f:
                    missleAttackRate = 0.11f;
                    break;

                case 0.18005f:
                    missleAttackRate = 0.07f;
                    break;

                case 0.17006f:
                    missleAttackRate = 0.09f;
                    break;

                case 0.13007f:
                    missleAttackRate = 0.07f;
                    break;

                case 0.14008f:
                    missleAttackRate = 0.05f; //Je kleiner die Zahl, desto schneller. "0.05f" ist das schnellste was noch geht, bevor die missles wegglitchen...
                    break;

                case 0.14009f:
                    missleAttackRate = 0.08f;
                    break;
            }
        }
        #endregion

        InvokeRepeating(nameof(MissleAttack), this.missleAttackRate, this.missleAttackRate);
    }


    private void Update()
    {
        this.transform.position += _direction * this.speed.Evaluate(this.percentKilled) * Time.deltaTime; //Bewegt den Block mit allen Invadern und je nachdem je weniger es werden, desto schneller die Kolonne.

        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(Vector3.right);


        foreach (Transform invader in this.transform)
        {
            if(!invader.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (_direction == Vector3.right && invader.position.x > (3.2f)) //Wenn der Block mit allen Invadern die rechte Bildschirmkante berührt (x Koordinate 3.2f)
            {
                AdvanceRow();
            }
            else if (_direction == Vector3.left && invader.position.x < (-13.5f)) //Wenn der Block mit allen Invadern die linke Bildschirmkante berührt (x Koordinate -13.5f)
            {
                AdvanceRow();
            }
        }
    }

    private void AdvanceRow()
    {
        _direction.x *= -1f; //umkehren der Bewegungsrichtung

        Vector3 position = this.transform.position;
        position.y -= 0.4f;
        this.transform.position = position;
    }

    private void MissleAttack()
    {
        //Für jeden einzelnen Invader in diesem Block:
        foreach (Transform invader in this.transform)
        {
            if (!invader.gameObject.activeInHierarchy) //Wenn der Invader nicht aktiv ist, dann überspringe ihn und gehe zum nächsten Invader:
            {
                continue;
            }

            if(Random.value < (1f / (float)this.amountAlive)) //Berechnet die Schusschance für den aktuellen Gegner.
            {
                Instantiate(this.misslePrefab, invader.position, Quaternion.identity); //Erzeugt eine Missle Prefab an der Position des Invaders, (Rotation unverändert).
                break;
            }
        }
    }




    [SerializeField] private SpeedrunTimer SpeedrunTimerSCRIPT;
    private float float_LastTimeSaved;
    private void InvaderKilled()
    {
        PlayerSCRIPT.StartCoroutine("Vibrate__Invader_and_Book");


        this.amountKilled++;
        _SecondGameSound.clip = Resources.Load<AudioClip>("snd_KillInvader");
        _SecondGameSound.Play();


        if (this.amountKilled >= this.totalInvaders)
        {
            #region SpeedrunTimer_Speichern____NachDemLetztenTotenInvader
            //Hier wird geprüft ob der letzte Invader gekillt wurde...
            // Speichere die Zeit, falls SpeedrunTimer Aktiv ist:
            SpeedrunTimerSCRIPT.PausiereDennTimer = true;

            bool ExistiertEinSpeedrunTimerAktivDatei = SaveGame.Exists("SpeedrunTimerAktiv.txt"); //SpeedrunTimer Aktiv?
            if (ExistiertEinSpeedrunTimerAktivDatei == true)
            {

                int sceneIndex = SceneManager.GetActiveScene().buildIndex;
                bool ExistiertEinSpeedrunTimer_SavedTimeDatei = SaveGame.Exists("SpeedrunTimer_SavedTime.txt"); //Existiert eine vergangene Zeitaufzeichnung?
                if (ExistiertEinSpeedrunTimer_SavedTimeDatei == true && sceneIndex > 1)
                {

                    SaveGame.Encode = true;
                    float_LastTimeSaved = SaveGame.Load<float>("SpeedrunTimer_SavedTime.txt");
                    SaveGame.Encode = false;

                    if (SpeedrunTimerSCRIPT.bool_SpeedrunTimer_Aktiv) //Speichern - (Alte gespeicherte Zeit + neue float_CurrentTime).
                    {
                        SaveGame.Delete("SpeedrunTimer_SavedTime.txt");

                        SaveGame.Encode = true;
                        SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", SpeedrunTimerSCRIPT.float_CurrentTime); // (Speichere die Zeit vom letzten Level mit der Zeit vom aktuellen Level)
                        SaveGame.Encode = false;
                    }
                }
                else
                {
                    SaveGame.Encode = true;
                    SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", SpeedrunTimerSCRIPT.float_CurrentTime); // (Speichere nur die derzeitige Zeit, Weil es kein Level vor Level 1 gab)
                    SaveGame.Encode = false;
                }
            }
            #endregion


            level++;
            SaveGame.Encode = true;
            SaveGame.Save<int>("LevelSpeicherstand.txt", level);
            SaveGame.Encode = false;

            bool ExistiertEinLevelSpeicherDatei = SaveGame.Exists("LevelSpeicherstand.txt");
            if (ExistiertEinLevelSpeicherDatei == true)
            {
                _SecondGameSound.clip = Resources.Load<AudioClip>("Pling_LevelCompleted");
                _SecondGameSound.Play();

                StartCoroutine("VerzoegerterLevelWechsel");
            }
        }
    }


    private IEnumerator VerzoegerterLevelWechsel() //Gibt dem ganzen ein bischen Zeit um z.b. den letzten Invader das Gamepad vibrieren lassen.
    {
        yield return new WaitForSecondsRealtime(0.5f);


        SaveGame.Encode = true;
        int ablagewert = SaveGame.Load<int>("LevelSpeicherstand.txt");
        SaveGame.Encode = false;

        if (ablagewert < 10) //Wenn das Endlevel noch nicht erreicht ist, andernfalls (else) = ENDLEVEL!
        {
            SceneManager.LoadScene(level); //lade Nächstes Level, wenn Levelzahl kleiner ist als 10
        }
        else
        {
            SaveGame.Encode = true;
            bool hardcoremode_bool = SaveGame.Load<bool>("0HardcoreMode.txt");
            SaveGame.Encode = false;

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
}