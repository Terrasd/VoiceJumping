using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveLoadManagDontDestroy : MonoBehaviour
{
    private static SaveLoadManagDontDestroy instance;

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
