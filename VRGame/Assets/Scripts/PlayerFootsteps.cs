using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footstep Settings")]
    [Tooltip("Distance in meters the player must travel before playing the next step.")]
    [SerializeField] private float stepDistance = 1.8f;
    [SerializeField][Range(0f, 1f)] private float volume = 0.8f;

    [Header("Head-Movement Filter")]
    [Tooltip("Minimum horizontal speed (m/s) required to count as walking. Filters out head tilts.")]
    [SerializeField] private float minWalkSpeed = 0.7f;

    private Vector3 lastPosition;
    private float distanceTraveled;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 currentFlatPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 lastFlatPos = new Vector3(lastPosition.x, 0f, lastPosition.z);

        float frameDistance = Vector3.Distance(currentFlatPos, lastFlatPos);
        float currentSpeed = frameDistance / Time.deltaTime;

        // Only accumulate distance if moving faster than a casual head sway
        if (currentSpeed >= minWalkSpeed)
        {
            distanceTraveled += frameDistance;

            if (distanceTraveled >= stepDistance)
            {
                AudioManager.PlaySound(SoundType.FOOTSTEP, volume);
                distanceTraveled = 0f;
            }
        }
        else
        {
            // Slowly decay partial step progress when standing still
            distanceTraveled = Mathf.MoveTowards(distanceTraveled, 0f, Time.deltaTime);
        }

        lastPosition = transform.position;
    }
}