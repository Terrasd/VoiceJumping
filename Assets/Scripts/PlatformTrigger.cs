using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlatformTrigger : MonoBehaviour
{
    public enum PlatformType { Red, Green, Blue }
    [SerializeField] private PlatformType platformType;
    [SerializeField] private Transform respawnPoint;
    [Header("UI")]
    [SerializeField] private GameObject winImage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        switch (platformType)
        {
            case PlatformType.Red:
                break;

            case PlatformType.Green:
                StartCoroutine(WinAndExit());
                break;

            case PlatformType.Blue:
                PlayerDeath respawn = collision.GetComponent<PlayerDeath>();
                if (respawn != null)
                {
                    Vector3 point = respawnPoint != null ? respawnPoint.position : transform.position;
                    respawn.SetCheckpoint(point);
                }
                break;
        }
    }

    private IEnumerator WinAndExit()
    {
        if (winImage != null)
        {
            winImage.SetActive(true);
        }
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
