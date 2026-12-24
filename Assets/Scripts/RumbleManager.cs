using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Script Beschreibung: Der RumbleManger ist das Kernstück um Gamepad-Vibrationen möglich zu machen.
public class RumbleManager : MonoBehaviour
{
    public static RumbleManager instance;
    private Gamepad pad;
    private Coroutine stopRumbleAfterTimeCoroutine;



    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public void RumblePulse(float lowFrequency, float highFrequency, float duration) //Verpackt diese größere Logik in eine einzige Zeile Code für andere Scripte
    {
        //Erstelle eine Referenz auf das Gamepad, das gerade verwendet wird:
        pad = Gamepad.current;

        //Ist ein Gamepad angeschlossen?:
        if(pad != null)
        {
            //Starte Vibration:
            pad.SetMotorSpeeds(lowFrequency, highFrequency);

            //Beende die vibrationen nach einer bestimmten menge Zeit:
            stopRumbleAfterTimeCoroutine = StartCoroutine(StopRumble(duration, pad));
        }
    }

    private IEnumerator StopRumble(float duration, Gamepad pad)
    {
        float elapsedTime = 0f;
        while(elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //Wenn die vibration zuende ist:
        pad.SetMotorSpeeds(0f, 0f);
    }
}