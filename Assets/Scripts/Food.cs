using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{

    [Header("Game Objects")]
    public GameObject LeftHand;
    public GameObject RightHand;
    public GameObject fridge;
    public Stove stovecs;
    public bool isInMixUI;

    [Header("Positions")]
    public Vector2 startingFridgePosition;

    [Header("Cooking")]
    public bool isCooked = false;
    public bool isOvercooked = false;
    public float cookedDuration = 0f;

    private void Start()
    {
        startingFridgePosition = transform.localPosition;
    }

    public void OnMouseDown()
    {
        // if the item was being cooked, stop cooking it
        if (stovecs.currentlyBeingCooked == gameObject)
        {
            stovecs.StopCookingFood();
        }

        // if right empty -> put here
        if (RightHand.transform.childCount == 0)
        {
            AttachTo(transform, RightHand.transform);
            return;
        }

        // if left empty -> put here
        else if (LeftHand.transform.childCount == 0)
        {
            AttachTo(transform, LeftHand.transform);
            return;
        }

        // both full -> move current right child to left, then place this into right
        else
        {
            // right hand child goes into fridge
            if (RightHand.transform.childCount != 0)
            {
                Transform rightHandItem = RightHand.transform.GetChild(0);
                AttachTo(rightHandItem, fridge.transform);
                rightHandItem.localPosition = rightHandItem.gameObject.GetComponent<Food>().startingFridgePosition;
            }

            // left hand child goes into right hand
            AttachTo(LeftHand.transform.GetChild(0), RightHand.transform);

            // this transform goes into left hand
            AttachTo(transform, LeftHand.transform);
        }
    }

    void AttachTo(Transform child, Transform parent)
    {
        child.SetParent(parent, worldPositionStays: false);
        child.localPosition = Vector2.zero;
    }
}