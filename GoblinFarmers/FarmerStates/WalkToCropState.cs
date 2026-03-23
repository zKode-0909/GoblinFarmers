using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoblinFarmers.Utils;
using UnityEngine;

namespace GoblinFarmers.FarmerStates
{
    public class WalkToCropState : IState
    {
        FarmerStateMachine fsm;
        private const float CropReachRange = 1f;
        bool loggedReachedCrop;

        public WalkToCropState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            loggedReachedCrop = false;
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the WALK TO CROP state");
            if (fsm.CurrentPickable != null)
            {
                DebugUtils.DrawMarkerAtTarget(fsm.CurrentPickable.transform.position);
            }
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the WALK TO CROP state");
        }

        public void Tick(float dt)
        {


            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (fsm.CurrentPickable == null) {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have discovered that the crop I was walking towards is null!");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (MovementUtils.IsCloseToTarget(fsm.transform.position,fsm.CurrentPickable.transform.position,CropReachRange)) {
                if (!loggedReachedCrop) {
                    loggedReachedCrop = true;
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} have reached the crop {fsm.CurrentPickable.name}!");
                }
                if (PickableUtils.IsPickableStillValid(fsm.CurrentPickable, fsm))
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} have reached the crop {fsm.CurrentPickable.name} and it is still valid, transitioning state!");
                    fsm.ChangeState(new HarvestCropState(fsm));
                    return;
                }
                else {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} have reached the crop {fsm.CurrentPickable.name} and it is no longer valid!");
                    fsm.CurrentPickable = null;
                    fsm.CurrentPlant = null;
                    fsm.CurrentSeed = null;
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }
                
                
            }

            MovementUtils.MoveTowardTarget(fsm.transform.position,fsm.CurrentPickable.transform.position,fsm);
        }


     

   

        

        
    }
}
