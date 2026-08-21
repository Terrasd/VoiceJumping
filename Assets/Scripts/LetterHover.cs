using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LetterHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 _startPos;
    private Coroutine _moveRoutine;

    private void Start()
    {
        _startPos = transform.localPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartMove(_startPos + Vector3.up * 15f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartMove(_startPos);
    }

    private void StartMove(Vector3 target)
    {
        if (_moveRoutine != null) StopCoroutine(_moveRoutine);
        _moveRoutine = StartCoroutine(MoveTo(target, 0.1f));
    }

    private IEnumerator MoveTo(Vector3 target, float duration)
    {
        Vector3 from = transform.localPosition;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(from, target, t / duration);
            yield return null;
        }

        transform.localPosition = target;
    }
}
