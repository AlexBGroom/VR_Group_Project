using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class PrefabLoadTrigger : MonoBehaviour
{
    [Header("Prefab Settings")]
    [SerializeField] private GameObject _areaPrefab;
    [SerializeField] private GameObject _previousAreaPrefab;
    [SerializeField] private Transform _prefabSpawnPoint;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject _LoadedAreaInstance;
    [SerializeField] private GameObject _prefabParent;

    [Header("GameObject")]
    [SerializeField] private GameObject firstDoor;
    [SerializeField] private GameObject secondDoor;
    [SerializeField] private GameObject roomEffects;

    [Header("Bools")]
    [SerializeField] private bool _isPrefabExisting;

    [Header("Sound references")]
    [SerializeField] private AudioClip _deconSound;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;
    private AudioSource audioSource;

    public void OnButtonPress()
    {
          if(_isPrefabExisting == true)
            {
                return;
            }
        roomEffects.SetActive(true);
        audioSource.PlayOneShot(_deconSound);
            
          
        Vector3 position = _prefabSpawnPoint != null ? _prefabSpawnPoint.position : transform.position;
        Quaternion rotation = _prefabSpawnPoint != null ? _prefabSpawnPoint.rotation : Quaternion.identity;

        _LoadedAreaInstance = Instantiate(_areaPrefab, Vector3.zero, rotation);
        // _LoadedAreaInstance.transform.parent = _prefabParent.transform;

        _LoadedAreaInstance.transform.position = Vector3.zero;

        StartCoroutine(DoorOpener());

        _isPrefabExisting = true;
    }


    IEnumerator DoorOpener()
    {
        yield return new WaitForSeconds(8);

        roomEffects.SetActive(false);

        secondDoor.SetActive(false);
    }


    private void OnTriggerEnter()
    {
        secondDoor.SetActive(true);
    }

    private void OnTriggerExit()
    {
        firstDoor.SetActive(true);
    }
}
