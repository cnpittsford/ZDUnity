using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodMixing : MonoBehaviour
{
    [System.Serializable]
    public class combinationClass
    {
        public List<GameObject> combination;
        public GameObject result;
    }
    public List<combinationClass> foodItemCombinations;
    public GameObject FoodMixingUI;
    public Transform leftHand;
    public Transform rightHand;

    void Start()
    {
        
    }

    void Update()
    {

    }

    private void OnMouseDown()
    {
        FoodMixingUI.SetActive(true);
    }
}