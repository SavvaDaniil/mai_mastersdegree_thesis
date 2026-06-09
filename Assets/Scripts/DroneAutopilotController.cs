using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEditor.FilePathAttribute;

public class DroneAutopilotController : MonoBehaviour
{
    private bool isAutopilotActive = true;

    /// <summary>
    /// Для вычисления скорости
    /// </summary>
    [SerializeField]
    private GameObject droneObjectWithRigidbody;
    private Rigidbody droneRigidbody;

    [SerializeField]
    private GameObject destinationPoint;

    private Vector3 destinationPointPosition;
    private DroneController droneController;

    /// <summary>
    /// Вектор направление к цели
    /// </summary>
    private Vector3 directionToPoint;

    /// <summary>
    /// Вектор направления взгляда объекта
    /// </summary>
    private Vector3 currentForward;

    /// <summary>
    /// Угол к точке назначения
    /// </summary>
    private float angleToPoint;
    /// <summary>
    /// Дистанция до точки назначения в плоскости xz (строго горизонтальной)
    /// </summary>
    private float distanceXZToPoint;

    private bool isGoalAchieved = false;

    private Vector3 gpsPosition;
    private Vector3 gpsForward;

    // Spoofing Jump Attack
    private float gpsSpoofingJumpAttackLonXOffset = 0f;
    private float gpsSpoofingJumpAttackLatZOffset = 0f;

    // Spoofing Slow Drift Attack
    private float gpsSpoofingSlowDriftAttackLonXOffset = 0f;
    private float gpsSpoofingSlowDriftAttackLatZOffset = 0f;

    // Spoofing Heading Attack
    private float gpsSpoofingHeadingAttackHeadingOffset = 0f;

    // Spoofing Altitude Attack
    private float gpsSpoofingAltitudeAttackAltitudeOffset = 0f;


    int baseSatelliteCount = 0;// 7-16 8-12
    private List<SimulatedSatellite> baseSimulatedSatellites = new List<SimulatedSatellite>();
    private List<TelemetryData> telemetryDatas = new List<TelemetryData>();
    //private List<SimulatedSatellite> simulatedSatellitesInMoment;
    float baseHdop = 0f;
    float droneRigidbodySpeed = 0f;
    float gpsHeading = 0f;

    // Расчет скорости, ускорения
    private Vector3 previousVelocity;
    private Vector3 currentAcceleration;
    private Vector3 localAcceleration;
    private float imu_accel_x_mps2 = 0f;
    private float imu_accel_y_mps2 = 0f;
    private float imu_accel_z_mps2 = 0f;
    //private Vector3 angularVelocity;
    private Vector3 previousRotation;
    private Vector3 currentRotation;
    private Vector3 rotationDelta;
    private float imu_gyro_x_rads = 0f;
    private float imu_gyro_y_rads = 0f;
    private float imu_gyro_z_rads = 0f;
    private Vector3 droneRotationInMoment;
    private float imu_roll_deg = 0f;
    private float imu_pitch_deg = 0f;
    private float imu_yaw_deg = 0f;

    private bool is_spoofing = false;
    private bool is_spoof_type_jump = false;
    private bool is_spoof_type_drift = false;
    private bool is_spoof_type_heading = false;
    private bool is_spoof_type_altitude = false;

    private Vector3 droneStartPosition;

    /// <summary>
    /// Тип изменения сигнала со спутников при спуффинге
    /// </summary>
    int spoofSatelliteSignalMode = 0;
    float snr_min = 0;
    float snr_max = 0;

