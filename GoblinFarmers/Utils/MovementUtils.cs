using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers.Utils
{
    public static class MovementUtils
    {
        public static void MoveTowardTarget(Vector3 currentPos, Vector3 targetPos, FarmerStateMachine fsm)
        {


            Vector3 direction = targetPos - currentPos;
            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.01f)
            {
                fsm.Humanoid.SetMoveDir(Vector3.zero);
                return;
            }

            fsm.MonsterAI.MoveTowards(direction.normalized, false);
        }

        public static bool IsCloseToTarget(Vector3 currentPos,Vector3 targetPos,float range)
        {

            currentPos.y = 0f;
            targetPos.y = 0f;

            return (targetPos - currentPos).sqrMagnitude <= range * range;
        }


    }
}
