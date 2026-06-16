using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    [SerializeField] private GameObject _car;
    [SerializeField] private GameObject _parkingSpot;
    [SerializeField] private GameObject _parkingEffectPrefab;

    [SerializeField] private Color _lineColor;

    [SerializeField] private float _lineWidth;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotationSpeed;

    [SerializeField] private float _targetRotationZ1;
    [SerializeField] private float _targetRotationZ2;

    [SerializeField] private float _offsetForParkingSenterX;
    [SerializeField] private float _offsetForParkingSenterY;

    private List<Vector2> _waypoints = new List<Vector2>();
    private LineRenderer _lineRenderer;

    private bool _isDrawing = false;
    private bool _lineCompleted = false;
    private bool _hasReachedParking = false;
    private bool _parkedAtSpot = false;

    public bool IsDrawing => _isDrawing;
    public bool IsLineCompleted => _lineCompleted;
    public bool HasReachedParking => _hasReachedParking;
    public bool ParkedAtSpot => _parkedAtSpot;

    public delegate void LineCompletedHandler(DrawLine drawLine);
    public event LineCompletedHandler OnLineCompleted;

    public delegate void CarParkedHandler(DrawLine drawLine); 
    public event CarParkedHandler OnCarParked;


    private void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();

        _lineRenderer.startColor = _lineColor;
        _lineRenderer.endColor = _lineColor;
        _lineRenderer.startWidth = _lineWidth;
        _lineRenderer.endWidth = _lineWidth;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartDraw();
        }

        if (Input.GetMouseButton(0) && _isDrawing)
        {
            Drawing();
        }

        if (Input.GetMouseButtonUp(0) && _isDrawing)
        {
            CompleteLine();
        }
    }

    private void StartDraw()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Camera.main.nearClipPlane;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        if (RectTransformUtility.RectangleContainsScreenPoint(_car.GetComponent<RectTransform>(), mousePos, Camera.main))
        {
            _isDrawing = true;
            _waypoints.Clear();
        }
    }

    private void Drawing()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Camera.main.nearClipPlane;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        if (!_isDrawing)
        {
            return;
        }

        if (RectTransformUtility.RectangleContainsScreenPoint(_parkingSpot.GetComponent<RectTransform>(), mousePos, Camera.main))
        {
            CompleteLineAtParking();
            return;
        }

        float minX = 0;
        float maxX = Screen.width;
        float minY = 0;
        float maxY = Screen.height * 0.87f;

        worldPos.x = Mathf.Clamp(worldPos.x, Camera.main.ScreenToWorldPoint(new Vector3(minX, 0, Camera.main.nearClipPlane)).x, Camera.main.ScreenToWorldPoint(new Vector3(maxX, 0, Camera.main.nearClipPlane)).x);
        worldPos.y = Mathf.Clamp(worldPos.y, Camera.main.ScreenToWorldPoint(new Vector3(0, minY, Camera.main.nearClipPlane)).y, Camera.main.ScreenToWorldPoint(new Vector3(0, maxY, Camera.main.nearClipPlane)).y);

        if (!RectTransformUtility.RectangleContainsScreenPoint(_car.GetComponent<RectTransform>(), mousePos, Camera.main))
        {
            if (_lineRenderer.positionCount == 0)
            {
                _waypoints.Add(worldPos);
                _lineRenderer.positionCount = 1;
                _lineRenderer.SetPosition(0, worldPos);
            }
            else
            {
                _waypoints.Add(worldPos);
                _lineRenderer.positionCount = _waypoints.Count;
                _lineRenderer.SetPosition(_waypoints.Count - 1, worldPos);
            }
        }
    }

    private void CompleteLine()
    {
        _isDrawing = false;

        if (!RectTransformUtility.RectangleContainsScreenPoint(_parkingSpot.GetComponent<RectTransform>(), Camera.main.WorldToScreenPoint(_waypoints[_waypoints.Count - 1]), Camera.main))
        {
            ClearLine();
        }
        else
        {
            if (!_lineCompleted)
            {
                _lineCompleted = true;
                _hasReachedParking = true;
                OnLineCompleted?.Invoke(this);
            }
        }
    }

    private void CompleteLineAtParking()
    {
        _isDrawing = false;

        if (!_lineCompleted)
        {
            RectTransform parkingRect = _parkingSpot.GetComponent<RectTransform>();
            if (parkingRect != null)
            {
                Rect parkingBounds = RectTransformUtility.PixelAdjustRect(parkingRect, parkingRect.GetComponentInParent<Canvas>());

                Vector3 mousePos = Input.mousePosition;
                mousePos.z = Camera.main.nearClipPlane;
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                Vector2 clampedPos = new Vector2(
                    Mathf.Clamp(worldPos.x, parkingBounds.xMin, parkingBounds.xMax),
                    Mathf.Clamp(worldPos.y, parkingBounds.yMin, parkingBounds.yMax)
                );

                _waypoints.Add(clampedPos);
                _waypoints = SmoothLine(_waypoints);
                RemovePointsInsideParking();
                UpdateLineRenderer();

                _lineCompleted = true;
                _hasReachedParking = true;
                OnLineCompleted?.Invoke(this);
            }
        }
    }

    private void RemovePointsInsideParking()
    {
        RectTransform parkingRect = _parkingSpot.GetComponent<RectTransform>();
        if (parkingRect != null)
        {
            Rect parkingBounds = RectTransformUtility.PixelAdjustRect(parkingRect, parkingRect.GetComponentInParent<Canvas>());

            _waypoints.RemoveAll(point =>
            {
                Vector2 screenPoint = Camera.main.WorldToScreenPoint(point);
                return RectTransformUtility.RectangleContainsScreenPoint(parkingRect, screenPoint, Camera.main);
            });
        }
    }

    private void ClearLine()
    {
        _waypoints.Clear();
        _lineRenderer.positionCount = 0;
        _lineCompleted = false;
        _hasReachedParking = false;
    }

    private void UpdateLineRenderer()
    {
        _lineRenderer.positionCount = _waypoints.Count;
        for (int i = 0; i < _waypoints.Count; i++)
        {
            _lineRenderer.SetPosition(i, _waypoints[i]);
        }
    }

    private List<Vector2> SmoothLine(List<Vector2> points)
    {
        if (points.Count < 2)
            return points;

        List<Vector2> smoothedPoints = new List<Vector2>();

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector2 p0 = points[i];
            Vector2 p1 = points[i + 1];

            smoothedPoints.Add(p0);

            Vector2 controlPoint1 = p0 + (p1 - p0) * 0.33f;
            Vector2 controlPoint2 = p0 + (p1 - p0) * 0.67f;

            for (int j = 1; j <= 10; j++)
            {
                float t = j / 10f;
                Vector2 point = CalculateBezierPoint(t, p0, controlPoint1, controlPoint2, p1);
                smoothedPoints.Add(point);
            }
        }

        smoothedPoints.Add(points[points.Count - 1]);
        return smoothedPoints;
    }

    private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector2 point = uuu * p0;
        point += 3 * uu * t * p1;
        point += 3 * u * tt * p2;
        point += ttt * p3;

        return point;
    }

    private IEnumerator MoveAlongPath()
    {
        int currentPointIndex = 0;

        while (currentPointIndex < _waypoints.Count)
        {
            Vector2 targetPosition = _waypoints[currentPointIndex];
            while (Vector2.Distance((Vector2)_car.transform.position, targetPosition) > 0.1f)
            {
                Vector2 currentPosition = (Vector2)_car.transform.position;
                Vector2 direction = (targetPosition - currentPosition).normalized;

                _car.transform.position = Vector2.MoveTowards(currentPosition, targetPosition, _moveSpeed * Time.deltaTime);

                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                float currentAngle = _car.transform.rotation.eulerAngles.z;

                float smoothedAngle = Mathf.LerpAngle(currentAngle, targetAngle, _rotationSpeed * Time.deltaTime);
                _car.transform.rotation = Quaternion.Euler(0, 0, smoothedAngle);

                UpdateVisibleLine(currentPointIndex);
                yield return null;
            }
            currentPointIndex++;
        }

        StartCoroutine(MoveToParkingSpot());
    }

    private void UpdateVisibleLine(int currentIndex)
    {
        if (currentIndex >= _waypoints.Count) return;

        _lineRenderer.positionCount = _waypoints.Count - currentIndex;
        for (int i = currentIndex; i < _waypoints.Count; i++)
        {
            _lineRenderer.SetPosition(i - currentIndex, _waypoints[i]);
        }
    }

    private IEnumerator MoveToParkingSpot()
    {
        _lineRenderer.positionCount = 0;

        Vector2 parkingCenter = _parkingSpot.transform.position;
        Vector2 startPosition = _car.transform.position;
        Quaternion startRotation = _car.transform.rotation;
        float elapsedTime = 0f;
        float moveDuration = 0.45f;

        float currentRotationZ = _car.transform.rotation.eulerAngles.z;
        float targetRotationZ;
        Vector2 targetPosition;

        if (Mathf.Abs(Mathf.DeltaAngle(currentRotationZ, _targetRotationZ1)) < Mathf.Abs(Mathf.DeltaAngle(currentRotationZ, _targetRotationZ2)))
        {
            targetRotationZ = _targetRotationZ1;
            targetPosition = parkingCenter + new Vector2(_offsetForParkingSenterX, _offsetForParkingSenterY);
        }
        else
        {
            targetRotationZ = _targetRotationZ2;
            targetPosition = parkingCenter + new Vector2(-_offsetForParkingSenterX, -_offsetForParkingSenterY);
        }

        while (elapsedTime < moveDuration)
        {
            _car.transform.position = Vector2.Lerp(startPosition, targetPosition, elapsedTime / moveDuration);
            _car.transform.rotation = Quaternion.Lerp(startRotation, Quaternion.Euler(new Vector3(0, 0, targetRotationZ)), elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _car.transform.position = targetPosition;
        _car.transform.SetParent(_parkingSpot.transform);
        _car.transform.rotation = Quaternion.Euler(new Vector3(0, 0, targetRotationZ));

        _car.transform.GetChild(0).gameObject.SetActive(false);

        Instantiate(_parkingEffectPrefab, parkingCenter, Quaternion.identity);

        _parkedAtSpot = true;
        OnCarParked?.Invoke(this);
    }

    public void StartMovingCar()
    {
        if (!_lineCompleted) return;

        StartCoroutine(MoveAlongPath());

        _car.transform.GetChild(0).gameObject.SetActive(true);
    }
}
