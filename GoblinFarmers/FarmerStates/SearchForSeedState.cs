using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod.Utils;

namespace TestSlaveMod.FarmerStates
{
    public class SearchForSeedState : IState
    {
        FarmerStateMachine fsm;
        string currentSeed;

        public SearchForSeedState(FarmerStateMachine fsm) {
            this.fsm = fsm;
        }

        public void OnEnter()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have entered the SEED search state");
            var chest = ContainerUtils.FindClosestContainer(fsm.Humanoid, 15f);
            fsm.CurrentSeedChest = chest;

            if (chest != null && !string.IsNullOrEmpty(fsm.CurrentPlant) && fsm.ValidPlants.TryGetValue(fsm.CurrentPlant, out Plant plant))
            {
                if (ContainerUtils.InventoryHasRequiredSeeds(chest.GetInventory(), plant.SeedName))
                {
                    currentSeed = plant.SeedName;
                }
            }

            fsm.CurrentSeed = currentSeed;
        }

        public void OnExit()
        {
            Jotunn.Logger.LogInfo($"I {fsm.TamedName} have exited the SEED search state");
        }

        public void Tick(float dt)
        {
            if (fsm.MonsterAI.GetFollowTarget() != null)
            {
                fsm.ChangeState(new FollowState(fsm));
                return;
            }

            if (currentSeed != null)
            {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have found the seeds: {currentSeed}");
                fsm.ChangeState(new GatherSeedState(fsm));
                return;
            }
            else {
                Jotunn.Logger.LogInfo($"I {fsm.TamedName} have not found any seeds");
                fsm.ChangeState(new IdleState(fsm));
                return;
            }
        }
    }
}
