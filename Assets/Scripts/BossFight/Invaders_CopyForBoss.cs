using System.Collections;
using UnityEngine;
using BayatGames.SaveGameFree;

// Script Beschreibung: Invaders_CopyForBoss ist dem Original Invaders sehr ähnlich mit nur kleineren abänderungen. Invaders_CopyForBoss ist nur noch ein einzelner Invader anstatt eine Kolone.
// Invaders_CopyForBoss ist außerdem der Ersatz für das Invaders.cs Script im Endboss. Der Endboss schießt nicht zufällig sondern hat eine eigene Logik aus Projektile Sperrfeuer mit Cooldown.
public class Invaders_CopyForBoss : MonoBehaviour
{
    private int level;

    public Invader_CopyForBoss[] prefabs;
    public int rows;
    public int columns;

    public AnimationCurve speed; //Muss im Inspector verändert werden
    public Projectile misslePrefab;

    public float missleAttackRate; //Je kleiner der Wert, desto schneller schießt der Endboss
    public int amountKilled { get; private set; }
    public int amountAlive => this.totalInvaders - this.amountKilled;
    public int totalInvaders => this.rows * this.columns;
    public float percentKilled => (float)this.amountKilled / (float)this.totalInvaders;

    private Vector3 _direction = Vector2.right;




    private void Awake()
    {
        //Pruefe Ob Level Speicherung Existiert und handel dementsprechend:
        bool ExistiertEinLevelSpeicherDatei = SaveGame.Exists("LevelSpeicherstand.txt");
        if (ExistiertEinLevelSpeicherDatei == false)
        {
            level = 1;
            SaveGame.Encode = true;
            SaveGame.Save<int>("LevelSpeicherstand.txt", level);
            SaveGame.Encode = false;
        }
        else
        {
            SaveGame.Encode = true;
            level = SaveGame.Load<int>("LevelSpeicherstand.txt");
            SaveGame.Encode = false;
        }


        for (int row = 0; row < this.rows; row++)
        {
            float width = 2f * (this.columns - 1);
            float height = 2f * (this.rows - 1);
            Vector3 centering = new Vector3(-width / 2, -height / 2);
            Vector3 rowPosition = new Vector3(centering.x, centering.y + (row * 1.3f), 0f);

            for (int col = 0; col < this.columns; col++)
            {
                Invader_CopyForBoss invader = Instantiate(this.prefabs[row], this.transform);
                Vector3 position = rowPosition;
                position.x += col * 1.3f;
                invader.transform.localPosition = position;
            }
        }
    }
    
    private bool ShootingAllowed = false; //Darf der Endboss gerade schießen?
    private void Start()
    {
        InvokeRepeating(nameof(MissleAttack), this.missleAttackRate, this.missleAttackRate);

        StartCoroutine("WaitForStartShooting");
    }

    private IEnumerator WaitForStartShooting() //Warte, bis das schießen anfängt.
    {
        yield return new WaitForSecondsRealtime(4f);

        StartCoroutine("WaitForStopShooting");
        ShootingAllowed = true;
    }
    private IEnumerator WaitForStopShooting() //Warte, bis das schießen aufhört.
    {
        yield return new WaitForSecondsRealtime(6f);

        StartCoroutine("WaitForStartShooting");
        ShootingAllowed = false;
    }



    private void Update()
    {
        this.transform.position += _direction * this.speed.Evaluate(this.percentKilled) * Time.deltaTime; //Bewegt den Block mit allen Invadern und je nachdem je weniger es werden, desto schneller


        foreach (Transform invader in this.transform)
        {
            if (!invader.gameObject.activeInHierarchy)
            {
                continue;
            }
        }
    }

    private void MissleAttack()
    {
        if (ShootingAllowed == true)
        {
            foreach (Transform invader in this.transform) //Für jeden einzelnen Invader in diesem Block.
            {
                if (!invader.gameObject.activeInHierarchy) //Wenn der Invader nicht aktiv ist, dann überspringe ihn und gehe zum nächsten Invader
                {
                    continue;
                }

                if (Random.value < (1f / (float)this.amountAlive)) //Berechnet die Schusschance für den aktuellen Gegner
                {
                    Instantiate(this.misslePrefab, invader.position, Quaternion.identity); //Erzeugt eine Missle Prefab, an der Position des Invaders, Rotation unverändert
                    break;
                }
            }
        }
    }
}