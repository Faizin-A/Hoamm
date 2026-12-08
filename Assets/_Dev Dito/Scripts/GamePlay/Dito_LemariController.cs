using UnityEngine;

public class Dito_LemariController : Dito_InteractableObject
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float rotationSpeed = 180f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen;
    public bool IsOpen => isOpen;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public override void Interact()
    {
        ToggleDoor();
    }

    public void ToggleDoor()
    {
        if (Dito_AudioManager.Instance != null)
        {
            if (isOpen)
                Dito_AudioManager.Instance.PlayOpenCabinet();
            else
                Dito_AudioManager.Instance.PlayCloseCabinet();
        }
        isOpen = !isOpen;
        Debug.Log(isOpen ? "[DOOR] Pintu dibuka." : "[DOOR] Pintu ditutup.");
    }
}