using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Dito_KeyItem : Dito_InteractableObject
{
    [Header("Key Settings")]
    public Dito_KeyColor keyColor;

    void Awake()
    {
        interactionName = "Kunci " + keyColor;
        pickupPrompt = "[ LMB ] Ambil Kunci";
    }
}