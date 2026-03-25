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
        private static MethodInfo findConsumableMethod;

        public static void BuildDelegates()
        {
            followMethod = AccessTools.Method(typeof(MonsterAI), "Follow");
            if (followMethod == null)
            {
                Jotunn.Logger.LogError("Could not find MonsterAI.Follow");
            }

            findConsumableMethod = AccessTools.Method(typeof(MonsterAI), "FindClosestConsumableItem");
            if (findConsumableMethod == null) {
                Jotunn.Logger.LogError("Could not find 'FindClosestConsumeableItem'");
            }
        }

        public static void Follow(MonsterAI ai, GameObject go, float dt)
        {
            if (followMethod == null || ai == null || go == null)
                return;

            followMethod.Invoke(ai, new object[] { go, dt });
        }

        public static ItemDrop FindConsumable(MonsterAI ai, float maxRange) {

            Jotunn.Logger.LogInfo("In find consumable method");

            if (findConsumableMethod == null) {
                Jotunn.Logger.LogInfo("Find consuable method is null");
                return null;
            } 

            var result = findConsumableMethod.Invoke(ai, new object[] { maxRange });

            if (result != null)
            {
                Jotunn.Logger.LogInfo($"Returned type: {result.GetType()}");
            }
            else {
                Jotunn.Logger.LogInfo("RESULT IS NULL");
            }

            return result as ItemDrop;
        }
    }
}
