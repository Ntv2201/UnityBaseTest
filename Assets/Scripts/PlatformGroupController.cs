using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformGroupController : MonoBehaviour
{
    public List<ExtendablePlatform> platforms = new List<ExtendablePlatform>();
    public float staggerDelay = 0.12f;

    private bool isGroupExtended = false;
    private Coroutine activeRoutine;

    public void ExtendAll()
    {
        isGroupExtended = true;
        StartSequence(true);
    }

    public void RetractAll()
    {
        isGroupExtended = false;
        StartSequence(false);
    }

    public void ToggleAll()
    {
        Debug.Log($"[PlatformGroup] ToggleAll called! Platforms count: {platforms.Count}");
        isGroupExtended = !isGroupExtended;
        StartSequence(isGroupExtended);
    }

    private void StartSequence(bool extend)
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
        }
        activeRoutine = StartCoroutine(SequenceRoutine(extend));
    }

    private IEnumerator SequenceRoutine(bool extend)
    {
        for (int i = 0; i < platforms.Count; i++)
        {
            if (platforms[i] != null)
            {
                platforms[i].SetExtended(extend);
            }

            if (staggerDelay > 0f && i < platforms.Count - 1)
            {
                yield return new WaitForSeconds(staggerDelay);
            }
        }
    }
}
