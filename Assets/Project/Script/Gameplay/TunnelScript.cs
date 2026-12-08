using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Gameplay
{
    public class TunnelScript : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.tag == "Ball")
            {
                var order = other.gameObject.GetComponent<SpriteRenderer>().sortingOrder;
                if (order >= 3)
                {
                    other.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 5;
                }
            }
        }
    }
}
