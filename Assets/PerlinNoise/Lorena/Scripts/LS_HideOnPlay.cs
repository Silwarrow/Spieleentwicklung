using UnityEngine;

/// <summary>
/// This class is responsible for hiding a GameObject when the game starts.
/// </summary>
public class LS_HideOnPlay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
