using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace GoblinFarmers.FarmerStates
{
    public class FollowState : IState
    {
        private FarmerStateMachine fsm;
   

        public FollowState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the follow state");
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the follow state");
        }

        public void Tick(float dt)
        {
            var target = fsm.MonsterAI.GetFollowTarget();

            if (target == null)
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            ProtectedDelegates.Follow(fsm.MonsterAI, fsm.MonsterAI.GetFollowTarget(), dt);
        }
    }
}
