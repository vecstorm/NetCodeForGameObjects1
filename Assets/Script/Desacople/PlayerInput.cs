
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerInput : NetworkBehaviour
{
    [SerializeField] private PlayerController1 playerController;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float aimDistance = 100f;

    [SerializeField] CameraController cameraController;

    [SerializeField] float pointToRayY = 0.5f;


	private void Awake()
    {
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController1>();
        }
    }

	public override void OnNetworkSpawn()
	{
        if (!IsOwner){
            enabled = false;
            return;
        }
        playerCamera = Camera.main;
	}

    private void Update()
    {
        // Solo el propietario lee su propio teclado
        if (!IsOwner) return;

        if (Keyboard.current == null) return;

        float h = 0f;
        float v = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            h -= 1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            h += 1f;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            v -= 1f;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            v += 1f;

		if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
		{
			playerController.RequestInteract();
		}

		Vector2 input = Vector2.ClampMagnitude( new Vector2(h, v), 1f);

        playerController.SendMovementInput(input, cameraController.Yaw, cameraController.Pitch);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            playerController.RequestJump();

        if (Keyboard.current.cKey.wasPressedThisFrame)
            playerController.RequestColorChange();

        /*if (Keyboard.current.fKey.wasPressedThisFrame)
            playerController.RequestShoot();*/

        if (Keyboard.current.fKey.IsPressed())
            Shoot();
    }

    private void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, pointToRayY, 0f));

        Vector3 aimPoint = ray.GetPoint(aimDistance);

        RaycastHit[] hits = Physics.RaycastAll(ray, aimDistance);

        float closestDistance = aimDistance;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            if(hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                aimPoint = hit.point;
            }
        }

        playerController.RequestShoot(aimPoint);
    }
}
