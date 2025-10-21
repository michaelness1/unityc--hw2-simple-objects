using UnityEngine;

public class ColorToggler_NoField : MonoBehaviour
{
    public Color colorA = Color.red;
    public Color colorB = Color.blue;
    public float interval = 1f;
    public KeyCode togglePauseKey = KeyCode.Space;

    private bool _useA = true;
    private float _timer = 0f;
    private bool _paused = false;

    private void Start()
    {
        ApplyColor(colorA);
    }

    private void Update()
    {
        if (Input.GetKeyDown(togglePauseKey))
            _paused = !_paused;

        if (_paused) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            _useA = !_useA;
            ApplyColor(_useA ? colorA : colorB);
        }

        _timer += Time.deltaTime;
        if (_timer >= interval)
        {
            _timer = 0f;
            _useA = !_useA;
            ApplyColor(_useA ? colorA : colorB);
        }
    }

    private void ApplyColor(Color c)
    {
        var r = GetComponent<Renderer>();   // no field needed
        if (r != null) r.material.color = c;
        else Debug.LogError("No Renderer on this GameObject.");
    }
}