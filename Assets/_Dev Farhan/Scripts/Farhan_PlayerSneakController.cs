using UnityEngine;
using MoreMountains.TopDownEngine;

public class Farhan_PlayerSneakController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterMovement characterMovement;
    [SerializeField] private Animator playerAnimator;

    [Header("Movement Settings")]
    [SerializeField] private float normalSpeedMultiplier = 1f;
    [SerializeField] private float sneakSpeedMultiplier = 0.45f;

    [Header("Animation Settings")]
    [SerializeField] private float normalAnimationSpeed = 0.8f;
    [SerializeField] private float sneakAnimationSpeed = 0.3f;

    private void Awake()
    {
        if (characterMovement == null)
        {
            characterMovement = GetComponent<CharacterMovement>();
        }

        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        bool isSneaking =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        if (characterMovement != null)
        {
            characterMovement.MovementSpeedMultiplier =
                isSneaking ? sneakSpeedMultiplier : normalSpeedMultiplier;
        }
    }

   private void LateUpdate()
{
    float horizontal = Input.GetAxisRaw("Horizontal");
    float vertical = Input.GetAxisRaw("Vertical");

    bool isMoving =
        Mathf.Abs(horizontal) > 0.1f ||
        Mathf.Abs(vertical) > 0.1f;

    bool isSneaking =
        Input.GetKey(KeyCode.LeftShift) ||
        Input.GetKey(KeyCode.RightShift);

    if (playerAnimator == null)
    {
        return;
    }

    playerAnimator.SetBool("Sneaking", isSneaking && isMoving);

    float animationSpeed = 0f;

    if (isMoving)
    {
        animationSpeed = isSneaking
            ? sneakAnimationSpeed
            : normalAnimationSpeed;
    }

    playerAnimator.SetFloat("Speed", animationSpeed);
}

    private void OnDisable()
    {
        if (characterMovement != null)
        {
            characterMovement.MovementSpeedMultiplier =
                normalSpeedMultiplier;
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("Sneaking", false);
            playerAnimator.SetFloat("Speed", 0f);
        }
    }
}