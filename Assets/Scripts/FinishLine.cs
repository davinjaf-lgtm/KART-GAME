using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FinishLine : MonoBehaviour
{
    void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<KartController>() != null)
        {
            GameManager.Instance?.Win();
        }
    }
}
