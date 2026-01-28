using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

namespace Ezereal
{
    // (Я убрал отсюда Enums, так как они у тебя уже есть в другом файле)

    public class EzerealCarController : MonoBehaviour 
    {
        [Header("Ezereal References")]
        [SerializeField] EzerealLightController ezerealLightController;
        [SerializeField] EzerealSoundController ezerealSoundController;
        [SerializeField] EzerealWheelFrictionController ezerealWheelFrictionController;

        [Header("References")]
        public Rigidbody vehicleRB;
        public WheelCollider frontLeftWheelCollider;
        public WheelCollider frontRightWheelCollider;
        public WheelCollider rearLeftWheelCollider;
        public WheelCollider rearRightWheelCollider;
        WheelCollider[] wheels;

        [SerializeField] Transform frontLeftWheelMesh;
        [SerializeField] Transform frontRightWheelMesh;
        [SerializeField] Transform rearLeftWheelMesh;
        [SerializeField] Transform rearRightWheelMesh;

        [SerializeField] Transform steeringWheel;

        [SerializeField] TMP_Text currentGearTMP_UI;
        [SerializeField] TMP_Text currentGearTMP_Dashboard;

        [SerializeField] TMP_Text currentSpeedTMP_UI;
        [SerializeField] TMP_Text currentSpeedTMP_Dashboard;
        [SerializeField] Slider accelerationSlider;

        [Header("Settings")]
        public bool isStarted = false;

        public float maxForwardSpeed = 100f; 
        public float maxReverseSpeed = 30f; 
        public float horsePower = 1000f; 
        public float brakePower = 2000f; 
        public float handbrakeForce = 3000f; 
        public float maxSteerAngle = 30f; 
        public float steeringSpeed = 5f; 
        public float stopThreshold = 1f; 
        public float decelerationSpeed = 0.5f; 
        public float maxSteeringWheelRotation = 360f; 

        [Header("Drive Type")]
        public DriveTypes driveType = DriveTypes.RWD;

        [Header("Gearbox")]
        public AutomaticGears currentGear = AutomaticGears.Drive;

        [Header("Debug Info")]
        public bool stationary = true;
        [SerializeField] float currentSpeed = 0f;
        [SerializeField] float currentAccelerationValue = 0f;
        [SerializeField] float currentBrakeValue = 0f;
        [SerializeField] float currentHandbrakeValue = 0f;
        [SerializeField] float currentSteerAngle = 0f;
        [SerializeField] float targetSteerAngle = 0f;
        
        // Переменные для RPM (оставил для совместимости)
        [SerializeField] float FrontLeftWheelRPM = 0f;
        [SerializeField] float FrontRightWheelRPM = 0f;
        [SerializeField] float RearLeftWheelRPM = 0f;
        [SerializeField] float RearRightWheelRPM = 0f;

        [SerializeField] float speedFactor = 0f;

        private void Awake()
        {
            wheels = new WheelCollider[]
            {
                frontLeftWheelCollider,
                frontRightWheelCollider,
                rearLeftWheelCollider,
                rearRightWheelCollider,
            };

            if (vehicleRB == null) Debug.LogError("VehicleRB reference is missing!");
        }

        // ==========================================
        // 🔥 УПРАВЛЕНИЕ WASD (UPDATE) 🔥
        // ==========================================
        private void Update()
        {
            if (!isStarted) return;

            // 1. РУЛЬ (A / D)
            float turnInput = Input.GetAxis("Horizontal"); 
            targetSteerAngle = turnInput * maxSteerAngle;

            // 2. ГАЗ и ТОРМОЗ (W / S)
            float moveInput = Input.GetAxis("Vertical");

            if (moveInput > 0) 
            {
                currentAccelerationValue = moveInput;
                currentBrakeValue = 0f;
            }
            else if (moveInput < 0)
            {
                currentAccelerationValue = 0f;
                currentBrakeValue = Mathf.Abs(moveInput);
            }
            else
            {
                currentAccelerationValue = 0f;
                currentBrakeValue = 0f;
            }

            // 3. РУЧНИК (Пробел)
            if (Input.GetKey(KeyCode.Space))
            {
                currentHandbrakeValue = 1f;
                if (ezerealLightController) ezerealLightController.HandbrakeLightOn();
            }
            else
            {
                currentHandbrakeValue = 0f;
                if (ezerealLightController) ezerealLightController.HandbrakeLightOff();
            }
            
            // 4. ПЕРЕДАЧИ (Q / E)
            if (Input.GetKeyDown(KeyCode.Q)) OnDownShift();
            if (Input.GetKeyDown(KeyCode.E)) OnUpShift();
        }