    void Start()
    {
        if (!isAutopilotActive)
        {
            this.enabled = false;
        }
        if(droneObjectWithRigidbody == null)
        {
            Debug.LogError("droneObjectWithRigidbody is not set");
            this.enabled = false;
        }
        this.droneRigidbody = droneObjectWithRigidbody.GetComponent<Rigidbody>();

        if (destinationPoint == null)
        {
            Debug.LogError("destinationPoint is not set");
            this.enabled = false;
        }
        droneController = GetComponent<DroneController>();
        if (droneController == null)
        {
            Debug.LogError("droneController is not set");
            this.enabled = false;
        }
        //destinationPointPosition = destinationPoint.transform.position;
        //Debug.LogFormat($"destinationPointPosition: {destinationPointPosition}");

        Random.InitState(System.DateTime.Now.Millisecond);

        // Генерация настоящих спутников
        baseSatelliteCount = Random.Range(7, 16);
        //Debug.LogFormat($"baseSatelliteCount: {baseSatelliteCount}");
        for(int i = 0; i < baseSatelliteCount; i++)
        {
            baseSimulatedSatellites.Add(
                new SimulatedSatellite(Random.Range(30f, 45f))
            );
        }
        baseHdop = Random.Range(0.7f, 1.9f);

        // случайный поворот в начале полета
        transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

        // Случайная стартовая высота дрона
        Vector3 startPos = transform.position;
        startPos.y = Random.Range(5f, 30f);
        transform.position = startPos;

        // Случайная высота цели и случайные сдвиги цели
        Vector3 destPos = destinationPoint.transform.position;
        destPos.y = Random.Range(5f, 30f);
        destPos.x += Random.Range(-20f, 20f);
        destPos.z += Random.Range(-20f, 20f);
        destinationPoint.transform.position = destPos;
        destinationPointPosition = destinationPoint.transform.position;

        // Для сохранения наименования полета с данными о координатах
        droneStartPosition = droneRigidbody.transform.position;

        // тип изменения сигнала спутников при спуффинге
        spoofSatelliteSignalMode = UnityEngine.Random.Range(0, 4);
        Debug.LogFormat($"spoofSatelliteSignalMode: {spoofSatelliteSignalMode}");
    }

    private void FixedUpdate()
    {
        if (!isAutopilotActive)
        {
            this.enabled = false;
        }

        gpsPosition = transform.position;
        gpsForward = transform.forward;

        is_spoofing = false;
        is_spoof_type_jump = false;
        is_spoof_type_drift = false;
        is_spoof_type_heading = false;
        is_spoof_type_altitude = false;


        // Добавление шума
        gpsPosition.x += Random.Range(-0.05f, 0.05f);
        gpsPosition.z += Random.Range(-0.05f, 0.05f);
        gpsPosition.y += Random.Range(-0.1f, 0.1f);

        // Spoofing Jump Attack
        gpsPosition.x += gpsSpoofingJumpAttackLonXOffset;
        gpsPosition.z += gpsSpoofingJumpAttackLatZOffset;
        if(gpsSpoofingJumpAttackLonXOffset != 0f || gpsSpoofingJumpAttackLatZOffset != 0f)
        {
            is_spoofing = true;
            is_spoof_type_jump = true;
        }

        // Spoofing Slow Drift Attack
        gpsPosition.x += gpsSpoofingSlowDriftAttackLonXOffset;
        gpsPosition.z += gpsSpoofingSlowDriftAttackLatZOffset;
        if (gpsSpoofingSlowDriftAttackLonXOffset != 0f || gpsSpoofingSlowDriftAttackLatZOffset != 0f)
        {
            is_spoofing = true;
            is_spoof_type_drift = true;
        }

        // Spoofing Heading Attack
        gpsForward = Quaternion.Euler(0f, gpsSpoofingHeadingAttackHeadingOffset, 0f) * gpsForward;
        if (gpsSpoofingHeadingAttackHeadingOffset != 0f)
        {
            is_spoofing = true;
            is_spoof_type_heading = true;
        }

        // Spoofing Altitude Attack
        gpsPosition.y += gpsSpoofingAltitudeAttackAltitudeOffset;
        if (gpsSpoofingAltitudeAttackAltitudeOffset != 0f)
        {
            is_spoofing = true;
            is_spoof_type_altitude = true;
        }

        //записать данные телеметрии
        telemetryDatas.Add(generateTelemetryData());

        //if ((transform.position.y - destinationPointPosition.y) > 0.5f)
        if ((gpsPosition.y - destinationPointPosition.y) > 0.5f)
        {
            // Снижение
            droneController.ThristDown();
        //} else if ((transform.position.y - destinationPointPosition.y) < -0.5f)
        } else if ((gpsPosition.y - destinationPointPosition.y) < -0.5f)
        {
            // Подъем
            droneController.ThristUp();
        } else
        {
            droneController.ThristStabilize();
        }

        distanceXZToPoint = Vector3.Distance(
            //new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(gpsPosition.x, 0, gpsPosition.z),
            new Vector3(destinationPointPosition.x, 0, destinationPointPosition.z)
        );
        if(distanceXZToPoint < 1f)
        {
            droneController.PitchStabilize();
            droneController.RollStabilize();
            droneController.YawStabilize();
            if (!isGoalAchieved)
            {
                Debug.Log("+++ Цель достигнута");
                isGoalAchieved = true;
            }
            return;
        }

        //directionToPoint = destinationPointPosition - transform.position;
        directionToPoint = destinationPointPosition - gpsPosition;
        directionToPoint.y = 0;
        directionToPoint.Normalize();

        //currentForward = transform.forward;
        currentForward = gpsForward;
        currentForward.y = 0;
        currentForward.Normalize();

        angleToPoint = Vector3.SignedAngle(currentForward, directionToPoint, Vector3.up);
        //Debug.LogFormat($"Угол до цели: {angleToPoint}");

        if(angleToPoint > 5f)
        {
            // Поворот направо
            droneController.YawRight();
            droneController.RollRight();
        } else if(angleToPoint < -5f)
        {
            // Поворот налево
            droneController.YawLeft();
            droneController.RollLeft();
        } else
        {
            droneController.YawStabilize();
            droneController.RollStabilize();
        }

        if(Mathf.Abs(angleToPoint) < 45f)
        {
            // Тангаж вперед
            droneController.PitchForward();
        } else
        {
            droneController.PitchStabilize();
        }

        //Debug.DrawRay(transform.position, transform.forward * 10, Color.green);
        //Debug.DrawRay(transform.position, gpsForward * 10, Color.red);
    }


