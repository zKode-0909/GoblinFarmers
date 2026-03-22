using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod.Utils;
using UnityEngine;

namespace TestSlaveMod.FarmerStates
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
                DrawMarkerAtTarget(fsm.CurrentPickable.transform.position);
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

            if (IsCloseToCrop(CropReachRange)) {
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

            MoveTowardCrop();
        }


        private void MoveTowardCrop()
        {
            if (fsm.CurrentPickable == null)
                return;

            Vector3 currentPos = fsm.transform.position;
            Vector3 targetPos = fsm.CurrentPickable.transform.position;

            Vector3 direction = targetPos - currentPos;
            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.01f)
            {
                fsm.Humanoid.SetMoveDir(Vector3.zero);
                return;
            }

            fsm.MonsterAI.MoveTowards(direction.normalized, false);
        }

        private bool IsCloseToCrop(float range)
        {
            if (fsm.CurrentPickable == null)
                return false;

            Vector3 currentPos = fsm.transform.position;
            Vector3 cropPos = fsm.CurrentPickable.transform.position;

            currentPos.y = 0f;
            cropPos.y = 0f;

            return (cropPos - currentPos).sqrMagnitude <= range * range;
        }

        private void DrawMarkerAtTarget(Vector3 position, float size = 0.35f, float lifetime = 2f)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * size;

            UnityEngine.Object.Destroy(marker.GetComponent<Collider>());
            UnityEngine.Object.Destroy(marker, lifetime);
        }

        
    }
}
