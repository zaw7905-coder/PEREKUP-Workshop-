using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float distance = 3f;
    private WorldInteractable current;

    private void Awake()
    {
        if (viewCamera == null) viewCamera = GetComponent<Camera>();
        if (viewCamera == null) viewCamera = Camera.main;
    }

    private void Update()
    {
        current = null;
        if (viewCamera == null) return;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward,
            out RaycastHit hit, distance))
            current = hit.collider.GetComponentInParent<WorldInteractable>();
#if UNITY_EDITOR || UNITY_STANDALONE
        if (current != null && Input.GetKeyDown(KeyCode.E)) current.Interact();
#endif
    }

    public void InteractButton() { if (current != null) current.Interact(); }

    private void OnGUI()
    {
        if (current == null) return;
        GUI.Box(new Rect(Screen.width / 2f - 115, Screen.height - 100, 230, 42),
            $"E / ВЗАИМОДЕЙСТВИЕ: {current.Prompt}");
    }
}