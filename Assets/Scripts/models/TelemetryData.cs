using System.Globalization;
using UnityEngine;

public class TelemetryData
{
    public float timestamp { get; set; }
    public float lat { get; set; }
    public float lon { get; set; }
    public float gps_altitude { get; set; }
    public float gps_speed_mps { get; set; }
    public float gps_heading_deg { get; set; }


    public float satellite_count { get; set; }
    public float avg_snr_db { get; set; }
    public float snr_variance { get; set; }
    public float hdop { get; set; }
    public float min_snr { get; set; }
    public float max_snr { get; set; }



    public float imu_accel_x_mps2 { get; set; }
    public float imu_accel_y_mps2 { get; set; }
    public float imu_accel_z_mps2 { get; set; }
    public float imu_gyro_x_rads { get; set; }
    public float imu_gyro_y_rads { get; set; }
    public float imu_gyro_z_rads { get; set; }
    public float imu_roll_deg { get; set; }
    public float imu_pitch_deg { get; set; }
    public float imu_yaw_deg { get; set; }


    public float magnetometer_heading_deg { get; set; }
    public float baro_altitude { get; set; }


    public int is_spoofing { get; set; }
    public int is_spoof_type_jump { get; set; }
    public int is_spoof_type_drift { get; set; }
    public int is_spoof_type_heading { get; set; }
    public int is_spoof_type_altitude { get; set; }

    private TelemetryData() { }

    public TelemetryData(float timestamp, float lat, float lon, float gps_altitude, float gps_speed_mps, float gps_heading_deg, float satellite_count, float avg_snr_db, float snr_variance, float hdop, float min_snr, float max_snr, float imu_accel_x_mps2, float imu_accel_y_mps2, float imu_accel_z_mps2, float imu_gyro_x_rads, float imu_gyro_y_rads, float imu_gyro_z_rads, float imu_roll_deg, float imu_pitch_deg, float imu_yaw_deg, float magnetometer_heading_deg, float baro_altitude, int is_spoofing, int is_spoof_type_jump, int is_spoof_type_drift, int is_spoof_type_heading, int is_spoof_type_altitude)
    {
        this.timestamp = timestamp;

        this.lat = lat;
        this.lon = lon;
        this.gps_altitude = gps_altitude;
        this.gps_speed_mps = gps_speed_mps;
        this.gps_heading_deg = gps_heading_deg;

        this.satellite_count = satellite_count;
        this.avg_snr_db = avg_snr_db;
        this.snr_variance = snr_variance;
        this.hdop = hdop;
        this.min_snr = min_snr;
        this.max_snr = max_snr;

        this.imu_accel_x_mps2 = imu_accel_x_mps2;
        this.imu_accel_y_mps2 = imu_accel_y_mps2;
        this.imu_accel_z_mps2 = imu_accel_z_mps2;
        this.imu_gyro_x_rads = imu_gyro_x_rads;
        this.imu_gyro_y_rads = imu_gyro_y_rads;
        this.imu_gyro_z_rads = imu_gyro_z_rads;
        this.imu_roll_deg = imu_roll_deg;
        this.imu_pitch_deg = imu_pitch_deg;
        this.imu_yaw_deg = imu_yaw_deg;

        this.magnetometer_heading_deg = magnetometer_heading_deg;
        this.baro_altitude = baro_altitude;

        this.is_spoofing = is_spoofing;
        this.is_spoof_type_jump = is_spoof_type_jump;
        this.is_spoof_type_drift = is_spoof_type_drift;
        this.is_spoof_type_heading = is_spoof_type_heading;
        this.is_spoof_type_altitude = is_spoof_type_altitude;
    }

