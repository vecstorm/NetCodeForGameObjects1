
using UnityEngine;
using Unity.Netcode;

public class JumpPowerUp : NetworkBehaviour
{
    [SerializeField] private float jumpMultiplier = 2f;
    [SerializeField] private float duration = 5f;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {

        Debug.Log("Ha entrado en el trigger");
        if (!IsServer)
            return;

        if (collected)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        Debug.Log("PowerUp de salto recogido");

        collected = true;

        player.ApplyJumpPowerUp(jumpMultiplier, duration);

        NetworkObject.Despawn(false);
        gameObject.SetActive(false);
    }
}
