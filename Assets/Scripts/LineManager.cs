using System.Collections.Generic;
using UnityEngine;

public class LineManager : MonoBehaviour
{
    [SerializeField] private List<DrawLine> _drawLineScripts;
    [SerializeField] private ContinueCanvasFader _continueCanvasFaderScript;


    private void Start()
    {
        foreach (var drawLineScript in _drawLineScripts)
        {
            drawLineScript.OnLineCompleted += HandleLineCompleted;
            drawLineScript.OnCarParked += WasCarParked;
        }
    }

    private void HandleLineCompleted(DrawLine drawLine)
    {
        StartAllCarsIfAllLinesCompleted();
    }

    private void StartAllCarsIfAllLinesCompleted()
    {
        foreach (var drawLineScript in _drawLineScripts)
        {
            if (!drawLineScript.HasReachedParking)
            {
                return;
            }
        }

        StartAllCars();
    }

    private void StartAllCars()
    {
        foreach (var drawLineScript in _drawLineScripts)
        {
            drawLineScript.StartMovingCar();
        }
    }

    private void WasCarParked(DrawLine drawLine)
    {
        StartContinueCanvas();
    }

    private void StartContinueCanvas()
    {
        foreach (var drawLineScript in _drawLineScripts)
        {
            if (!drawLineScript.ParkedAtSpot)
            {
                return;
            }
        }

        _continueCanvasFaderScript.StartFadeIn();
    }
}
