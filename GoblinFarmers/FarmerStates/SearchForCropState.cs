using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoblinFarmers.Utils;
using UnityEngine;

namespace GoblinFarmers.FarmerStates
{
    public class SearchForCropState : IState
    {
        FarmerStateMachine fsm;

        Pickable closestPickable;
        private bool loggedFoundPickable;

        public SearchForCropState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
           
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the crop search state");

            loggedFoundPickable = false;
            closestPickable = null;

            DebugUtils.DebugDrawRadius(fsm.transform.position, 10f);
            closestPickable = PickableUtils.FindClosestPlant(fsm.Humanoid,fsm, 10f);

            fsm.CurrentPickable = closestPickable;

            if (closestPickable != null)
            {
                fsm.CurrentPlant = closestPickable.gameObject.name.Replace("(Clone)", "");
            }
            else
            {
                fsm.CurrentPlant = null;
            }

        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the crop search state");
            //fsm.Humanoid.ForceJump(Vector3.up * 10f, true); fuck this gobbo, so the way it works is that every 15 seconds they check for crops in their proximity, but I made them jump when they search cuz I was being cheeky
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (closestPickable != null)
            {
                if (!loggedFoundPickable)
                {
                    Jotunn.Logger.LogInfo($"I, {fsm.TamedName} have found the pickable: {closestPickable.gameObject.name}");
                    loggedFoundPickable = true;
                }

                fsm.ChangeState(new SearchForSeedState(fsm));
                return;
            }
            else {
                Jotunn.Logger.LogInfo($"I, {fsm.TamedName} have not found any pickables, going back to idle state");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }
        }

        

       

        


    }
}
