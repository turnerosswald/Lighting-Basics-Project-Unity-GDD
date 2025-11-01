using UnityEngine;

public class DayEffect : MonoBehaviour
{
    [SerializeField]
    [Tooltip("x rotation for the day effect")]
    private Transform transform;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(15, 0, 0) * Time.deltaTime);
    }
}
