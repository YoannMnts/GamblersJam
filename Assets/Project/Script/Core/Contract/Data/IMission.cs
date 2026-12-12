using System;
using UnityEngine;

namespace Project.Core.Contract
{
    public interface IMission
    {
        public float timeToMake { get; }
        public bool IsCompleted { get;  }
        event Action OnCompleted;
        void Dispose();
    }
}