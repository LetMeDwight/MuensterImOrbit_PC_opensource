using UnityEngine;

// Script Beschreibung: Berechnet die Positions-Bewegung von Projektilen (Spieler und Invader).
public class Projectile : MonoBehaviour
{
    public Vector3 direction;
    public float speed;
    public System.Action destroyed;


    
    private void Update()
    {
        this.transform.position += this.direction * this.speed * Time.deltaTime; //Die Bewegungs-berechnung des Projektils vom Spieler UND von den Invadern.
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (this.destroyed != null)
        {
            this.destroyed.Invoke();
        }

    Destroy(this.gameObject); //Zerstört das Projektil beim treffen von irgend einem Collider, egal ob Invader, Spieler oder Levelgrenze.
    }
}