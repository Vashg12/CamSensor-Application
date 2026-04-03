using UnityEngine;
using TMPro;

public class StepCounter : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text stepDisplay;
    public TMP_Text distanceDisplay;
    public TMP_Text alertDisplay;

    [Header("Settings")]
    public CameraManager camManager; // Link to your CameraManager script
    private int steps = 0;
    private float stepThreshold = 1.2f; 
    private float stepLength = 0.75f; 
    private bool isStepDetected = false;

    void Update()
    {
        float accelerationMagnitude = Input.acceleration.magnitude;

        if (accelerationMagnitude > stepThreshold && !isStepDetected)
        {
            steps++;
            isStepDetected = true;
            UpdateUI();
        }
        else if (accelerationMagnitude < stepThreshold)
        {
            isStepDetected = false;
        }
    }

    void UpdateUI()
    {
        stepDisplay.text = "Steps: " + steps;
        distanceDisplay.text = "Distance: " + (steps * stepLength).ToString("F2") + "m";

        // Challenge: Open camera at 5 steps
        if (steps == 5)
        {
            camManager.OpenCamera();
        }

        // Condition: Alert at 10 steps
        if (steps == 10)
        {
            alertDisplay.text = "You walked 10 steps!";
        }
    }
}