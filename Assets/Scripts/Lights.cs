using UnityEngine;

public class Lights : MonoBehaviour
{
    public Transform player;
    public float triggerDistance = 15f;

    private Light lightComponent;

    void Start()
    {
        lightComponent = GetComponent<Light>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        lightComponent.enabled = distance < triggerDistance;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
    }
}