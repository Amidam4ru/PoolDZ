using System;
using System.Collections;
using UnityEngine;

[RequireComponent (typeof (Cube))]
public class LifeTimer : MonoBehaviour
{
    [SerializeField] [Min(1)] private float _minLiveTime = 2f;
    [SerializeField] private float _maxLiveTime = 6f;

    private WaitForSeconds _deathDelay;
    private Coroutine _liveCoroutine;

    public event Action<Cube> Dead;

    private void OnValidate()
    {
        if (_maxLiveTime < _minLiveTime)
            _maxLiveTime = _minLiveTime + 1;
    }

    public void Run()
    {
        if (_liveCoroutine != null)
        {
            StopCoroutine( _liveCoroutine);
        }

        _liveCoroutine = StartCoroutine(Live());
    }

    private IEnumerator Live()
    {
        _deathDelay = new WaitForSeconds(UnityEngine.Random.Range(_minLiveTime, _maxLiveTime));
        yield return _deathDelay;
        Dead?.Invoke(gameObject.GetComponent<Cube>());
    }
}