        // ==========================================
        // ЛОГИКА ФИЗИКИ
        // ==========================================

        private void FixedUpdate()
        {
            Acceleration();
            Braking();
            Handbraking();
            Steering();
            Slowdown();
            
            if (steeringWheel) RotateSteeringWheel();

            if (vehicleRB != null)
            {
                #if UNITY_6000_0_OR_NEWER
                currentSpeed = Vector3.Dot(vehicleRB.gameObject.transform.forward, vehicleRB.linearVelocity) * 3.6f;
                #else
                currentSpeed = Vector3.Dot(vehicleRB.gameObject.transform.forward, vehicleRB.velocity) * 3.6f; 
                #endif
                UpdateSpeedText(currentSpeed);
            }

            FrontLeftWheelRPM = frontLeftWheelCollider.rpm;
            FrontRightWheelRPM = frontRightWheelCollider.rpm;
            RearLeftWheelRPM = rearLeftWheelCollider.rpm;
            RearRightWheelRPM = rearRightWheelCollider.rpm;
        }

        void Acceleration()
        {
            if (isStarted)
            {
                if (currentGear == AutomaticGears.Drive)
                {
                    speedFactor = Mathf.InverseLerp(0, maxForwardSpeed, currentSpeed);
                    float currentMotorTorque = Mathf.Lerp(horsePower, 0, speedFactor);

                    if (currentAccelerationValue > 0f && currentSpeed < maxForwardSpeed)
                    {
                        ApplyTorque(currentMotorTorque * currentAccelerationValue);
                    }
                    else
                    {
                        ApplyTorque(0);
                    }
                }

                if (currentGear == AutomaticGears.Reverse)
                {
                    if (currentAccelerationValue > 0f && currentSpeed > -maxReverseSpeed)
                    {
                        ApplyTorque(-horsePower); 
                    }
                    else
                    {
                        ApplyTorque(0);
                    }
                }

                if (accelerationSlider) UpdateAccelerationSlider();
            }
        }

        void ApplyTorque(float torque)
        {
            if (driveType == DriveTypes.RWD)
            {
                rearLeftWheelCollider.motorTorque = torque;
                rearRightWheelCollider.motorTorque = torque;
            }
            else if (driveType == DriveTypes.FWD)
            {
                frontLeftWheelCollider.motorTorque = torque;
                frontRightWheelCollider.motorTorque = torque;
            }
            else if (driveType == DriveTypes.AWD)
            {
                frontLeftWheelCollider.motorTorque = torque;
                frontRightWheelCollider.motorTorque = torque;
                rearLeftWheelCollider.motorTorque = torque;
                rearRightWheelCollider.motorTorque = torque;
            }
        }

        void Braking()
        {
            if (isStarted && ezerealLightController != null)
            {
                 if (currentBrakeValue > 0) ezerealLightController.BrakeLightsOn();
                 else ezerealLightController.BrakeLightsOff();
            }

            if (currentBrakeValue > 0f)
            {
                foreach (var w in wheels) w.brakeTorque = currentBrakeValue * brakePower;
            }
            else
            {
                foreach (var w in wheels) w.brakeTorque = 0;
            }
        }

        void Handbraking()
        {
            if (currentHandbrakeValue > 0f)
            {
                rearLeftWheelCollider.brakeTorque = currentHandbrakeValue * handbrakeForce;
                rearRightWheelCollider.brakeTorque = currentHandbrakeValue * handbrakeForce;
            }
        }

