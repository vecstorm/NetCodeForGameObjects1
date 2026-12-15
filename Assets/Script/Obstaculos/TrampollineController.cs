using System;
using Unity.Netcode;
using UnityEngine;

public class TrampollineController : NetworkBehaviour
{
    [SerializeField] private float bounceForce = 15f;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null) return;

        Rigidbody rb = player.GetComponentInChildren<Rigidbody>();

        if (rb == null) return;

        // Impulsamos al jugador hacia arriba
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
    }
}
