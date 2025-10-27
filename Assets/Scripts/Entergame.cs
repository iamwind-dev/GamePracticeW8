using UnityEngine;

public class Entergame : MonoBehaviour
{
    public Canvas GameMenu;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameMenu.enabled = true;
        }
    }
}
