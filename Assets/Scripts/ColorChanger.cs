using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        _renderer.material = new Material(_renderer.material);
    }

    private void OnEnable()
    {
        _renderer.material.color = Color.white;
    }

    public void AssignRandomColor()
    {
        _renderer.material.color = Random.ColorHSV();
    }
}
