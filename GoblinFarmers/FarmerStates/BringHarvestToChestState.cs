using GoblinFarmers.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoblinFarmers.FarmerStates
{
    public class BringHarvestToChestState : IState
    {
        FarmerStateMachine fsm;
        Plant plantData;
        Container containerTarget;
        private const float ChestReachRange = 2f;

        public BringHarvestToChestState(FarmerStateMachine fsm) {
            this.fsm = fsm;
        }
        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the RETURN HARVEST state");
            plantData = fsm.ValidPlants[fsm.CurrentPlant];

            if (plantData == null) {
                Jotunn.Logger.LogInfo($"$I {fsm.TamedName} have null plant data");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }



            var containerWithCrop = ContainerUtils.FindContainerWithItem(fsm.Humanoid, plantData.DroppedName, 20f);

            Container backupContainer = null;

            if (containerWithCrop == null) {
                if (ObjectDB.instance == null)
                {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} could not find ObjectDB instance");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                var cropPrefab = ObjectDB.instance.GetItemPrefab(plantData.DroppedName);

                if (cropPrefab == null) {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} do not have a crop prefab to search for");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                var cropPrefabItemData = cropPrefab.GetComponent<ItemDrop>().m_itemData;

                if (cropPrefabItemData == null) {
                    Jotunn.Logger.LogInfo($"I {fsm.TamedName} failed to get crop prefab item data");
                    fsm.ChangeState(new IdleState(fsm));
                    return;
                }

                backupContainer = ContainerUtils.FindClosestNonFullContainer(fsm.Humanoid,cropPrefabItemData,1,20f);
            }

            if (containerWithCrop == null && backupContainer == null) {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} was not able to find any containers");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (containerWithCrop != null)
            {
                containerTarget = containerWithCrop;
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} am heading to a container with a crop in it that I can stack on");
            }
            else {
                containerTarget = backupContainer;
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} am heading to a container with a spot to store this crop");
            }
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the RETURN HARVEST state");
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (containerTarget == null) {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have a null container target");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (MovementUtils.IsCloseToTarget(fsm.transform.position, containerTarget.transform.position, ChestReachRange)) {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have reached my chest target");
                fsm.ChangeState(new StoreHarvestInChestState(fsm,containerTarget));
                return;
            }

            MovementUtils.MoveTowardTarget(fsm.transform.position, containerTarget.transform.position, fsm);

            

            
        }
    }
}
