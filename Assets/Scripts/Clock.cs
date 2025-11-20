using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clock : MonoBehaviour
{
    public GameObject clock;
    public PlayerMovement playermovement;
    public Transform MinuteHand;
    public Transform SecondHand;
    public float MinuteSpeed;
    public float SecondSpeed;

    void Start()
    {
        
    }

    void Update()
    {
        if (playermovement.canMove)
        {
            MinuteHand.RotateAround(clock.transform.position, Vector3.forward, MinuteSpeed * Time.deltaTime);
            SecondHand.RotateAround(clock.transform.position, Vector3.forward, SecondSpeed * Time.deltaTime);
        }
    }
}
