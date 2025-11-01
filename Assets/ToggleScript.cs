using UnityEngine;

public class ToggleScript : MonoBehaviour
{
    [SerializeField]
    [Tooltip("GameObject to toggle")]
    private GameObject directional_light;

    [SerializeField]
    [Tooltip("GameObject to toggle")]
    private GameObject spot_light;


    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            directional_light.SetActive(!directional_light.activeSelf);
            spot_light.SetActive(!spot_light.activeSelf);
        }
    }
}
