using UnityEngine;

public class FingerMovement : MonoBehaviour
{
    [SerializeField] private RectTransform _fingerLeft;
    [SerializeField] private RectTransform _fingerRight;

    [SerializeField] private RectTransform _fingerLeftStartPosition;
    [SerializeField] private RectTransform _fingerLeftEndPosition;

    [SerializeField] private RectTransform _fingerRightStartPosition;
    [SerializeField] private RectTransform _fingerRightEndPosition;

    [SerializeField] private float _moveDuration = 2f;

    private bool _isMoving = true;
    private Vector2 _image1Target;
    private Vector2 _image2Target;
    private float _timeElapsed;


    private void Start()
    {
        MoveImagesToStart();
    }

    private void Update()
    {
        if (_isMoving)
        {
            MoveFinger();
        }

        if (Input.GetMouseButtonDown(0))
        {
            _isMoving = false;
            _fingerLeft.gameObject.SetActive(false);
            _fingerRight.gameObject.SetActive(false);
        }
    }

    private void MoveFinger()
    {
        _timeElapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_timeElapsed / _moveDuration);

        _fingerLeft.anchoredPosition = Vector2.Lerp(_image1Target, _fingerLeftEndPosition.anchoredPosition, t);
        _fingerRight.anchoredPosition = Vector2.Lerp(_image2Target, _fingerRightEndPosition.anchoredPosition, t);

        if (t >= 1f)
        {
            MoveImagesToStart();
        }
    }

    private void MoveImagesToStart()
    {
        _fingerLeft.anchoredPosition = _fingerLeftStartPosition.anchoredPosition;
        _fingerRight.anchoredPosition = _fingerRightStartPosition.anchoredPosition;

        _image1Target = _fingerLeftStartPosition.anchoredPosition;
        _image2Target = _fingerRightStartPosition.anchoredPosition;

        _timeElapsed = 0f;
        _isMoving = true;
    }
}