    void Update()
    {
        
    }


    public void SpoofingJumpAttack(float latOffset, float lonOffset)
    {
        gpsSpoofingJumpAttackLatZOffset = latOffset;
        gpsSpoofingJumpAttackLonXOffset = lonOffset;
    }

    public void SpoofingSlowDriftAttack(float latOffset, float lonOffset)
    {
        gpsSpoofingSlowDriftAttackLonXOffset = lonOffset;
        gpsSpoofingSlowDriftAttackLatZOffset = latOffset;
    }

    public void SpoofingHeadingAttack(float headingOffset)
    {
        gpsSpoofingHeadingAttackHeadingOffset = headingOffset;
    }

    public void SpoofingAltitudeAttack(float altitudeOffset)
    {
        gpsSpoofingAltitudeAttackAltitudeOffset = altitudeOffset;
    }



    private TelemetryData generateTelemetryData()
    {
        // горизонтальная скорость
        Vector3 v = this.droneRigidbody.linearVelocity;
        v.y = 0;
        droneRigidbodySpeed = v.magnitude;

        // gps компас
        gpsHeading = Mathf.Atan2(gpsForward.x, gpsForward.z) * Mathf.Rad2Deg;
        if (gpsHeading < 0)
        {
            gpsHeading += 360;
        }

        // считаем количество видимых в данный момент спктников
        int satellitesVisibleCount = 0;
        int satellitesHide = 0;
        foreach (SimulatedSatellite s in baseSimulatedSatellites)
        {
            if (!s.is_hide)
            {
                satellitesVisibleCount += 1;
            } else
            {
                satellitesHide += 1;
            }
        }

        // для реальных данных шанс, что спутник пропал из виду или вернулся
        int hideOrAppearSatellite = Random.Range(0, 8);


        if(hideOrAppearSatellite == 3 && satellitesVisibleCount > 7){
            //спрятать спутник
            foreach (SimulatedSatellite s in baseSimulatedSatellites)
            {
                if (!s.is_hide)
                {
                    s.is_hide = true;
                    break;
                }
            }

        } else if(hideOrAppearSatellite == 4 && satellitesVisibleCount < 15)
        {
            //вернуть спутник, если он был спрятан
            foreach (SimulatedSatellite s in baseSimulatedSatellites)
            {
                if (s.is_hide)
                {
                    s.is_hide = false;
                    break;
                }
            }
        }
        satellitesVisibleCount = 0;
        List<float> snrs = new List<float>();
        foreach (SimulatedSatellite s in baseSimulatedSatellites)
        {
            if (!s.is_hide)
            {
                satellitesVisibleCount += 1;
                //avg_snr_db += s.GetSnr();
                snrs.Add(s.GetSnr());
            }
        }
        //avg_snr_db /= satellitesVisibleCount;
        float avg_snr_db = snrs.Average();


        // дисперсия
        float variance = CalculateVariance(snrs);
        //float hdop = CalculateVariance(snrs);

        // случайное изменение hdop
        int randomChoiseChangeHdop = Random.Range(0, 6);
        if (randomChoiseChangeHdop == 0)
        {
            if(baseHdop > 0.7f)
            {
                baseHdop -= Random.Range(0.1f, 0.4f);
            }
        } else if(randomChoiseChangeHdop == 1)
        {
            if (baseHdop < 1.8f)
            {
                baseHdop += Random.Range(0.1f, 0.4f);
            }
        }
        // еще более редкие сильные ухудшения сигнала hdop
        if (Random.value < 0.01f)
        {
            baseHdop += Random.Range(1.0f, 2.0f);
        }
        baseHdop = Mathf.Clamp(baseHdop, 0.5f, 6f);

        snr_min = snrs.ToArray().Min();
        snr_max = snrs.ToArray().Max();

        // в случае спуффинга изменение сигнала спутников
        if (is_spoofing)
        {
            switch (spoofSatelliteSignalMode)
            {
                // слишком сильный сигнал
                case 0:
                    avg_snr_db += Random.Range(8f, 15f);
                    snr_min += Random.Range(5f, 10f);
                    snr_max += Random.Range(10f, 20f);
                    break;

                // слишком одинаковые сигналы
                case 1:
                    avg_snr_db = Random.Range(45f, 55f);
                    snr_min = avg_snr_db - Random.Range(0f, 1f);
                    snr_max = avg_snr_db + Random.Range(0f, 1f);
                    //snr_variance = Random.Range(0f, 1.5f);

                    variance *= Random.Range(0.1f, 0.3f);
                    break;

                // плохой hdop
                case 2:
                    baseHdop += Random.Range(1.5f, 3f);
                    //baseHdop = Mathf.Clamp(baseHdop, 0.5f, 8f);
                    break;

                // спутники начали пропадать
                case 3:
                    satellitesVisibleCount -= Random.Range(1, 4);
                    avg_snr_db -= Random.Range(3f, 7f);
                    break;
            }
        }


        //Расчет ускорения
        currentAcceleration = (droneRigidbody.linearVelocity - previousVelocity) / Time.fixedDeltaTime;
        previousVelocity = droneRigidbody.linearVelocity;
        localAcceleration = transform.InverseTransformDirection(currentAcceleration);
        imu_accel_x_mps2 = localAcceleration.x;
        imu_accel_y_mps2 = localAcceleration.y;
        imu_accel_z_mps2 = localAcceleration.z;

        // Расчет угловые скорости гироскопа
        //angularVelocity = droneRigidbody.angularVelocity;
        //imu_gyro_x_rads = angularVelocity.x;
        //imu_gyro_y_rads = angularVelocity.y;
        //imu_gyro_z_rads = angularVelocity.z;
        currentRotation = transform.eulerAngles;
        rotationDelta = currentRotation - previousRotation;
        rotationDelta.x = Mathf.DeltaAngle(previousRotation.x, currentRotation.x);
        rotationDelta.y = Mathf.DeltaAngle(previousRotation.y, currentRotation.y);
        rotationDelta.z = Mathf.DeltaAngle(previousRotation.z, currentRotation.z);

        // deg/sec rad/sec
        imu_gyro_x_rads = rotationDelta.x * Mathf.Deg2Rad / Time.fixedDeltaTime;
        imu_gyro_y_rads = rotationDelta.y * Mathf.Deg2Rad / Time.fixedDeltaTime;
        imu_gyro_z_rads = rotationDelta.z * Mathf.Deg2Rad / Time.fixedDeltaTime;
        imu_gyro_x_rads += Random.Range(-0.01f, 0.01f);
        imu_gyro_y_rads += Random.Range(-0.01f, 0.01f);
        imu_gyro_z_rads += Random.Range(-0.01f, 0.01f);
        previousRotation = currentRotation;

        // Расчет ориентация дрона в градусах
        droneRotationInMoment = transform.eulerAngles;
        imu_roll_deg = normalizeRotationAngle(droneRotationInMoment.z);
        imu_pitch_deg = normalizeRotationAngle(droneRotationInMoment.x);
        imu_yaw_deg = normalizeRotationAngle(droneRotationInMoment.y);

        // Это запись с реальных данных
        return new TelemetryData(//TelemetryData telemetryData
            Time.fixedTime,
            //System.DateTime.Now.ToString(),

            this.gpsPosition.z,
            this.gpsPosition.x,
            this.gpsPosition.y,
            droneRigidbodySpeed,
            gpsHeading,

            satellitesVisibleCount,
            avg_snr_db,
            variance,
            baseHdop,
            snr_min,//snrs.ToArray().Min(),
            snr_max,//snrs.ToArray().Max(),

            imu_accel_x_mps2,
            imu_accel_y_mps2,
            imu_accel_z_mps2,
            imu_gyro_x_rads,
            imu_gyro_y_rads,
            imu_gyro_z_rads,
            imu_roll_deg,
            imu_pitch_deg,
            imu_yaw_deg,

            transform.eulerAngles.y + Random.Range(-2f, 2f),
            transform.position.y + Random.Range(-0.3f, 0.3f),

            is_spoofing ? 1 : 0,
            is_spoof_type_jump ? 1: 0,
            is_spoof_type_drift ? 1 : 0,
            is_spoof_type_heading ? 1 : 0,
            is_spoof_type_altitude ? 1 : 0
        );
    }

