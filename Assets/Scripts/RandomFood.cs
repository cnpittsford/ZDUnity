using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomFood : MonoBehaviour
{
    public List<Sprite> foodList;
    public int rng;
    public bool cooldown = false;

    SpriteRenderer _spriteRen;

    void Start()
    {
        
    }

    void Update()
    {
        if (cooldown == false)
        {
            _spriteRen = gameObject.GetComponent<SpriteRenderer>();
            int p = Random.Range(0, foodList.Count - 1);
            _spriteRen.sprite = foodList[p];
            cooldown = true;
        }
    }
}
