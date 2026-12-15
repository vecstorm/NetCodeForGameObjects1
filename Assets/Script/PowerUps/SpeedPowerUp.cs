
using UnityEngine;
using Unity.Netcode;

public class SpeedPowerUp : NetworkBehaviour
{
    [SerializeField] private float speedMultiplier = 1.5f; //Cuanto de velocidad va a multiplicar
    [SerializeField] private float duration = 5f; //Duracion del PowerUp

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


        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        collected = true;


        player.ApplySpeedPowerUp(speedMultiplier, duration);

        //Despawneamos el objeto y hacemos desaparecer el gameObject del powerUp
        NetworkObject.Despawn(false);
        gameObject.SetActive(false);
    }
}
