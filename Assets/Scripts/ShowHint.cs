using UnityEngine;

public class ShowHint : MonoBehaviour
{
    public GameObject hintObject;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hintObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hintObject.SetActive(false);
        }
    }
}