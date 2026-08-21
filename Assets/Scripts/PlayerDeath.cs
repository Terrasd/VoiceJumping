using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private Sprite deadSprite;
    private SpriteRenderer sr;
    private Animator animator;
    private Vector3 respawnPoint;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        respawnPoint = transform.position;
    }

    public void SetCheckpoint(Vector3 newPoint)
    {
        respawnPoint = newPoint;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Death"))
        {
            StartCoroutine(DieAndRestart());
        }
    }

    private IEnumerator DieAndRestart()
    {
        if (animator != null) animator.enabled = false;
        sr.sprite = deadSprite;

        yield return new WaitForSeconds(2f);

        transform.position = respawnPoint;

        if (animator != null) animator.enabled = true;
    }
}
