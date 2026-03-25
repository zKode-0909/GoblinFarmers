using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoblinFarmers.FarmerStates
{
    public class OnShipState : IState
    {
        FarmerStateMachine fsm;
        public OnShipState(FarmerStateMachine fsm) { 
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the ON SHIP state");
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the ON SHIP state");
        }

        public void Tick(float dt)
        {

            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }
        }


    }
}
