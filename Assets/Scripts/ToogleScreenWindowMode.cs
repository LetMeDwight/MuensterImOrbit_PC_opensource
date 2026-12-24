using UnityEngine;

// Script Beschreibung: Dieses Script erlaubt es durch z.b. F11 zwischen den verschiedenen Fenstergrößen umher zu wechseln.
public class ToogleScreenWindowMode : MonoBehaviour
{
    private int Durchwechsler = 0; // "0" = Fullscreen
    private InputSystem_Actions MeineSteuerungsBelegung; //New Input System



    private void Awake()
    {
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

    void Update()
    {
        bool bool_WechselScreenSize = MeineSteuerungsBelegung.SpielerSteuerung.ResizeMyScreenSize.WasPressedThisFrame(); //New Input System -- Eingabe wird aus der InputAction-Liste gelesen.


        if (bool_WechselScreenSize == true) //Diese If wird durch eine Tasteneingabe auf "true" gesetzt.
        {
            switch(Durchwechsler) //Wechselt durch das drücken von z.b. F11 zwischen den verschiedenen Fenstergrößen umher:
            {
                case 0:
                    Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
                    Durchwechsler++;
                    break;
                case 1:
                    Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, false);
                    Durchwechsler++;
                    break;
                case 2:
                    Screen.SetResolution(640, 360, false);
                    Durchwechsler++;
                    break;
                case 3:
                    Screen.SetResolution(1280, 720, false);
                    Durchwechsler++;
                    break;
                case 4:
                    Screen.SetResolution(1920, 1080, false);
                    Durchwechsler++;
                    break;
                case 5:
                    Screen.SetResolution(2560, 1440, false);
                    Durchwechsler++;
                    break;
                case 6:
                    Screen.SetResolution(3840, 2160, false);
                    Durchwechsler = 0;
                    break;
            }
        }
    }
}