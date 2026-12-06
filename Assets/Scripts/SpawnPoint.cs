using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private void Awake()
    {
        var player = GameObject.FindWithTag("Player");
        player.transform.position = transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }
}
