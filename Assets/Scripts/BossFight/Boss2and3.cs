using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Script Beschreibung: Dieses Script wird nur im Bosskampf, im Expert-Modus verwendet weil hier noch ein zweiter und Dritter Trollwut Kopf spawnen müssen.
// Dieses Script handhabt nur das spawnen der Trollwut Kömpfe ab einer bestimmten Menge Heathbar-Lebens. Die Logik des jeweiligen Trollwut Kopfes steckt im "Invaders_CopyForBoss" Scriptes und NICHT hier.
public class Boss2and3 : MonoBehaviour
{
    [SerializeField] private Slider Bosshealth;
    [SerializeField] private GameObject TommyWut2, TommyWut3;
    [SerializeField] private GameObject ZerstoereDieTommys2;
    private float float_ZufallsZeit = 0f;
    private bool onetime2 = false, onetime3 = false;



    private void Update()
    {
        if (ZerstoereDieTommys2 != null) //Für denn fall das sie bereits zerstört wurden, dann verursacht das hier keine Errors.
        {
            if (Bosshealth.value == 1500 && onetime2 == false) //Spawn TommyWut #2!
            {
                onetime2 = true;

                float_ZufallsZeit = Random.Range(5f, 10f); //Einfach sehr zufaellig
                StartCoroutine("VerzoegerterTommykopf2");
            }

            if (Bosshealth.value == 900 && onetime3 == false) //Spawn TommyWut #3!
            {
                onetime3 = true;

                float_ZufallsZeit = Random.Range(2f, 6f); //.....Geringe ähnlichkeit mit oberen Zufall und auch sehr zufällig.
                StartCoroutine("VerzoegerterTommykopf3");
            }
        }
    }


    private IEnumerator VerzoegerterTommykopf2()
    {
        yield return new WaitForSecondsRealtime(float_ZufallsZeit); //Warte eine Zufällige Zeit zwischen 3 und 9 Sekunden (Der Sinn ist es das dass spawnen des Bosses nicht gescriptet wirkt bzw. ist)
        TommyWut2.SetActive(true);
    }

    private IEnumerator VerzoegerterTommykopf3()
    {
        yield return new WaitForSecondsRealtime(float_ZufallsZeit);
        TommyWut3.SetActive(true);
    }
}