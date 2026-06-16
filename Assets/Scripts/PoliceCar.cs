using System.Collections;
using UnityEngine;

public class PoliceCar : MonoBehaviour
{
    [SerializeField] private GameObject _policeCar;

    [SerializeField] private float _speed;
    [SerializeField] private float _waitTime;
    [SerializeField] private float _turnTime;

    [SerializeField] private bool _useAlternativePath;

    private Vector2 _pointA;
    private Vector2 _pointB;
    private Vector2 _currentTarget;

    void Start()
    {
        _pointA = _policeCar.transform.position;
        if (!_useAlternativePath)
        {
            _pointB = new Vector2(-_pointA.x, _pointA.y);
        } else
        {
            _pointB = new Vector2(_pointA.x, -_pointA.y);
        }
        _currentTarget = _pointB;
        StartCoroutine(MoveAndTurnRoutine());
    }

    IEnumerator MoveAndTurnRoutine()
    {
        while (true)
        {
            while (Vector2.Distance(_policeCar.transform.position, _currentTarget) > 0.1f)
            {
                _policeCar.transform.position = Vector2.MoveTowards(_policeCar.transform.position, _currentTarget, _speed * Time.deltaTime);
                yield return null;
            }

            if ((_policeCar.transform.eulerAngles.z == 0 || _policeCar.transform.eulerAngles.z == 360) && !_useAlternativePath)
                _policeCar.transform.rotation = Quaternion.Euler(0, 0, 180);
            else if ((_policeCar.transform.eulerAngles.z == 90 || _policeCar.transform.eulerAngles.z == 450) && _useAlternativePath)
                _policeCar.transform.rotation = Quaternion.Euler(0, 0, -90);
            else
                if (!_useAlternativePath)
                    _policeCar.transform.rotation = Quaternion.Euler(0, 0, 0);
                else
                _policeCar.transform.rotation = Quaternion.Euler(0, 0, 90);

            yield return new WaitForSeconds(_waitTime);

            _currentTarget = _currentTarget == _pointA ? _pointB : _pointA;
        }
    }
}
