using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookBook : MonoBehaviour
{
    public GameObject CookBookOpenedUI;
    public GameObject CookBookUIPrompt;

    void Start()
    {
        
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (CookBookUIPrompt.activeInHierarchy)
            {
                Debug.Log("Opening cookbook...");
                CookBookUIPrompt.SetActive(false);
                CookBookOpenedUI.SetActive(true);

            }
            else
            {
                Debug.Log("Closing cookbook...");
                CookBookUIPrompt.SetActive(true);
                CookBookOpenedUI.SetActive(false);
            }
        }
    }
}
