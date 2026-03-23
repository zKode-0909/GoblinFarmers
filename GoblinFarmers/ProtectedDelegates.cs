using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers
{
    public static class ProtectedDelegates
    {
        private static MethodInfo followMethod;

        public static void BuildDelegates()
        {
            followMethod = AccessTools.Method(typeof(MonsterAI), "Follow");
            if (followMethod == null)
            {
                Jotunn.Logger.LogError("Could not find MonsterAI.Follow");
            }
        }

        public static void Follow(MonsterAI ai, GameObject go, float dt)
        {
            if (followMethod == null || ai == null || go == null)
                return;

            followMethod.Invoke(ai, new object[] { go, dt });
        }
    }
}
