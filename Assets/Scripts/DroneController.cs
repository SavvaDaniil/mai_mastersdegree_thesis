using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Splines.SplineInstantiate;

public class DroneController : MonoBehaviour
{
    [SerializeField]
    public Transform DroneVisual;

    [SerializeField]
    private bool isAutopilotActive = true;

    private Rigidbody DroneRigidbody;

    private float _targetUpForce, _currentUpForce, 
        _targetForwardForce, _currentForwardForce, 
        _targetRollForce, _currentRollForce, 
        _targetYawAngle, _currentYawAngle;
    private float _hoverForce;
    private Vector3 _droneVelocity;
    private bool _isActiveThrust = false;
    private bool _isActiveForwardForce = false;
    private bool _isActiveRollForce = false;

    private PlayerInput _playerInput;

    float forwardBackwardAngle = 0.0f, leftRightAngle = 0.0f;

    [SerializeField]
    float speed = 1.3f, angle = 25f;

    bool _isOnGround = false;

    // Start is called before the first frame update
    void Start()
    {
        if(DroneVisual == null)
        {
            Debug.LogError("DroneVisual is empty");
            this.enabled = false;
        }
        DroneRigidbody = GetComponent<Rigidbody>();
        _hoverForce = Physics.gravity.magnitude * DroneRigidbody.mass;

        _playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isAutopilotActive)
        {
            Controls();
        }
    }

    private void FixedUpdate()
    {
        _currentUpForce = Mathf.Lerp(_currentUpForce, _targetUpForce, Time.fixedDeltaTime * 10.0f);
        _currentUpForce = Mathf.Clamp(_currentUpForce, _hoverForce - 10f, _hoverForce + 10.0f);

        _droneVelocity = DroneRigidbody.linearVelocity;
        Vector3 localVel = transform.InverseTransformDirection(_droneVelocity);
        if (!_isActiveThrust)
        {
            //_droneVelocity.y = Mathf.Lerp(_droneVelocity.y, 0, Time.fixedDeltaTime * 4f);
            ////DroneRigidbody.linearVelocity = _droneVelocity;

            //float dampingY = Mathf.Lerp(0, -DroneRigidbody.linearVelocity.y, Time.fixedDeltaTime * 4f);
            //DroneRigidbody.AddForce(new Vector3(0, dampingY, 0), ForceMode.VelocityChange);

            localVel.y = Mathf.Lerp(localVel.y, 0, Time.fixedDeltaTime * 4f);
        }

        _currentForwardForce = Mathf.Lerp(_currentForwardForce, _targetForwardForce, Time.fixedDeltaTime * 10.0f);
        if (!_isActiveForwardForce)
        {
            //_droneVelocity.z = Mathf.Lerp(_droneVelocity.z, 0, Time.fixedDeltaTime * 4f);
            ////DroneRigidbody.linearVelocity = _droneVelocity;

            //float dampingZ = Mathf.Lerp(0, -DroneRigidbody.linearVelocity.z, Time.fixedDeltaTime * 4f);
            //DroneRigidbody.AddForce(new Vector3(0, 0, dampingZ), ForceMode.VelocityChange);

            localVel.z = Mathf.Lerp(localVel.z, 0, Time.fixedDeltaTime * 4f);
        }

        //движение вбок
        _currentRollForce = Mathf.Lerp(_currentRollForce, _targetRollForce, Time.fixedDeltaTime * 10.0f);
        if (!_isActiveRollForce)
        {
            //_droneVelocity.x = Mathf.Lerp(_droneVelocity.x, 0, Time.fixedDeltaTime * 4f);
            ////DroneRigidbody.linearVelocity = _droneVelocity;

            //float dampingX = Mathf.Lerp(0, -DroneRigidbody.linearVelocity.x, Time.fixedDeltaTime * 4f);
            //DroneRigidbody.AddForce(new Vector3(dampingX, 0, 0), ForceMode.VelocityChange);

            localVel.x = Mathf.Lerp(localVel.x, 0, Time.fixedDeltaTime * 4f);
        }

        // Возвращаем обратно в мировые координаты
        _droneVelocity = transform.TransformDirection(localVel);

        // Теперь записываем очищенную скорость
        DroneRigidbody.linearVelocity = _droneVelocity;

        //DroneRigidbody.linearVelocity = _droneVelocity;

        //Перемещение
        //DroneRigidbody.AddRelativeForce(new Vector3(_currentRollForce, _currentUpForce, _currentForwardForce), ForceMode.Acceleration);
        //DroneRigidbody.AddForce(Physics.gravity, ForceMode.Acceleration);//зачем-то гравитацию
        DroneRigidbody.AddForce(Vector3.up * _currentUpForce, ForceMode.Acceleration);
        DroneRigidbody.AddRelativeForce(new Vector3(_currentRollForce, 0, _currentForwardForce), ForceMode.Acceleration);

        //Поворот
        //_currentYawAngle = Mathf.Lerp(_currentYawAngle, _targetYawAngle, Time.fixedDeltaTime * 5f);//это для плавного
        DroneRigidbody.MoveRotation(DroneRigidbody.rotation * Quaternion.Euler(0, _targetYawAngle * Time.fixedDeltaTime, 0));



        //transform.localEulerAngles = Vector3.back * leftRightAngle + Vector3.right * forwardBackwardAngle;//Это работает
        //DroneVisual.localEulerAngles = new Vector3(forwardBackwardAngle, 0f, -leftRightAngle);

        //Наклоны внешнего визуального, НЕ ФИЗИЧЕСКОГО тела дрона
        DroneVisual.localRotation = Quaternion.Euler(forwardBackwardAngle, 0, -leftRightAngle);
    }

    void Controls()
    {
        if(_playerInput.actions["AltitudeUp"].IsPressed())//if (Input.GetKey(KeyCode.LeftShift))
        {
            _targetUpForce = _hoverForce + 4f;//10 * speed;
            _isActiveThrust = true;
            _isOnGround = false;
        }
        else if (_playerInput.actions["AltitudeDown"].IsPressed())//else if (Input.GetKey(KeyCode.LeftControl))
        {
            _targetUpForce = _hoverForce - 4f;//8;
            _isActiveThrust = true;
        }
        else
        {
            _targetUpForce = _hoverForce;
            _isActiveThrust = false;
        }

        
        if (_playerInput.actions["PitchForward"].IsPressed()) //if (Input.GetKey(KeyCode.W))
        {
        forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, angle, Time.deltaTime);
        //forwardBackwardAxis = speed;
        _targetForwardForce = speed;
        _isActiveForwardForce = true;
        }
        else if (_playerInput.actions["PitchBackward"].IsPressed()) //else if (Input.GetKey(KeyCode.S))
        {
        forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, -angle, Time.deltaTime);
        //forwardBackwardAxis = -speed;
        _targetForwardForce = -speed;
        _isActiveForwardForce = true;
        }
        else
        {
            forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, 0, Time.deltaTime);
            //forwardBackwardAxis = 0;
            _targetForwardForce = 0;
            _isActiveForwardForce = false;
        }


        if (_playerInput.actions["RollRight"].IsPressed())//if (Input.GetKey(KeyCode.D))
        {
            leftRightAngle = Mathf.Lerp(leftRightAngle, angle, Time.deltaTime);
            //leftRightAxis = speed;
            _targetRollForce = speed;
            _isActiveRollForce = true;
        }
        else if (_playerInput.actions["RollLeft"].IsPressed())//else if (Input.GetKey(KeyCode.A))
        {
            leftRightAngle = Mathf.Lerp(leftRightAngle, -angle, Time.deltaTime);
            //leftRightAxis = -speed;
            _targetRollForce = -speed;
            _isActiveRollForce = true;
        }
        else
        {
            leftRightAngle = Mathf.Lerp(leftRightAngle, 0, Time.deltaTime);
            //leftRightAxis = 0;
            _targetRollForce = 0;
            _isActiveRollForce = false;
        }



        if (_playerInput.actions["YawRight"].IsPressed())
        {
            _targetYawAngle = 120;// Mathf.Lerp(_targetYawAngle, 120f, Time.deltaTime);
        } else if (_playerInput.actions["YawLeft"].IsPressed())
        {
            _targetYawAngle = -120;// Mathf.Lerp(_targetYawAngle, -120f, Time.deltaTime);
        } else
        {
            _targetYawAngle = 0;// Mathf.Lerp(_targetYawAngle, 0, Time.deltaTime);
        }


        if (_isActiveForwardForce && _isActiveRollForce)
        {
            _targetForwardForce /= 2;
            _targetRollForce /= 2;
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            _isOnGround = true;
        }
    }

    /// <summary>
    /// Увеличение тяги
    /// </summary>
    public void ThristUp()
    {
        _targetUpForce = _hoverForce + 4f;
        _isActiveThrust = true;
        _isOnGround = false;
    }
    /// <summary>
    /// Уменьшение тяги
    /// </summary>
    public void ThristDown()
    {
        _targetUpForce = _hoverForce - 4f;
        _isActiveThrust = true;
    }
    public void ThristStabilize()
    {
        _targetUpForce = _hoverForce;
        _isActiveThrust = false;
    }

    /// <summary>
    /// Тангаж вперед, нос вниз
    /// </summary>
    public void PitchForward()
    {
        forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, angle, Time.deltaTime);
        _targetForwardForce = speed;
        _isActiveForwardForce = true;
    }
    /// <summary>
    /// Тангаж назад, нос вверх
    /// </summary>
    public void PitchBackward()
    {
        forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, -angle, Time.deltaTime);
        _targetForwardForce = -speed;
        _isActiveForwardForce = true;
    }
    public void PitchStabilize()
    {
        forwardBackwardAngle = Mathf.Lerp(forwardBackwardAngle, 0, Time.deltaTime);
        _targetForwardForce = 0;
        _isActiveForwardForce = false;
    }
    /// <summary>
    /// Рыскание вправо
    /// </summary>
    public void YawRight()
    {
        _targetYawAngle = 120;
    }
    /// <summary>
    /// Рыскание влево
    /// </summary>
    public void YawLeft()
    {
        _targetYawAngle = -120;
    }
    public void YawStabilize()
    {
        _targetYawAngle = 0;
    }

    /// <summary>
    /// Крен вправо
    /// </summary>
    public void RollRight()
    {
        leftRightAngle = Mathf.Lerp(leftRightAngle, angle, Time.deltaTime);
        _targetRollForce = speed;
        _isActiveRollForce = true;
    }
    /// <summary>
    /// Крен влево
    /// </summary>
    public void RollLeft()
    {
        leftRightAngle = Mathf.Lerp(leftRightAngle, -angle, Time.deltaTime);
        _targetRollForce = -speed;
        _isActiveRollForce = true;
    }
    public void RollStabilize()
    {
        leftRightAngle = Mathf.Lerp(leftRightAngle, 0, Time.deltaTime);
        _targetRollForce = 0;
        _isActiveRollForce = false;
    }


    //public void OnTriggerStay(Collider other)
    //{
    //    if (other.CompareTag("SpoofingZone"))
    //    {

    //    }
    //}
}
