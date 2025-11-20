using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stove : MonoBehaviour
{

    [Header("Game Objects")]
    public GameObject LeftHand;
    public GameObject RightHand;
    public GameObject player;
    public GameObject stovePivot;

    [Header("Food")]
    public List<GameObject> foodItems;

    [Header("Bools")]
    public bool isCooking = false;

    [Header("Cooking Settings")]
    public float cookDuration = 1.0f;
    public float cookedThreshold = 1.0f;
    public float overcookedThreshold = 2.0f;
    public GameObject currentlyBeingCooked;

    // store the instance of the coroutine so it can be stopped
    private IEnumerator coroutineInstance;
    public void OnMouseDown()
    {
        // if right full -> cook
        if (RightHand.transform.childCount != 0)
        {
            Transform rightHandItem = RightHand.transform.GetChild(0);

            // end the function if stove is being used (don't do anything)
            if (stovePivot.transform.childCount != 0) return;
            // end the function if held item is already overcooked (don't do anything)
            if (rightHandItem.gameObject.GetComponent<Food>().isOvercooked) return;
            AttachTo(rightHandItem, stovePivot.transform);
            StartCookingFood(rightHandItem.gameObject);

            // if left full -> put in right hand
            if (LeftHand.transform.childCount != 0)
            {
                Transform leftHandItem = LeftHand.transform.GetChild(0);
                AttachTo(leftHandItem, RightHand.transform);
            }
        }
    }
    public void StartCookingFood(GameObject food)
    {
        if (food == null) return;

        currentlyBeingCooked = food;
        isCooking = true;
        coroutineInstance = CookOverTime(food);
        StartCoroutine(coroutineInstance);
    }

    public void StopCookingFood()
    {
        if (coroutineInstance == null) return;

        StopCoroutine(coroutineInstance);
        coroutineInstance = null;
        isCooking = false;
        currentlyBeingCooked = null;
    }

    IEnumerator CookOverTime(GameObject food)
    {
        SpriteRenderer sprite = food.GetComponentInChildren<SpriteRenderer>();
        Food foodScript = food.GetComponentInChildren<Food>();

        Color start = sprite.color;
        Color target = Color.black;
        float t = foodScript.cookedDuration;
        while (true)
        {
            t += Time.deltaTime;
            sprite.color = Color.Lerp(start, target, t / overcookedThreshold);

            if (t >= overcookedThreshold)
            {
                food.GetComponent<Food>().isOvercooked = true;
                food.GetComponent<Food>().isCooked = true;
            }
            else if (t >= cookedThreshold)
            {
                food.GetComponent<Food>().isCooked = true;
            }

            yield return null;
        }
        
    }

    

    void AttachTo(Transform child, Transform parent)
    {
        if (parent == stovePivot.transform && isCooking) return;

        child.SetParent(parent, worldPositionStays: false);
        child.localPosition = Vector2.zero;
    }
}