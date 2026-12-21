using UnityEngine;

public class FreezeShell : MonoBehaviour
{
    [SerializeField] FreezeStatus _freeze;
    [SerializeField] Health _health;
    [SerializeField] Renderer _renderer;
    [SerializeField] float _minAlpha = 0.1f;
    [SerializeField] float _maxAlpha = 0.35f;
    [SerializeField] float _frozenAlpha = 0.55f;
    [SerializeField] private Color _frozenColor = new Color(0.9f, 0.97f, 1f);

    private Material _material;
    private Color _baseColor;

    private void Awake()
    {
        _material = _renderer.material;
        _baseColor = _material.color;
    }

    void Update()
    {
        if (_health.IsDead || _freeze.Chill <= 0f)
        {
            _renderer.enabled = false;
            return;
        }
        else
        {
            _renderer.enabled = true;
            float alpha = _freeze.IsFrozen ? _frozenAlpha : Mathf.Lerp(_minAlpha, _maxAlpha, _freeze.Chill);
            Color color = _freeze.IsFrozen ? _frozenColor : _baseColor;
            color.a = alpha;
            _material.color = color;
        }
    }
}
