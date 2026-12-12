using JUtils;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;



public class CameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float _zoomSpeed = 1f;
    [Space]
    [SerializeField] private float          _maxHeight = 40f;
    [SerializeField] private AnimationCurve _heightCurve;
    [SerializeField] private float          _maxDistance = 1f;
    [SerializeField] private AnimationCurve _distanceCurve;
    [SerializeField] private float          _currentTime;
    [SerializeField] private AnimationCurve _timeCurve;
    
    [Header("Buttons")]
    [SerializeField] private KeyCode _dragMove     = KeyCode.Mouse2;
    [SerializeField] private KeyCode _anchorRotate = KeyCode.Mouse1;
    [SerializeField] private KeyCode _forward      = KeyCode.W;
    [SerializeField] private KeyCode _left         = KeyCode.A;
    [SerializeField] private KeyCode _backward     = KeyCode.S;
    [SerializeField] private KeyCode _right        = KeyCode.D;
    
    [Header("Anchored Options")]
    [SerializeField] private float _dragSpeed = 5f;
    [SerializeField] private float _anchorSpeed = 1f;
    [SerializeField] private AnimationCurve _anchorCurve;
    
    [Header("Movement Options")]
    [SerializeField] private float _moveSpeed    = 1f;
    [SerializeField] private AnimationCurve _moveCurve;
    [SerializeField] private Vector2 _movementClamp;
    
    private Camera    _camera;
    private Transform _trolley;
    private float     _scrollVel;
    private Rigidbody _rb;
    
    [HideInInspector] public new Transform transform;

    private float _scrollD = 0;


    private void Start()
    {
        transform = base.transform;
        _trolley = transform.parent;
        _camera  = Camera.main;
        
        _rb = _trolley.GetComponent<Rigidbody>();
    }


    private void FixedUpdate()
    {
        //  Scroll handler
        
        float damp   = _scrollD == 0 ? .01f : .05f;

        _scrollVel = Mathf.MoveTowards(_scrollVel, _scrollD, damp);
        _currentTime = Mathf.Clamp01(_scrollVel * _zoomSpeed + _currentTime);
        
        _scrollD = 0;
    }


    private void Update()
    {   
        float t = _timeCurve.Evaluate(_currentTime);
        
        //  Mouse movement
        
        if (!EventSystem.current.IsPointerOverGameObject()) {
            
            _scrollD -= Input.GetAxis("Mouse ScrollWheel");
     
            float mouseMoveY = Input.GetAxis("Mouse Y");
            float mouseMoveX = Input.GetAxis("Mouse X");
        
            //  Horizontal rotation
            
            if (Input.GetKey(_anchorRotate))
            {
                float speed = _anchorCurve.Evaluate(t) * _anchorSpeed;
                _trolley.Rotate(Vector3.up, mouseMoveX * speed);
            }
            
            //  Drag move
            
            if (Input.GetKey(_dragMove)) {
                float speed = _heightCurve.Evaluate(t) * _dragSpeed;
                
                _trolley.Translate(Vector3.right   * (mouseMoveX * speed));
                _trolley.Translate(Vector3.forward * (mouseMoveY * speed * _camera.aspect));
            }
        }

        // WASD movement

        float horizontal = -Input.GetAxis("Horizontal");
        float vertical   = -Input.GetAxis("Vertical");
        Vector3 vector = new Vector3(horizontal, 0, vertical).ClampMagnitude(1) *
                         (_moveSpeed * _moveCurve.Evaluate(t));
        
        //  Clamping movement
        
        Vector3 pos = _trolley.localPosition;

        if (pos.x < -_movementClamp.x) {
            pos.x = -_movementClamp.x;
            vector.x = 0;
        }

        else if (pos.x > _movementClamp.x) {
            pos.x = _movementClamp.x;
            vector.x = 0;
        }
        
        if (pos.z < -_movementClamp.y) {
            pos.z = -_movementClamp.y;
            vector.z = 0;
        }

        else if (pos.z > _movementClamp.y) {
            pos.z = _movementClamp.y;
            vector.z = 0;
        }
        
        _trolley.localPosition = pos;
        _rb.linearVelocity = _trolley.rotation * vector;
    }


    private void LateUpdate()
    {
        //  Updating vertical position

        float t    = _timeCurve.Evaluate(_currentTime);
        float dist = _maxDistance * _distanceCurve.Evaluate(t);

        transform.localPosition = new Vector3
        {
            y = _maxHeight * _heightCurve.Evaluate(t),
            z = dist
        };

        //  Forcing camera to look at trolley
        
        transform.LookAt(_trolley, _trolley.up);
    }


#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        const int repeat = 5;
        Transform t = _trolley ? _trolley : base.transform.parent;

        Handles.color = Color.red;
        
        for (int i = repeat; i --> 0;) {
            float j = (repeat - i) / (float)repeat;
            float h = _heightCurve.Evaluate(j)   * _maxHeight;
            float d = _distanceCurve.Evaluate(j) * _maxDistance;
            
            Handles.DrawWireDisc(t.position + new Vector3(0,h,0), t.up, d);
        }
    }
#endif
}