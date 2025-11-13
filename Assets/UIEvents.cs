using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIEvents : MonoBehaviour
{
    public Canvas canvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void closeCanvas()
    {
        canvas.enabled = false;
    }

    public void displayCanvas()
    {
        canvas.enabled = true;
    }
}
