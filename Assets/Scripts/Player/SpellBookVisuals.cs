using UnityEngine;
using UnityEngine.Events;

public class SpellBookVisuals : MonoBehaviour
{
    [SerializeField] private PlayerCaster _caster;
    [SerializeField] private Transform _pagePivot;
    [SerializeField] private Light _glow;

    [SerializeField] private float _turnDuration = 0.35f;
    [SerializeField] private float _pageStartAngle = 12.4f;
    [SerializeField] private float _pageEndAngle = 167.6f;

    [SerializeField] private Vector3 _kickOffset = new Vector3(0f, 0.012f, -0.05f);
    [SerializeField] private float _kickAngle = -16f;
    [SerializeField] private float _kickDuration = 0.3f;
    [SerializeField] private float _fullKickCooldown = 0.4f;
    [SerializeField] private float _glowIntensity = 0.015f;

    [SerializeField] private UnityEvent _onPageTurned;

    private SkinnedMeshRenderer _page;
    private SpellData _lastSpell;
    private Vector3 _restPosition;
    private Quaternion _restRotation;
    private float _turnProgress = 1f;
    private float _kick;
    private float _kickStrength;

    private void Awake()
    {
        _page = _pagePivot.GetComponentInChildren<SkinnedMeshRenderer>();
        _page.enabled = false;
        _glow.intensity = 0f;
        _restPosition = transform.localPosition;
        _restRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        _caster.SelectedChanged += OnSelectedChanged;
        _caster.SpellCast += OnSpellCast;
    }

    private void OnDisable()
    {
        _caster.SelectedChanged -= OnSelectedChanged;
        _caster.SpellCast -= OnSpellCast;
    }

    private void OnSelectedChanged(SpellData spell)
    {
        if (_lastSpell != null && _lastSpell != spell)
        {
            _turnProgress = 0f;
            _page.enabled = true;
            _onPageTurned.Invoke();
        }
        _lastSpell = spell;
    }

    private void OnSpellCast(SpellData spell)
    {
        _kick = 1f;
        _kickStrength = Mathf.Clamp01(spell.Cooldown / _fullKickCooldown);
        _glow.color = spell.GlowColor;
    }

    private void Update()
    {
        UpdatePage();
        UpdateKick();
    }

    private void UpdatePage()
    {
        if (!_page.enabled)
        {
            return;
        }
        _turnProgress = Mathf.MoveTowards(_turnProgress, 1f, Time.deltaTime / _turnDuration);
        float angle = Mathf.SmoothStep(_pageStartAngle, _pageEndAngle, _turnProgress);
        _pagePivot.localRotation = Quaternion.Euler(0f, angle, 0f);
        _page.SetBlendShapeWeight(0, Mathf.Sin(_turnProgress * Mathf.PI) * 100f);
        if (_turnProgress >= 1f)
        {
            _page.enabled = false;
        }
    }

    private void UpdateKick()
    {
        _kick = Mathf.MoveTowards(_kick, 0f, Time.deltaTime / _kickDuration);
        float eased = _kick * _kick;
        float move = eased * _kickStrength;
        transform.localPosition = _restPosition + _kickOffset * move;
        transform.localRotation = _restRotation * Quaternion.Euler(_kickAngle * move, 0f, 0f);
        _glow.intensity = _glowIntensity * eased;
    }
}
