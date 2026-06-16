using System.Collections;
using UnityEngine;

public class ContinueCanvasFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup _continueCanvasGroup;
    [SerializeField] private float _preDuration;
    [SerializeField] private float _duration;
    

    private IEnumerator FadeInCanvasGroup()
    {
        _continueCanvasGroup.gameObject.SetActive(true);

        yield return new WaitForSeconds(_preDuration);

        float elapsedTime = 0f;

        while (elapsedTime < _duration)
        {
            _continueCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsedTime / _duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _continueCanvasGroup.alpha = 1;
    }

    public void StartFadeIn()
    {
        StartCoroutine(FadeInCanvasGroup());
    }
}
