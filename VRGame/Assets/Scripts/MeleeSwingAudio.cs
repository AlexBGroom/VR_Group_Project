using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class MeleeSwingAudio : MonoBehaviour
{
    [Header("Swing Detection")]
    [Tooltip("Assign the tip or blade of the weapon for accurate wrist flick detection")]
    [SerializeField] private Transform swingTip;
    [Tooltip("Minimum speed (m/s) required to trigger a whoosh")]
    [SerializeField] private float minSwingSpeed = 3.5f;
    [Tooltip("Minimum time between whoosh sounds")]
    [SerializeField] private float swingCooldown = 0.45f;
    [SerializeField][Range(0f, 1f)] private float volume = 0.8f;

    private XRGrabInteractable grabInteractable;
    private Vector3 lastTipPosition;
    private float lastSwingTime = -Mathf.Infinity;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        if (swingTip == null)
            swingTip = transform;
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        lastTipPosition = swingTip.position;
    }

    private void Update()
    {
        if (!grabInteractable.isSelected)
        {
            lastTipPosition = swingTip.position;
            return;
        }

        float speed = Vector3.Distance(swingTip.position, lastTipPosition) / Time.deltaTime;
        lastTipPosition = swingTip.position;

        if (speed>= minSwingSpeed && Time.time - lastSwingTime >= swingCooldown)
        {
            lastSwingTime = Time.time;
            AudioManager.PlaySound(SoundType.MELEEWHOOSH, volume);
        }
    }
}