    private float CalculateVariance(IEnumerable<float> values)
    {
        if (values == null || !values.Any()) return 0;

        // 1. Считаем среднее арифметическое
        float mean = values.Average();

        // 2. Считаем сумму квадратов разностей от среднего
        float sumOfSquares = values.Select(val => Mathf.Pow(val - mean, 2)).Sum();

        // 3. Делим на (n - 1) для несмещенной оценки (или на n, если это вся генеральная совокупность)
        int count = values.Count();
        if (count <= 1) return 0;

        return sumOfSquares / (count - 1);
    }

    private float normalizeRotationAngle(float angle)
    {
        if (angle > 180f)
        {
            angle -= 360f;
        }
        return angle;
    }


    public void ExportToCSV()
    {
        //string filePath = Path.Combine(Application.persistentDataPath, $"fly_telemetry_{System.DateTime.Now.ToString("yyyyMMdd_HHmmss")}.csv");

        //float droneStartPositionX = Mathf.Round(droneStartPosition.x * 100f) / 100f;
        //float droneStartPositionY = Mathf.Round(droneStartPosition.y * 100f) / 100f;
        //float droneStartPositionZ = Mathf.Round(droneStartPosition.z * 100f) / 100f;
        //float destinationPointPositionX = Mathf.Round(destinationPointPosition.x * 100f) / 100f;
        //float destinationPointPositionY = Mathf.Round(destinationPointPosition.y * 100f) / 100f;
        //float destinationPointPositionZ = Mathf.Round(destinationPointPosition.z * 100f) / 100f;

        StringBuilder sbSpoofingType = new StringBuilder();
        if (is_spoof_type_jump)
        {
            sbSpoofingType.Append(" jump");
        }
        if (is_spoof_type_drift)
        {
            sbSpoofingType.Append(" slow-drift");
        }
        if (is_spoof_type_heading)
        {
            sbSpoofingType.Append(" heading");
        }
        if (is_spoof_type_altitude)
        {
            sbSpoofingType.Append(" altitude");
        }

        string filePath = Path.Combine(Application.persistentDataPath, $"fly_telemetry from {droneStartPosition.x} {droneStartPosition.y} {droneStartPosition.z} - to {destinationPointPosition.x} {destinationPointPosition.y} {destinationPointPosition.z} - {System.DateTime.Now.ToString("yyyyMMdd_HHmmss")}{sbSpoofingType.ToString()}.csv");
        StringBuilder csvContent = new StringBuilder();
        //csvContent.AppendLine("data, lat, lon, gps_altitude, gps_speed_mps, gps_heading_deg, satellite_count, avg_snr_db, snr_variance, hdop, min_snr, max_snr, imu_accel_x_mps2, imu_accel_y_mps2, imu_accel_z_mps2, imu_gyro_x_rads, imu_gyro_y_rads, imu_gyro_z_rads, imu_roll_deg, imu_pitch_deg, imu_yaw_deg, magnetometer_heading_deg, baro_altitude, is_spoofing");
        csvContent.AppendLine("timestamp;lat;lon;gps_altitude;gps_speed_mps;gps_heading_deg;satellite_count;avg_snr_db;snr_variance;hdop;min_snr;max_snr;imu_accel_x_mps2;imu_accel_y_mps2;imu_accel_z_mps2;imu_gyro_x_rads;imu_gyro_y_rads;imu_gyro_z_rads;imu_roll_deg;imu_pitch_deg;imu_yaw_deg;magnetometer_heading_deg;baro_altitude;is_spoofing;is_spoof_type_jump;is_spoof_type_drift;is_spoof_type_heading;is_spoof_type_altitude");

        foreach (TelemetryData t in telemetryDatas)
        {
            csvContent.AppendLine(t.ToString());
        }

        try
        {
            File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
            Debug.Log($"Файл успешно сохранен по пути: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка при сохранении файла: {e.Message}");
        }
    }

    private void OnApplicationQuit()
    {
        ExportToCSV();
    }
}
