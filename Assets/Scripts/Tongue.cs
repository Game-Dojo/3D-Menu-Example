using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class Tongue : MonoBehaviour
{
    [SerializeField] private InputActionReference mouseClick;
    [SerializeField] private LayerMask interactLayerMask;
    
    [Header("Tongue")] 
    [SerializeField] private float animationDuration = 0.1f;
    [SerializeField] private float middleBounceDuration = 0.1f;
    [SerializeField] private float middleCurve = 0.06f;
    [SerializeField] private Ease mainTweenEasing = Ease.InQuad;
    [SerializeField] private Ease middleTweenEasing = Ease.OutCubic;
    
    private SplineContainer _container;
    private SplineExtrude _extrude;
    private Ray _mouseRay;

    private bool _isShooting = false;
    
    private Card _selectedCard;
    private void Awake()
    {
        _container = GetComponent<SplineContainer>();
        _extrude = GetComponent<SplineExtrude>();
    }
    
    private void OnEnable()
    {
        mouseClick.action.performed += OnClick;
        mouseClick.action.canceled += OnRelease;
    }

    private void OnDisable()
    {
        mouseClick.action.performed -= OnClick;
        mouseClick.action.canceled -= OnRelease;
    }

    private void OnClick(InputAction.CallbackContext ctx)
    {
        if (_isShooting) return;
        _isShooting = true;
        ShootTongue();
    }
    
    private void OnRelease(InputAction.CallbackContext ctx)
    {
        _isShooting = false;
        RetryTongue();

        if (!_selectedCard) return;
        if (!_selectedCard.CanDrag()) return;
        var target = transform.parent.position;
        _selectedCard.transform.DOMove(target, animationDuration).OnComplete(() => _selectedCard.gameObject.SetActive(false));
    }
    
    private void ShootTongue()
    {
        var mousePos = Mouse.current.position.ReadValue();
        var mouseRay = Camera.main.ScreenPointToRay(mousePos);
        
        Physics.Raycast(mouseRay, out RaycastHit hit, Mathf.Infinity, interactLayerMask);
        Debug.DrawRay(mouseRay.origin, mouseRay.direction * hit.distance, Color.red);
        
        if (!hit.collider) return;

        if (hit.collider.TryGetComponent(out Card card))
        {
            _selectedCard = card;
            _selectedCard.transform.DOShakeRotation(0.4f, 1.5f).SetDelay(animationDuration).OnComplete(() => _selectedCard.Pressed());
        }
        
        _extrude.Range = Vector2.zero;
        
        var endKnot = _container.Spline[2];
        endKnot.Position = transform.InverseTransformPoint(hit.point);
        endKnot.Rotation = Quaternion.LookRotation(-hit.normal);
        _container.Spline[2] = endKnot;
        
        var middleKnot = _container.Spline[1];
        middleKnot.Position = (endKnot.Position - _container.Spline[0].Position) * 0.5f;
        _container.Spline[1] = middleKnot;
        
        DOVirtual.Float(0f, 1.0f, animationDuration, (value) =>
        {
            SetExtrudeRange(value);
        }).SetEase(mainTweenEasing).OnComplete(() => Bounce(middleKnot));
    }

    private void Bounce(BezierKnot knot)
    {
        DOVirtual.Float(0f, 1.0f, middleBounceDuration, (value) =>
        {
            SetMiddlePosition(knot, 1, value);
        }).SetLoops(2, LoopType.Yoyo).SetEase(middleTweenEasing).OnComplete(() =>
        {
            DOVirtual.Float(0f, 1.0f, middleBounceDuration, (value) =>
            {
                SetMiddlePosition(knot, -1, value);
            }).SetLoops(2, LoopType.Yoyo).SetEase(middleTweenEasing); //.OnComplete(RetryTongue);
        });
    }

    private void RetryTongue()
    {
        DOVirtual.Float(1.0f, 0f, animationDuration, (value) =>
        {
            SetExtrudeRange(value);
        }).SetEase(mainTweenEasing);
    }

    private void SetExtrudeRange(float maxValue)
    {
        _extrude.Range = new Vector2(0, maxValue);
        _extrude.Rebuild();
    }
    
    private void SetMiddlePosition( BezierKnot endKnot, float direction, float value)
    {
        var middleMovingKnot = _container.Spline[1];
        middleMovingKnot.Position = ((endKnot.Position - _container.Spline[0].Position) * 0.5f) * (Vector3.right * (middleCurve * direction)) * value;
        _container.Spline[1] = middleMovingKnot;
    }
}