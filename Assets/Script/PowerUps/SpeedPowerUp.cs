
using UnityEngine;
using Unity.Netcode;

public class SpeedPowerUp : NetworkBehaviour
{
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float duration = 5f;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {

        if (!IsServer)
        {
            return;
        }

        if (collected)
        {
            Debug.Log("PowerUp de velocidad recogido");
            return;
        }


        PlayerController1 player = other.GetComponentInParent<PlayerController1>();

        if (player == null)
        {
            return;
        }


        collected = true;


        player.ApplySpeedPowerUp(speedMultiplier, duration);


        NetworkObject.Despawn(false);
        gameObject.SetActive(false);
    }
}
