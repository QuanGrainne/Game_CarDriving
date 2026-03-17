using UnityEngine;

public class CheckPointScore : MonoBehaviour
{
    private bool daKichHoat = false;

    private void OnTriggerEnter(Collider other)
    {
        if (daKichHoat) return;

        if (other.transform.root.CompareTag("Player"))
        {
            daKichHoat = true;

            GameManager.Instance.QuaCheckPoint();

            GetComponent<Collider>().enabled = false;
        }
    }
}