        void Steering()
        {
            float adjustedspeedFactor = Mathf.InverseLerp(20, maxForwardSpeed, currentSpeed);
            float adjustedTurnAngle = targetSteerAngle * (1 - adjustedspeedFactor);
            currentSteerAngle = Mathf.Lerp(currentSteerAngle, adjustedTurnAngle, Time.deltaTime * steeringSpeed);

            frontLeftWheelCollider.steerAngle = currentSteerAngle;
            frontRightWheelCollider.steerAngle = currentSteerAngle;

            if(frontLeftWheelMesh) UpdateWheel(frontLeftWheelCollider, frontLeftWheelMesh);
            if(frontRightWheelMesh) UpdateWheel(frontRightWheelCollider, frontRightWheelMesh);
            if(rearLeftWheelMesh) UpdateWheel(rearLeftWheelCollider, rearLeftWheelMesh);
            if(rearRightWheelMesh) UpdateWheel(rearRightWheelCollider, rearRightWheelMesh);
        }

        void Slowdown()
        {
            if (vehicleRB != null && currentAccelerationValue == 0 && currentBrakeValue == 0)
            {
                #if UNITY_6000_0_OR_NEWER
                vehicleRB.linearVelocity = Vector3.Lerp(vehicleRB.linearVelocity, Vector3.zero, Time.deltaTime * decelerationSpeed);
                #else
                vehicleRB.velocity = Vector3.Lerp(vehicleRB.velocity, Vector3.zero, Time.deltaTime * decelerationSpeed);
                #endif
            }
        }

        public void OnDownShift()
        {
            if (currentGear == AutomaticGears.Neutral) { currentGear = AutomaticGears.Reverse; UpdateGearText("R"); }
            else if (currentGear == AutomaticGears.Drive) { currentGear = AutomaticGears.Neutral; UpdateGearText("N"); }
        }

        public void OnUpShift()
        {
            if (currentGear == AutomaticGears.Reverse) { currentGear = AutomaticGears.Neutral; UpdateGearText("N"); }
            else if (currentGear == AutomaticGears.Neutral) { currentGear = AutomaticGears.Drive; UpdateGearText("D"); }
        }

        private void UpdateWheel(WheelCollider col, Transform mesh)
        {
            col.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }

        void RotateSteeringWheel()
        {
            float currentXAngle = steeringWheel.transform.localEulerAngles.x;
            float normalizedSteerAngle = Mathf.Clamp(frontLeftWheelCollider.steerAngle, -maxSteerAngle, maxSteerAngle);
            float rotation = Mathf.Lerp(maxSteeringWheelRotation, -maxSteeringWheelRotation, (normalizedSteerAngle + maxSteerAngle) / (2 * maxSteerAngle));
            steeringWheel.localRotation = Quaternion.Euler(currentXAngle, 0, rotation);
        }

        void UpdateGearText(string gear)
        {
            if(currentGearTMP_UI) currentGearTMP_UI.text = gear;
            if(currentGearTMP_Dashboard) currentGearTMP_Dashboard.text = gear;
        }

        void UpdateSpeedText(float speed)
        {
            speed = Mathf.Abs(speed);
            if(currentSpeedTMP_UI) currentSpeedTMP_UI.text = speed.ToString("F0");
            if(currentSpeedTMP_Dashboard) currentSpeedTMP_Dashboard.text = speed.ToString("F0");
        }

        void UpdateAccelerationSlider()
        {
            if (currentGear == AutomaticGears.Drive || currentGear == AutomaticGears.Reverse)
            {
                accelerationSlider.value = Mathf.Lerp(accelerationSlider.value, currentAccelerationValue, Time.deltaTime * 15f);
            }
            else accelerationSlider.value = 0;
        }

        // ==========================================
        // ВАЖНЫЙ МЕТОД ДЛЯ ЗВУКОВ
        // ==========================================
        public bool InAir()
        {
            foreach (WheelCollider wheel in wheels)
            {
                if (wheel.GetGroundHit(out _))
                {
                    return false;
                }
            }
            return true;
        }
    }
}