    public override string ToString()
    {
        //return $"{timestamp},{lat},{lon},{gps_altitude},{gps_speed_mps},{gps_heading_deg},{satellite_count},{avg_snr_db},{snr_variance},{hdop},{min_snr},{max_snr},{imu_accel_x_mps2},{imu_accel_y_mps2},{imu_accel_z_mps2},{imu_gyro_x_rads},{imu_gyro_y_rads},{imu_gyro_z_rads},{imu_roll_deg},{imu_pitch_deg},{imu_yaw_deg},{magnetometer_heading_deg},{baro_altitude},{is_spoofing}";
        //return $"{timestamp};{lat};{lon};{gps_altitude};{gps_speed_mps};{gps_heading_deg};{satellite_count};{avg_snr_db};{snr_variance};{hdop};{min_snr};{max_snr};{imu_accel_x_mps2};{imu_accel_y_mps2};{imu_accel_z_mps2};{imu_gyro_x_rads};{imu_gyro_y_rads};{imu_gyro_z_rads};{imu_roll_deg};{imu_pitch_deg};{imu_yaw_deg};{magnetometer_heading_deg};{baro_altitude};{is_spoofing};{is_spoof_type_jump};{is_spoof_type_drift};{is_spoof_type_heading};{is_spoof_type_altitude}";

        return string.Join(";",
            timestamp.ToString(CultureInfo.InvariantCulture),
            lat.ToString(CultureInfo.InvariantCulture),
            lon.ToString(CultureInfo.InvariantCulture),
            gps_altitude.ToString(CultureInfo.InvariantCulture),
            gps_speed_mps.ToString(CultureInfo.InvariantCulture),
            gps_heading_deg.ToString(CultureInfo.InvariantCulture),
            satellite_count,
            avg_snr_db.ToString(CultureInfo.InvariantCulture),
            snr_variance.ToString(CultureInfo.InvariantCulture),
            hdop.ToString(CultureInfo.InvariantCulture),
            min_snr.ToString(CultureInfo.InvariantCulture),
            max_snr.ToString(CultureInfo.InvariantCulture),
            imu_accel_x_mps2.ToString(CultureInfo.InvariantCulture),
            imu_accel_y_mps2.ToString(CultureInfo.InvariantCulture),
            imu_accel_z_mps2.ToString(CultureInfo.InvariantCulture),
            imu_gyro_x_rads.ToString(CultureInfo.InvariantCulture),
            imu_gyro_y_rads.ToString(CultureInfo.InvariantCulture),
            imu_gyro_z_rads.ToString(CultureInfo.InvariantCulture),
            imu_roll_deg.ToString(CultureInfo.InvariantCulture),
            imu_pitch_deg.ToString(CultureInfo.InvariantCulture),
            imu_yaw_deg.ToString(CultureInfo.InvariantCulture),
            magnetometer_heading_deg.ToString(CultureInfo.InvariantCulture),
            baro_altitude.ToString(CultureInfo.InvariantCulture),
            is_spoofing,
            is_spoof_type_jump,
            is_spoof_type_drift,
            is_spoof_type_heading,
            is_spoof_type_altitude
        );
    }
}

/**
data, lat, lon, gps_altitude, gps_speed_mps, gps_heading_deg, satellite_count, avg_snr_db, snr_variance, hdop, min_snr, max_snr, imu_accel_x_mps2, imu_accel_y_mps2, imu_accel_z_mps2, imu_gyro_x_rads, imu_gyro_y_rads, imu_gyro_z_rads, imu_roll_deg, imu_pitch_deg, imu_yaw_deg, magnetometer_heading_deg, baro_altitude, is_spoofing

timestamp;lat;lon;gps_altitude;gps_speed_mps;gps_heading_deg;satellite_count;avg_snr_db;snr_variance;hdop;min_snr;max_snr;imu_accel_x_mps2;imu_accel_y_mps2;imu_accel_z_mps2;imu_gyro_x_rads;imu_gyro_y_rads;imu_gyro_z_rads;imu_roll_deg;imu_pitch_deg;imu_yaw_deg;magnetometer_heading_deg;baro_altitude;is_spoofing;is_spoof_type_jump;is_spoof_type_drift;is_spoof_type_heading;is_spoof_type_altitude

- lat
- lon
- gps_altitude
- gps_speed_mps
- gps_heading_deg

- satellite_count
- avg_snr_db
- snr_variance
- hdop
- min_snr ?
- max_snr ? 

- imu_accel_x_mps2
- imu_accel_y_mps2
- imu_accel_z_mps2
- imu_gyro_x_rads ?
- imu_gyro_y_rads ?
- imu_gyro_z_rads ?
- imu_roll_deg
- imu_pitch_deg
- imu_yaw_deg

- magnetometer_heading_deg
- baro_altitude
 */