using UnityEngine;

// Script Beschreibung: Dieses Script macht nichts anderes als die Portal Sprite hin und her zu animieren mit ihren 2 Frames.
public class PortalSprite : MonoBehaviour
{
    public Sprite[] animationSprites;
    public float animationTime;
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


    private void AnimateSprite() //Zuständig für die 2 Frame-Animation von dem Höllenportal:
    {
        _animationFrame++;

        if (_animationFrame >= this.animationSprites.Length)
        {
            _animationFrame = 0; //Beginn von Frame-0 des SpriteSheets.
        }

        _spriteRenderer.sprite = this.animationSprites[_animationFrame]; //Anwenden des jeweiliges Spritesheet Frames mit der Nummer vom "_animationFrame".
    }
}