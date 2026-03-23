using GoblinFarmers.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoblinFarmers.FarmerStates
{
    public class StoreHarvestInChestState : IState
    {
        FarmerStateMachine fsm;
        Container storageContainer;
        Plant plantData;

        public StoreHarvestInChestState(FarmerStateMachine fsm,Container container) {
            this.fsm = fsm;
            this.storageContainer = container;
        }
        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the Store Harvest state");

            if (storageContainer == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have null storage container");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            plantData = fsm.ValidPlants[fsm.CurrentPlant];

            if (plantData == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have null plant data");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var gobboInventory = fsm.Humanoid.GetInventory();
            var chestInventory = storageContainer.GetInventory();

            if (gobboInventory == null || chestInventory == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have null inventory reference");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var itemToStore = ContainerUtils.FindItemInInventory(gobboInventory, plantData.DroppedName);
            if (itemToStore == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} was not able to get the item to store");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            if (ObjectDB.instance == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have null object db instance");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var cropPrefab = ObjectDB.instance.GetItemPrefab(plantData.DroppedName);
            if (cropPrefab == null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have null crop prefab");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            var amount = itemToStore.m_stack;

            if (!chestInventory.CanAddItem(cropPrefab))
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} cannot store item in this chest");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            bool added = chestInventory.AddItem(cropPrefab, amount);
            if (!added)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} failed to add item to chest");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }

            gobboInventory.RemoveItem(itemToStore, amount);

            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have done my job!");
            fsm.ChangeState(new IdleState(fsm));
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the Store Harvest state");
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
