using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuCameraMove : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private bool moveRight = true;

    private void Update()
    {
        float direction = moveRight ? 1f : -1f;
        transform.position += new Vector3(speed * direction * Time.deltaTime, 0, 0);
    }
}
