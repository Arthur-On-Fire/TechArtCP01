using UnityEngine;

public class HeartPickUp : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // chama o efeito
            FindObjectOfType<Heart>().PlayEffect(transform.position);

            // destrói o item
            Destroy(gameObject);
        }
    }

}
