using System.Collections;
using UnityEngine;

public class DeathCanvasFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup _deathCanvasGroup;
    [SerializeField] private float _preDuration;
    [SerializeField] private float _duration;
    

    private IEnumerator FadeInCanvasGroup()
    {
        _deathCanvasGroup.gameObject.SetActive(true);

        yield return new WaitForSeconds(_preDuration);

        float elapsedTime = 0f;

        while (elapsedTime < _duration)
        {
            _deathCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsedTime / _duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _deathCanvasGroup.alpha = 1;
    }

    public void StartFadeIn()
    {
        StartCoroutine(FadeInCanvasGroup());
    }
}
