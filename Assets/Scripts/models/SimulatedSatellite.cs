using UnityEngine;

public class SimulatedSatellite
{
    public float base_snr { get; set; }
    public bool is_hide { get; set; } = false;
    public bool is_spoofing { get; set; }

    private SimulatedSatellite() { }

    public SimulatedSatellite(float base_snr, bool is_spoofing = false)
    {
        this.base_snr = base_snr;
        this.is_spoofing = is_spoofing;
    }

    public float GetSnr()
    {
        int randomChoiseChangeSnr = Random.Range(0, 3);
        if(randomChoiseChangeSnr == 0 && base_snr > 30f)
        {
            base_snr -= Random.Range(0.5f, 1.0f);
        } else if (randomChoiseChangeSnr == 1 && base_snr < 45f)
        {
            base_snr += Random.Range(0.5f, 1.0f);
        }
        return base_snr;
    }
}
