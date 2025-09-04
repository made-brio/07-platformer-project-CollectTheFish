using UnityEngine;

public class CoinScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {        
            GameManager.Instance.AddCoin(1);
            //AudioManager.Instance.PlayCollectSFX();
            Destroy(gameObject);        
    }
}
