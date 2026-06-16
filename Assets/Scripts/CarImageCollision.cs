using UnityEngine;

public class CarImageCollision : MonoBehaviour
{
    [SerializeField] private DeathCanvasFader _deathCanvasFaderScript;

    [SerializeField] private GameObject _explosionPrefab;
    private static bool _explosionSpawned = false;

    private void Start()
    {
        _explosionSpawned = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameObject.CompareTag("Car"))
        {
            transform.parent.gameObject.SetActive(false);

            Vector3 carPosition = transform.position;
            carPosition.z = 0;

            Instantiate(_explosionPrefab, carPosition, Quaternion.identity);
        }

        if (!_explosionSpawned)
        {
            _deathCanvasFaderScript.StartFadeIn();

            _explosionSpawned = true;
        }
    }
}
