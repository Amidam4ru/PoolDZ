using UnityEngine;

[RequireComponent (typeof(ColorChanger))]
[RequireComponent (typeof (LifeTimer))]
public class Cube : MonoBehaviour
{
    private ColorChanger _colorChanger;
    private LifeTimer _lifeTimer;
    private bool _isRegisteredCollision;

    private void Awake()
    {
        _colorChanger = GetComponent<ColorChanger>();
        _lifeTimer = GetComponent<LifeTimer>();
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
            _lifeTimer.Run();
        }
    }
}
