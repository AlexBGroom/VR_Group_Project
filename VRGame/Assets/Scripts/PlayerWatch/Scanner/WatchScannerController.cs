using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class WatchScannerController : MonoBehaviour, IScannable
{
    [SerializeField] UnityEvent scanEvent;
    [SerializeField] ParticleSystem positiveScanEffect;
    [SerializeField] ParticleSystem negativeScanEffect;

    [SerializeField] SecurityCardSO requiredCard;
    [SerializeField] private float scanCooldown = 1.5f;

    private float lastScanTime = -Mathf.Infinity;

    public void Scan(List<SecurityCardSO> cardList)
    {
        if(Time.time - lastScanTime < scanCooldown)
            return;

        lastScanTime = Time.time;

        if (requiredCard == null)
        {
            scanEvent.Invoke(); 
            positiveScanEffect.Play();
            AudioManager.PlaySound(SoundType.CARDSCAN, 0.35f);
            return;
        }

        if (cardList.Contains(requiredCard))
        {
            scanEvent.Invoke();
            positiveScanEffect.Play();
            AudioManager.PlaySound(SoundType.CARDSCAN,0.35f);
        } 
        else
        {
            negativeScanEffect.Play();
            AudioManager.PlaySound(SoundType.CARDSCAN,0.35f);
        }
    }
}
