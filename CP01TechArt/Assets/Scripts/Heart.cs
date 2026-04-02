using UnityEngine;

public class Heart : MonoBehaviour
{

    public GameObject heartEffect;

    public void PlayEffect(Vector3 position)
    {
        GameObject effect = Instantiate(heartEffect, position, Quaternion.identity);
        Destroy(effect, 2f);
    }


}
