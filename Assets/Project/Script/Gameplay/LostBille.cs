using Goblfin;
using UnityEngine;

namespace Project.Gameplay
{
    public class LostBille : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.tag == "Ball")
            {
                Debug.Log("Ball Entered");
                PrefabPool.Release(collision.gameObject);
            }
        }
    }
}
