using Unity.Cinemachine;
using UnityEngine;

public class HeroCamera : MonoBehaviour
{
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        GetComponent<CinemachineCamera>().Follow = player.transform;
    }
}