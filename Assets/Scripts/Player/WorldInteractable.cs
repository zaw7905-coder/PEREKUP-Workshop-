using UnityEngine;

public class WorldInteractable : MonoBehaviour
{
    [SerializeField] private string prompt = "Осмотреть";
    [SerializeField] private DeviceOffer deviceOffer;
    public string Prompt => prompt;

    public void Interact()
    {
        if (deviceOffer == null) deviceOffer = GetComponent<DeviceOffer>();
        if (deviceOffer != null) deviceOffer.Buy();
        else Debug.Log($"Взаимодействие: {name}");
    }
}