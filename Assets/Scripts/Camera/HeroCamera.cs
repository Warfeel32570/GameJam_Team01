using Unity.Cinemachine;
using UnityEngine;

public class HeroCamera : MonoBehaviour
{
    void Start()
    {
        var camera = GetComponent<CinemachineCamera>();

        if (camera.Follow == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                camera.Follow = player.transform;
        }

        if (camera.Follow != null)
            camera.PreviousStateIsValid = false;
    }
}
