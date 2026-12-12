using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Core.Contract
{
    public static class Utilities
    {
        public static void Hide(this CanvasGroup canvas)
        {
            canvas.alpha = 0;
            canvas.interactable = false;
            canvas.blocksRaycasts = false;
        }

        public static void Show(this CanvasGroup canvas)
        {
            canvas.alpha = 1;
            canvas.interactable = true;
            canvas.blocksRaycasts = true;
        }
    }
}