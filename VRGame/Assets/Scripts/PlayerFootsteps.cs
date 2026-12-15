using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footstep Settings")]
    [Tooltip("Distance in meters the player must travel before playing the next step.")]
    [SerializeField] private float stepDistance = 1.8f;
    [SerializeField][Range(0f, 1f)] private float volume = 0.8f;

    [Header("Testing / Simulator")]
    [Tooltip("Enable this if footsteps don't play while using the XR Interaction Simulator.")]
    [SerializeField] private bool ignoreGroundedCheck = true;

    private CharacterController characterController;
    private Vector3 lastPosition;
    private float distanceTraveled;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        // Skip grounded check if testing in Simulator or if no CharacterController is attached
        if (!ignoreGroundedCheck && characterController != null && !characterController.isGrounded)
        {
            lastPosition = transform.position;
            return;
        }

        // Track horizontal movement of the XR Origin (driven by both Simulator WASD and VR thumbsticks)
        Vector3 currentFlatPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 lastFlatPos = new Vector3(lastPosition.x, 0f, lastPosition.z);

        distanceTraveled += Vector3.Distance(currentFlatPos, lastFlatPos);
        lastPosition = transform.position;

        if (distanceTraveled >= stepDistance)
        {
            Debug.Log("Footstep triggered!");
            AudioManager.PlaySound(SoundType.FOOTSTEP, volume);
            distanceTraveled = 0f;
        }
    }
}