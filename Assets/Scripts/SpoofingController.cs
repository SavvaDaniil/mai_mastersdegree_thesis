using UnityEngine;

public class SpoofingController : MonoBehaviour
{
    [SerializeField]
    private bool isSpoofingActive = true;

    private bool isSpoofingStarted = false;
    private float spoofingStartTime;
    private GameObject spoofingTarget;
    private DroneAutopilotController spoofingTargetAutopilotController;

    [Header("Spoofing Jump Attack")]
    [SerializeField]
    private bool isSpoofingJumpAttackActive = false;
    private float spoofingJumpAttackLatZOffset = 0f;
    private float spoofingJumpAttackLonXOffset = 0f;

    [Header("Spoofing Slow Drift Attack")]
    [SerializeField]
    private bool isSpoofingSlowDriftAttackActive = false;
    [SerializeField]
    private float spoofingSlowDriftAttackLatZOffsetStep = 0f;
    [SerializeField]
    private float spoofingSlowDriftAttackLonXOffsetStep = 0f;
    [SerializeField]
    private float spoofingSlowDriftAttackLatZOffset = 0f;
    [SerializeField]
    private float spoofingSlowDriftAttackLonXOffset = 0f;

    [Header("Spoofing Heading Attack")]
    [SerializeField]
    private bool isSpoofingHeadingAttackActive = false;
    [SerializeField]
    private float spoofingHeadingAttackHeadingOffsetStep = 0f;
    [SerializeField]
    private float spoofingHeadingAttackHeadingOffset = 0f;

    [Header("Spoofing Altitude Attack")]
    [SerializeField]
    private bool isSpoofingAltitudeAttackActive = false;
    [SerializeField]
    private float spoofingAltitudeAttackAltitudeOffsetStep = 0f;
    [SerializeField]
    private float spoofingAltitudeAttackAltitudeOffset = 0f;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerStay(Collider other)
    {
        if (!isSpoofingActive)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            if (spoofingTarget == null) {
                spoofingTarget = other.gameObject;
                spoofingTargetAutopilotController = spoofingTarget.GetComponent<DroneAutopilotController>();
            }
            if(spoofingTargetAutopilotController == null)
            {
                Debug.LogError("spoofingTargetAutopilotController is not found");
                this.enabled = false;
            }
            //Debug.Log("Spoofing attack");

            // Jump spoofing
            if (isSpoofingJumpAttackActive)
            {
                if(spoofingJumpAttackLatZOffset == 0f || spoofingJumpAttackLonXOffset == 0f)
                {
                    if(Random.Range(0, 2) == 1)
                    {
                        spoofingJumpAttackLatZOffset = UnityEngine.Random.Range(10f, 200f);
                    } else
                    {
                        spoofingJumpAttackLatZOffset = UnityEngine.Random.Range(-200f, -10f);
                    }
                    Debug.LogFormat($"spoofingJumpAttackLatZOffset: {spoofingJumpAttackLatZOffset}");
                
                    if (Random.Range(0, 2) == 1)
                    {
                        spoofingJumpAttackLonXOffset = UnityEngine.Random.Range(10f, 200f);
                    } else
                    {
                        spoofingJumpAttackLonXOffset = UnityEngine.Random.Range(-200f, -10f);
                    }
                    Debug.LogFormat($"spoofingJumpAttackLonXOffset: {spoofingJumpAttackLonXOffset}");
                }
                spoofingTargetAutopilotController.SpoofingJumpAttack(
                    spoofingJumpAttackLatZOffset, 
                    spoofingJumpAttackLonXOffset
                );
            }

            // Slow drift
            if (isSpoofingSlowDriftAttackActive)
            {
                if(spoofingSlowDriftAttackLatZOffsetStep == 0f || spoofingSlowDriftAttackLonXOffsetStep == 0f)
                {
                    spoofingSlowDriftAttackLatZOffsetStep = (Random.Range(0, 2) == 1) ? Random.Range(0.01f, 0.1f) : Random.Range(-0.1f, -0.01f);
                    spoofingSlowDriftAttackLonXOffsetStep = (Random.Range(0, 2) == 1) ? Random.Range(0.01f, 0.1f) : Random.Range(-0.1f, -0.01f);
                }
                spoofingSlowDriftAttackLatZOffset += spoofingSlowDriftAttackLatZOffsetStep;
                spoofingSlowDriftAttackLonXOffset += spoofingSlowDriftAttackLonXOffsetStep;
                spoofingTargetAutopilotController.SpoofingSlowDriftAttack(
                    spoofingSlowDriftAttackLatZOffset,
                    spoofingSlowDriftAttackLonXOffset
                );
            }

            // Heading spoofing
            if (isSpoofingHeadingAttackActive)
            {
                if(spoofingHeadingAttackHeadingOffsetStep == 0f)
                {
                    spoofingHeadingAttackHeadingOffsetStep = (Random.Range(0, 2) == 1) ? Random.Range(0.01f, 1.0f) : Random.Range(-1.0f, -0.01f);
                }
                spoofingHeadingAttackHeadingOffset += spoofingHeadingAttackHeadingOffsetStep;
                spoofingTargetAutopilotController.SpoofingHeadingAttack(spoofingHeadingAttackHeadingOffset);
            }

            // Altitude spoofing
            if (isSpoofingAltitudeAttackActive)
            {
                if (spoofingAltitudeAttackAltitudeOffsetStep == 0f)
                {
                    spoofingAltitudeAttackAltitudeOffsetStep = (Random.Range(0, 2) == 1) ? Random.Range(0.01f, 1.0f) : Random.Range(-1.0f, -0.01f);
                }
                if(spoofingAltitudeAttackAltitudeOffset < 100f || spoofingAltitudeAttackAltitudeOffset > -100f)
                {
                    spoofingAltitudeAttackAltitudeOffset += spoofingAltitudeAttackAltitudeOffsetStep;
                    spoofingTargetAutopilotController.SpoofingAltitudeAttack(spoofingAltitudeAttackAltitudeOffset);
                }
            }
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (!isSpoofingActive)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            if (isSpoofingJumpAttackActive)
            {
                spoofingJumpAttackLatZOffset = 0f;
                spoofingJumpAttackLonXOffset = 0f;
                spoofingTargetAutopilotController.SpoofingJumpAttack(spoofingJumpAttackLatZOffset, spoofingJumpAttackLonXOffset);
            }

            if (isSpoofingSlowDriftAttackActive)
            {
                spoofingSlowDriftAttackLatZOffset = 0f;
                spoofingSlowDriftAttackLonXOffset = 0f;
                spoofingSlowDriftAttackLatZOffsetStep = 0f;
                spoofingSlowDriftAttackLonXOffsetStep = 0f;
                spoofingTargetAutopilotController.SpoofingSlowDriftAttack(
                    spoofingSlowDriftAttackLatZOffset,
                    spoofingSlowDriftAttackLonXOffset
                );
            }

            if (isSpoofingHeadingAttackActive)
            {
                spoofingHeadingAttackHeadingOffsetStep = 0f;
                spoofingHeadingAttackHeadingOffset = 0f;
                spoofingTargetAutopilotController.SpoofingHeadingAttack(spoofingHeadingAttackHeadingOffset);
            }

            if (isSpoofingAltitudeAttackActive)
            {
                spoofingAltitudeAttackAltitudeOffsetStep = 0f;
                spoofingAltitudeAttackAltitudeOffset = 0f;
                spoofingTargetAutopilotController.SpoofingAltitudeAttack(spoofingAltitudeAttackAltitudeOffset);
            }
        }
    }
}
