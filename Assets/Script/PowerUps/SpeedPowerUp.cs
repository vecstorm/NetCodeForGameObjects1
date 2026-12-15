using UnityEngine;
using Unity.Netcode;

public class SpeedPowerUp : NetworkBehaviour
{

    //[SerializeField] public GameObject PowerUpSpeedObject;

    public float speedMultiplier;
    public float duration;

    private bool collected = false;


    private void OnTriggerEnter(Collider other)
    {

        if (!IsServer || collected)
            return;

        PlayerController player = other.GetComponentInChildren<PlayerController>();

        if (player != null)
            return;

        collected = true;

        player.ApplySpeedPowerUp(speedMultiplier, duration);

        NetworkObject.Despawn(true);

    }

    

}
