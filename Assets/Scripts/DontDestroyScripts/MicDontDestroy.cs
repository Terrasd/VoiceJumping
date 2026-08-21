using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicDontDestroy : MonoBehaviour
{
    private static MicDontDestroy instance;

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
