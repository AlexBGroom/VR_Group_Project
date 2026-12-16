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

    [Header("Door GameObject")]
    [SerializeField] private GameObject firstDoor;
    [SerializeField] private GameObject secondDoor;

    [Header("Lazy Doors")]
    [SerializeField] private UnityEvent _doorTrigger;

    [Header("Bools")]
    [SerializeField] private bool _isPrefabExisting;

    private void OnButtonPress()
    {
        if(CompareTag(playerTag) && _LoadedAreaInstance == null)
        {
            if(_isPrefabExisting == true)
            {
                return;
            }
            Vector3 position = _prefabSpawnPoint != null ? _prefabSpawnPoint.position : transform.position;
            Quaternion rotation = _prefabSpawnPoint != null ? _prefabSpawnPoint.rotation : Quaternion.identity;

            _LoadedAreaInstance = Instantiate(_areaPrefab, position, rotation);

            _isPrefabExisting = true;

            RoomEffects();
        }
    }

    private void RoomEffects()
    {
        _doorTrigger?.Invoke();
    }


     IEnumerator DoorOpener()
    {
        yield return new WaitForSeconds(8);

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
