using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("Text Objects")]
    public TextMeshProUGUI timerText;

    [Header("Floats")]
    public float TimeLeft = 60f;

    [Header("Game Objects")]
    public GameObject player;

    [Header("Scripts")]
    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        TimeLeft -= Time.deltaTime;
            
        if (TimeLeft >=0)
        {
            timerText.text = TimeLeft.ToString("N1");
        }
        else
        {
            timerText.text = "Times up!";
            playerMovement.maxSpeed = 0f;
            playerMovement.jumpHeight = 0f;
            playerMovement.canMove = false;
        }  
    }
}
