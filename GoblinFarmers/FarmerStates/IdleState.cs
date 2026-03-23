using GoblinFarmers.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers.FarmerStates
{
    public class IdleState : IState
    {
        private FarmerStateMachine fsm;
        private Vector3 patrolCenter;
        private Vector3 currentTarget;

        private float patrolRadius = 10f;
        private float arriveDistance = 0.75f;
        private float repathTimer;
        private float repathInterval = 15f;
        private float cropCheckTimer;
        private float cropCheckInterval = 15f;
        private float moveSpeed = 2f;

        public IdleState(FarmerStateMachine fsm)
        {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the idle state");
            patrolCenter = fsm.transform.position;
            cropCheckTimer = 0f;
            repathTimer = 0f;
            PickNewIdleTarget();
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null) {
                fsm.ChangeState(new FollowState(fsm));
                return; 
            }

           cropCheckTimer += dt;
            repathTimer += dt;

            
            if (cropCheckTimer >= cropCheckInterval)
            {
                fsm.ChangeState(new SearchForCropState(fsm));
                return;
            }

            float distToTarget = Vector3.Distance(fsm.transform.position, currentTarget);

            if (distToTarget <= arriveDistance || repathTimer >= repathInterval)
            {
                PickNewIdleTarget();
                repathTimer = 0f;
            }

            MovementUtils.MoveTowardTarget(fsm.transform.position,currentTarget,fsm);
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the idle state");
        }

        private void PickNewIdleTarget()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} am Picking new target to walk to");
           
            Vector2 circle = UnityEngine.Random.insideUnitCircle * patrolRadius;
            currentTarget = patrolCenter + new Vector3(circle.x, 0f, circle.y);
        }

  

       


    }
}
