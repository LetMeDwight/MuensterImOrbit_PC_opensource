using UnityEngine;

// Script Beschreibung: "Invader" ist nur für die Darstellung und Animation der Figürchen innerhalb des "Invaders" zuständig und sonst nichts.
// Invaders ist der Parrent und Invader sind die childs.
public class Invader : MonoBehaviour
{
    public Sprite[] animationSprites;
    public float animationTime;

    public System.Action killed;

    private SpriteRenderer _spriteRenderer;
    private int _animationFrame;



    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), this.animationTime, this.animationTime);
    }


    private void AnimateSprite() //Zuständig für die 2 Frame-Animation von den Invadern:
    {
        _animationFrame++;

        if(_animationFrame >= this.animationSprites.Length)
        {
            _animationFrame = 0; //Beginn von Frame-0 des SpriteSheets.
        }

        _spriteRenderer.sprite = this.animationSprites[_animationFrame]; //Anwenden des jeweiliges Spritesheet Frames mit der Nummer vom "_animationFrame".
    }

    private void OnTriggerEnter2D(Collider2D other) //Deaktiviert denn getroffenen child-Invader aus der Kolonne.
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Laser")) // if Layer "Laser" hits a Invader
        {
            this.killed.Invoke();
            this.gameObject.SetActive(false);
        }
    }
}