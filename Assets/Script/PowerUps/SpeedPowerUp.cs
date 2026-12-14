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

        PlayerController1 player = other.GetComponentInChildren<PlayerController1>();

        if (player != null)
            return;

        collected = true;

        player.ApplySpeedPowerUp(speedMultiplier, duration);

        NetworkObject.Despawn(true);

    }

    

}
