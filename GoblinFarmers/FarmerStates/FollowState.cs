using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections.LowLevel.Unsafe;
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

                if (TryGetBoatUnderGoblin(fsm.Humanoid, out var ship)) { 
                    fsm.CurrentShip = ship;
                    fsm.ChangeState(new OnShipState(fsm));
                    return;
                }
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            ProtectedDelegates.Follow(fsm.MonsterAI, fsm.MonsterAI.GetFollowTarget(), dt);
        }

        private bool TryGetBoatUnderGoblin(Humanoid humanoid, out Ship ship)
        {
            ship = null;

            if (humanoid == null)
                return false;

            Vector3 origin = humanoid.transform.position + Vector3.up * 0.5f;
            float radius = 0.4f;
            float distance = 1.5f;

            if (Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit, distance))
            {
                ship = hit.collider.GetComponentInParent<Ship>();
                Jotunn.Logger.LogInfo("I AM ON A BOAT");
                return ship != null;
            }

            return false;
        }
    }
}
