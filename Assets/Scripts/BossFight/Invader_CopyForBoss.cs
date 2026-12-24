using BayatGames.SaveGameFree;
using UnityEngine;
using UnityEngine.UI;

// Script Beschreibung: "Invader_CopyForBoss" ist nur die leicht abgeänderte Version von "Invader"...
// Es ist ebenfalls nur für die Animation und Darstellung der Grafik der bzw. des Invader zuständig.
public class Invader_CopyForBoss : MonoBehaviour
{
    public Sprite[] animationSprites;
    public float animationTime;
    public System.Action killed;
    private SpriteRenderer _spriteRenderer;
    private int _animationFrame;
    [SerializeField] private Slider slider_EndbossHP;
    [SerializeField] private AudioSource _SecondGameSound;
    [SerializeField] private AudioSource _GameSound;
    [SerializeField] private Player PlayerSCRIPT;




    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), this.animationTime, this.animationTime);

        //(ACHTUNG: Diese Audio ist nicht von der MIT-Lizenz betroffen!!) - info: Das ikonische Lachen von Tommys Lehrreiche Lehrfilme
        _GameSound.clip = Resources.Load<AudioClip>("TrollwutLachen");
        _GameSound.Play();
    }

    private void AnimateSprite()
    {
        _animationFrame++;

        if (_animationFrame >= this.animationSprites.Length)
        {
            _animationFrame = 0;
        }

        _spriteRenderer.sprite = this.animationSprites[_animationFrame];
    }


    [SerializeField] private congratulationVerzoegerungMitText congratulationVerzoegerungMitTextSCRIPT;
    [SerializeField] private GameObject ZerstoereDieTommys1;
    [SerializeField] private SpeedrunTimer SpeedrunTimerSCRIPT;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Laser")) //Wenn der Layer "Laser" einen "Invader" berührt.
        {

            if (slider_EndbossHP.value > 0)
            {
                slider_EndbossHP.value = slider_EndbossHP.value - 25; //Der Schaden, der vom Spieler an denn Endboss getätigt wird!
                _SecondGameSound.clip = Resources.Load<AudioClip>("snd_KillInvader");
                _SecondGameSound.Play();

                PlayerSCRIPT.StartCoroutine("Vibrate__Invader_and_Book");



                if (slider_EndbossHP.value <= 0)
                {
                    congratulationVerzoegerungMitTextSCRIPT.StartCoroutine("VerzoegertesEnde");
                    Destroy(ZerstoereDieTommys1);
                    PlayerSCRIPT.PlayerWonLvL10 = true;
                    SaveGame.Encode = true;
                    SaveGame.Save<float>("SpeedrunTimer_SavedTime.txt", SpeedrunTimerSCRIPT.float_CurrentTime); //Speichere den Wert beim Sieg, damit der Spieler nicht spaeter ständig lvl10 neustarten kann...
                    SaveGame.Encode = false;                                                                    //...um seinen Speedruntimer wert zu verbessern, ohne die vorherigen Level neu zu spielen (SpeedrunTimer abuse verhindern).


                    #region SpeedrunTimer_Speichern____NachDemLetztenTotenInvader
                    //Hier wird geprüft ob der letzte Invader gekillt wurde...
                    // Speichere die Zeit, falls SpeedrunTimer Aktiv ist:

                    bool ExistiertEinSpeedrunTimerAktivDatei = SaveGame.Exists("SpeedrunTimerAktiv.txt"); //SpeedrunTimer Aktiv?
                    if (ExistiertEinSpeedrunTimerAktivDatei == true)
                    {

                        if (SpeedrunTimerSCRIPT.bool_SpeedrunTimer_Aktiv) //Speichere seperat die Finale Zeit für die grüne DisplayAnzeige im Hauptmenü.
                        {
                            SaveGame.Encode = true;
                            SaveGame.Save<float>("SpeedrunTimer_SavedTime_FinalCopy.txt", SpeedrunTimerSCRIPT.float_CurrentTime);
                            SaveGame.Encode = false;



                            SpeedrunTimerSCRIPT.PausiereDennTimer = true;

                            SaveGame.Encode = true;
                            SaveGame.Save<bool>("GameCompleted.txt", true);
                            SaveGame.Encode = false;
                        }
                    }
                    #endregion
                }
            }
        }
    }
}