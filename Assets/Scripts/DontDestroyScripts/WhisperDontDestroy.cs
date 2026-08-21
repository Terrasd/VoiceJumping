using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhisperDontDestroy : MonoBehaviour
{
    private static WhisperDontDestroy instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }
}
