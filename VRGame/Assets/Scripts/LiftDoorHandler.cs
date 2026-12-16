using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LiftDoorHandler : MonoBehaviour
{
    [Header("GameObjects")]
    [SerializeField] private GameObject _liftDoor;
    [SerializeField] private GameObject _liftButton;
    [SerializeField] private GameObject _fakeButton;

    [Header("Sound References")]
    [SerializeField] private AudioClip _marvinMonalouge;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;
    private AudioSource audioSource;

    private void Start()
    {
        StartCoroutine(LockButton());
    }

    IEnumerator LockButton()
    {
        yield return new WaitForSeconds(62);

        _fakeButton.SetActive(false);
        _liftButton.SetActive(true);
    } 


}
