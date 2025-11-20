using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MixingButtons : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;
    public GameObject foodMixingUI;
    public Transform[] button;
    public TextMeshProUGUI[] buttonText;
    public bool[] buttonFull;
    
    void Start()
    {

    }

    void Update()
    {
        
    }

    public void FillButtonWithFood(int buttonNum)
    {
        // if the button is full, put the item back into the hand and re-enable the collider
        // checking if it is not equal to one considers the tmp as a perm child element
        if (button[buttonNum].childCount != 1)
        {
            Transform itemInButton = button[buttonNum].GetChild(0);

            // if the left hand is empty, put in the left hand
            if (leftHand.childCount == 0)
            {
                AttachTo(itemInButton, leftHand, false);
                itemInButton.GetComponent<BoxCollider2D>().enabled = true;
                return;
            }

            // if the right hand is empty, put in the right hand
            if (rightHand.childCount == 0)
            {
                AttachTo(itemInButton, rightHand, false);
                itemInButton.GetComponent<BoxCollider2D>().enabled = true;
                return;
            }

            // otherwise, do nothing
            Debug.Log("Both hands were full of other food");
            
        }

        // if we aren't holding anything, don't do anything
        if (rightHand.childCount == 0)
        {
            Debug.Log("Not holding anything in right hand");
            return;
        }

        // if the button doesn't already have an item,
        if (!buttonFull[buttonNum])
        {
            Debug.Log("Button does not have an item yet");
            // take the item in right hand and put it into the button UI
            Transform itemInHand = rightHand.GetChild(0);
            buttonText[buttonNum].text = itemInHand.gameObject.name;
            itemInHand.transform.localScale = new Vector3(5, 5, 5);
            itemInHand.gameObject.GetComponent<Food>().isInMixUI = true;
            buttonFull[buttonNum] = true;
            // also disable the item's collider so it cannot use its MouseDown() event
            itemInHand.GetComponent<BoxCollider2D>().enabled = false;
            AttachTo(itemInHand, button[buttonNum], true);
        }

        // if there is an item in the left hand, move it to the right hand
        if (leftHand.childCount != 0)
        {
            Debug.Log("Moving left hand item to right");
            Transform leftHandItem = leftHand.transform.GetChild(0);
            AttachToHand(leftHandItem, rightHand.transform, false);
        }
    }

    public void MixButton()
    {
        foodMixingUI.SetActive(false);
    }
    // returns number of children
    public int numOfChildren(Transform g)
    {
        return g.childCount;
    }

    public void AttachTo(Transform child, Transform parent, bool targetIsButton)
    {
        // fixes the issue where the text moves into the hand (since it is considered a child)
        if (numOfChildren(parent) == 1)
        {
            child.SetParent(parent, worldPositionStays: false);
            if (targetIsButton)
            {
                child.localPosition = Vector3.zero + new Vector3(0, 0, 1);
                child.localScale = new Vector3(5, 5, 5);
            }
            else
            {
                child.localPosition = Vector3.zero;
                child.localScale = new Vector3(1, 1, 1);
            }
        }
    }

    // fixes the issue when the right hand has an object and allows it to properly move food to the right
    public void AttachToHand(Transform child, Transform parent, bool targetIsButton)
    {
 
            child.SetParent(parent, worldPositionStays: false);
            if (targetIsButton)
            {
                child.localPosition = Vector3.zero + new Vector3(0, 0, 1);
                child.localScale = new Vector3(5, 5, 5);
            }
            else
            {
                child.localPosition = Vector3.zero;
                child.localScale = new Vector3(1, 1, 1);
            }
        
    }
}