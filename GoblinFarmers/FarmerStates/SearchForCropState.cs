using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod.Utils;
using UnityEngine;

namespace TestSlaveMod.FarmerStates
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

            DebugDrawRadius(fsm.transform.position, 10f);
            closestPickable = FindClosestPlant(fsm.Humanoid, 10f);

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

        private void DebugDrawRadius(Vector3 center, float radius, int steps = 30)
        {
            for (int i = 0; i < steps; i++)
            {
                float angle = i * Mathf.PI * 2f / steps;

                Vector3 pos = center + new Vector3(
                    Mathf.Cos(angle),
                    0f,
                    Mathf.Sin(angle)
                ) * radius;

                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                marker.transform.position = pos;
                marker.transform.localScale = Vector3.one * 0.2f;

                UnityEngine.Object.Destroy(marker, 2f);
            }
        }

        private Pickable FindClosestPlant(Humanoid humanoid, float maxRange)
        {
            if (humanoid == null)
            {
                Jotunn.Logger.LogInfo($"humanoid in plant search is null");
                return null;
            }








            Vector3 center = humanoid.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, maxRange, fsm.PickableLayerMask);

            Pickable closest = null;
            float closestDist = float.MaxValue;

            foreach (Collider hit in hits)
            {
                if (hit == null)
                    continue;

                Pickable pickable = hit.GetComponentInParent<Pickable>();
                if (pickable == null)
                    continue;

                if (!pickable.gameObject.activeInHierarchy)
                    continue;

                ZNetView nview = pickable.GetComponent<ZNetView>();
                if (nview == null || !nview.IsValid())
                    continue;

                
                if (!PickableUtils.FilterPickable(pickable.gameObject.name,fsm))
                    continue;

                float dist = Vector3.Distance(center, pickable.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = pickable;
                }
            }

            return closest;

        }

        


    }
}
