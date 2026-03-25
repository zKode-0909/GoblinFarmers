using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoblinFarmers.FarmerStates
{
    public class LookForFoodState : IState
    {
        FarmerStateMachine fsm;

        public LookForFoodState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the LOOK FOR FOOD STATE state");
            var consumable = ProtectedDelegates.FindConsumable(fsm.MonsterAI,15f);
            if (consumable != null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have found the consumable: {consumable.name}");
            }
            else {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} was not able to find any consumables");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the LOOK FOR FOOD STATE state");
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
