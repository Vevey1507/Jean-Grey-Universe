using UnityEngine;

public class NotePopupController : MonoBehaviour
{
    public Transform playerCamera;
    public GameObject popup;

    public float distance = 1.2f;

    public void ShowNote()
    {
        popup.SetActive(true);

        popup.transform.position =
            playerCamera.position +
            playerCamera.forward * distance;

        popup.transform.rotation =
            Quaternion.LookRotation(
                -playerCamera.forward,
                playerCamera.up
            );
    }

    public void CloseNote()
    {
        popup.SetActive(false);
    }
}