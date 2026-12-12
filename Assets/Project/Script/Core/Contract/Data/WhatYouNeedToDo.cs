using UnityEngine;

namespace Project.Core.Contract
{
    public abstract class WhatYouNeedToDo : ScriptableObject
    {
        public abstract IMission CreatMission ();
    }
}