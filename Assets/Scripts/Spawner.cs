using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private int _capasity = 15;
    [SerializeField] private int _maxSize = 30;
    [SerializeField] private float _delayTime = 10f;

    [SerializeField] private Transform _upLeftPoint;
    [SerializeField] private Transform _downRightPoint;

    private ObjectPool<Cube> _cubesPool;
    private WaitForSeconds _sleepTime;
    private Coroutine _createCubeCorutine;
    private List<LifeTimer> _lifeTimers;

    private void Awake()
    {
        _lifeTimers = new List<LifeTimer>();

        _cubesPool = new ObjectPool<Cube>(
            createFunc: () => InstantiateCube(),
            actionOnGet: (cube) => ActionOnGet(cube),
            actionOnRelease: (cube) => cube.gameObject.SetActive(false),
            actionOnDestroy: (cube) => Destroy(cube.gameObject),
            collectionCheck: true,
            defaultCapacity: _capasity,
            maxSize: _maxSize
            );
    }

    private void Start()
    {
        _sleepTime = new WaitForSeconds(_delayTime);
        _createCubeCorutine = StartCoroutine(CreateCube());
    }

    private void OnDisable()
    {
        foreach (LifeTimer lifeTimer in _lifeTimers)
        {
            lifeTimer.Dead -= Release;
        }
    }

    private void ActionOnGet(Cube cube)
    {
        float xPosition = Random.Range(_upLeftPoint.position.x, _downRightPoint.position.x);
        float zPosition = Random.Range(_upLeftPoint.position.z, _downRightPoint.position.z);

        cube.transform.localPosition = new Vector3 (xPosition, transform.position.y, zPosition);
        cube.gameObject.SetActive(true);
    }

    private void Release(Cube cube)
    {
        _cubesPool.Release(cube);
    }

    private Cube InstantiateCube()
    {
        Cube cube = Instantiate(_cubePrefab);

        if (cube.gameObject.TryGetComponent(out LifeTimer lifeTimer))
        {
            lifeTimer.Dead += Release;
            _lifeTimers.Add(lifeTimer);
        }
        
        return cube;
    }

    private IEnumerator CreateCube()
    {
        bool isWork = true;

        while (isWork)
        {
            _cubesPool.Get();
            yield return _sleepTime;
        }
    }
}
