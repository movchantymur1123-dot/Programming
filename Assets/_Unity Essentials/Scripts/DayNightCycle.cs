using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public float dayDuration = 60f; // сколько секунд длится полный день

    void Update()
    {
        float rotationSpeed = 360f / dayDuration;
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}