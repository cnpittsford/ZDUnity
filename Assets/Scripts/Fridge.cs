using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fridge : MonoBehaviour
{
    [Header("Bools")]
    public bool isOpen = false;
    public bool isInside = false;

    [Header("Colliders")]
    public CapsuleCollider2D CapsuleColliderPlayer;

    [Header("Pieces of Artwork")]
    public Sprite fridgeOpened;
    public Sprite fridgeClosed;

    [Header("Food")]
    public List<GameObject> foodItems;

    [Header("Game Objects")]
    public GameObject fridgeObject;
    public GameObject LeftHand;
    public GameObject RightHand;
    public GameObject stovePivot;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isInside)
        {
            isOpen = !isOpen;
            ChangeFridge();
        }
         
        if (isInside == false)
        {
            isOpen = false;
            ChangeFridge();
        }
    }

    void ChangeFridge()
    {
        if (isOpen == true)
        {
            fridgeObject.GetComponent<SpriteRenderer>().sprite = fridgeOpened;
            SetItemsVisible(true);
        }
        else
        {
            fridgeObject.GetComponent<SpriteRenderer>().sprite = fridgeClosed;
            SetItemsVisible(false);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision)
        {
            isInside = true;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision)
        {
            isInside = false;
        }
    }

    public void SetItemsVisible(bool isVisible)
    {
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            gameObject.transform.GetChild(i).gameObject.SetActive(isVisible);
        }
    }
}