using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod.Utils;

namespace TestSlaveMod.FarmerStates
{
    public class HarvestCropState : IState
    {
        FarmerStateMachine fsm;
        private bool harvestAttempted;
        private float pickupTimer;
        private const float PickupSearchDuration = 1.0f;
        public HarvestCropState(FarmerStateMachine fsm) {
            this.fsm = fsm; 
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the HARVEST CROP state");

            harvestAttempted = false;
            pickupTimer = 0f;

            if (fsm.CurrentPickable == null)
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (!PickableUtils.IsPickableStillValid(fsm.CurrentPickable, fsm))
            {
                fsm.CurrentPickable = null;
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            fsm.CurrentPickable.Interact(fsm.Humanoid, false, false);
            harvestAttempted = true;
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the HARVEST CROP state");
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (!harvestAttempted)
            {
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            pickupTimer += dt;

            var droppedCrop = PickableUtils.FindClosestDroppedPlant(fsm.Humanoid, 6f, fsm);
            if (droppedCrop != null)
            {
                
                /*
                droppedCrop.Interact(fsm.Humanoid, false, false);
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} picked up the dropped crop");
                fsm.CurrentPickable = null;

                //fsm.ChangeState(new IdleState(fsm));
                */
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} see the dropped crop");
                fsm.CurrentPickable = null;
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (pickupTimer >= PickupSearchDuration)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find the dropped crop after harvesting");
                fsm.CurrentPickable = null;
                fsm.ChangeState(new IdleState(fsm)); // or IdleState if you prefer
                return;
            }
        }

        
    }
}
