using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CabbageCart : MonoBehaviour
{
    public string cabbageTag = "Cabbage";
    public float delay = 1f;

    private Dictionary<Collider, Coroutine> timers = new Dictionary<Collider, Coroutine>();

    void Start()
    {
        Debug.Log("CabbageCart script is running on " + name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered: " + other.name + " (tag: " + other.tag + ")");

        if (!other.CompareTag(cabbageTag) || timers.ContainsKey(other)) return;

        Debug.Log("Cabbage detected, starting timer");
        timers[other] = StartCoroutine(DestroyAfterDelay(other));
    }

    void OnTriggerExit(Collider other)
    {
        if (timers.TryGetValue(other, out Coroutine timer))
        {
            Debug.Log("Cabbage left, timer cancelled");
            if (timer != null) StopCoroutine(timer);
            timers.Remove(other);
        }
    }

    IEnumerator DestroyAfterDelay(Collider cabbage)
    {
        yield return new WaitForSeconds(delay);

        timers.Remove(cabbage);

        if (cabbage == null || !cabbage.enabled) yield break;

        GameObject target = cabbage.attachedRigidbody != null
            ? cabbage.attachedRigidbody.gameObject
            : cabbage.gameObject;

        Debug.Log("Destroying " + target.name);
        Destroy(target);

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterDelivery();
    }
}