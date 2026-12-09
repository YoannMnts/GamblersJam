using Goblfin;
using UnityEngine;

namespace Project.Gameplay
{
    public class LostBille : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            //bon le fait d'ecrire en dure le tag
            //faudrait trouver une maniere plus sexy
            if (collision.tag == "Ball")
            {
                Debug.Log("Ball Entered");
                PrefabPool.Release(collision.gameObject);
            }
        }
    }
}
