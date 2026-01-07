using UnityEngine;

public class StarManager : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            this.gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }
}
