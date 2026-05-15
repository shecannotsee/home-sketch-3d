using UnityEngine;

public class DoorInteractable : MonoBehaviour
{
    public float openAngle = 88f;
    public float speed = 5f;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, speed * Time.deltaTime);
    }

    public void Toggle()
    {
        isOpen = !isOpen;
    }
}
