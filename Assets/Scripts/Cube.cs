using System;
using System.Collections;
using UnityEngine;

[RequireComponent (typeof(ColorChanger))]
public class Cube : MonoBehaviour
{
    [SerializeField][Min(1)] private float _minLiveTime = 2f;
    [SerializeField] private float _maxLiveTime = 6f;

    private ColorChanger _colorChanger;
    private bool _isRegisteredCollision;
    private WaitForSeconds _deathDelay;
    private Coroutine _liveCoroutine;

    public event Action<Cube> Dead;

    private void OnValidate()
    {
        if (_maxLiveTime < _minLiveTime)
            _maxLiveTime = _minLiveTime + 1;
    }

    private void Awake()
    {
        _colorChanger = GetComponent<ColorChanger>();
    }

    private void OnEnable()
    {
        _isRegisteredCollision = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out ColorTriggerPlatform colorTriggerPlatform) && _isRegisteredCollision == false)
        {
            _isRegisteredCollision = true;
            _colorChanger.AssignRandomColor();

            if (_liveCoroutine != null)
            {
                StopCoroutine(_liveCoroutine);
            }

            _liveCoroutine = StartCoroutine(Live());
        }
    }

    private IEnumerator Live()
    {
        _deathDelay = new WaitForSeconds(UnityEngine.Random.Range(_minLiveTime, _maxLiveTime));
        yield return _deathDelay;
        Dead?.Invoke(this);
    }
}
