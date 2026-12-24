using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.IO;
using System.Threading;
using System.Collections;

// Script Beschreibung: Es macht einen Screenshot und erledigt das speichern mit Multithreading.
public class ScreenshotMacher : MonoBehaviour
{
    // Manch einer wird sich fragen warum das Hier so kompliziert ist
    // Der Grund ist dass diese Art und weise einen geringeren Lag bei hochauflösenden Screenshots verursacht als die übliche Methode für Screenshots.

    private InputSystem_Actions MeineSteuerungsBelegung;
    private string screenshotFolderPath;

    private void Awake()
    {
        MeineSteuerungsBelegung = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        MeineSteuerungsBelegung.SpielerSteuerung.DoAScreenshot.performed += TakeScreenshot;
        MeineSteuerungsBelegung.SpielerSteuerung.Enable();

        string picturesPath = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        screenshotFolderPath = Path.Combine(picturesPath, "Muenster im Orbit"); //Speichert die Screenshots im "Bilder" Ordner des jeweiligen Betriebssystems - egal ob Windows oder Linux.
        if (!Directory.Exists(screenshotFolderPath))
        {
            Directory.CreateDirectory(screenshotFolderPath);
        }
    }

    private void OnDisable()
    {
        MeineSteuerungsBelegung.SpielerSteuerung.DoAScreenshot.performed -= TakeScreenshot;
        MeineSteuerungsBelegung.SpielerSteuerung.Disable();
    }

    private void TakeScreenshot(InputAction.CallbackContext context)
    {
        StartCoroutine(CaptureScreenshotCoroutine());
    }

    private IEnumerator CaptureScreenshotCoroutine()
    {
        yield return new WaitForEndOfFrame();

        int width = Screen.width;
        int height = Screen.height;

        // Eine neue Texture2D erstellen, die den Bildschirminhalt aufnimmt:
        Texture2D screenshotTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);

        // Die Bildschirmdaten mit ReadPixels auf die Texture2D übertragen:
        screenshotTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshotTexture.Apply(); // Stellt sicher, dass die Textur korrekt angewendet wird

        // Wandelt die Textur im Arbeitsspeicher in PNG-Daten um:
        byte[] screenshotBytes = screenshotTexture.EncodeToPNG();
        Destroy(screenshotTexture);

        // Vorbereitung zum Speichern:
        string timestamp = DateTime.Now.ToString("(dd,MM,yyyy - HH;mm;ss)"); // Erstellt einen Zeitstempel aus Datum und Uhrzeit damit im Dateinamen erkennbar ist, wann dieser Screenshot aufgenommen wurde.
        string filePath = Path.Combine(screenshotFolderPath, $"Muenster im Orbit {timestamp}.png"); // Erstellt den vollständigen Dateipfad aus Speicherordner und Dateiname.
        
        // (Multithreading) 
        // Speichert die bereits zu PNG-Daten kodierten Pixel im Hintergrund auf einem separaten CPU-Thread (reduziert denn lag, vor allem bei sehr hohen Auflösungen):
        ThreadPool.QueueUserWorkItem((state) =>
        {
            try
            {
                File.WriteAllBytes(filePath, screenshotBytes);
                //print($"Screenshot gespeichert unter: {filePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Fehler beim Speichern des Screenshots in ScreenshotMacher.cs: {ex.Message}");
            }
        });
    }
}