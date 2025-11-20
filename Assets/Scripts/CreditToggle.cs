using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditToggle : MonoBehaviour
{

    public void ToggleCredits(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum); // load the credits scene
    }
}