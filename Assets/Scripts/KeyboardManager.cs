using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public Key[] keys;

    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
                if (Input.GetMouseButtonDown(0))
        {
            int randomIndex = Random.Range(0, keys.Length);
            Destroy(keys[randomIndex].gameObject);
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            int randomIndex = Random.Range(0, keys.Length);
            Destroy(keys[randomIndex].gameObject);
        }
    }
}
