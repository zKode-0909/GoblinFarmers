using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using TestSlaveMod.FarmerStates;
using UnityEngine;

namespace TestSlaveMod
{
    public class FarmerStateMachine : MonoBehaviour
    {
        public Humanoid Humanoid { get; private set; }
        public MonsterAI MonsterAI { get; private set; }
        public Tameable Tameable { get; private set; }
        public ZNetView ZNetView { get; private set; }
        public string TamedName { get; private set; }

        public Dictionary<string,Plant> ValidPlants { get; private set; }
        
        public Pickable CurrentPickable { get; set; }
   
        public Container CurrentSeedChest { get; set; }

        private IState currentState;
        public IState CurrentState => currentState;
        public string CurrentPlant { get; set; }
        public string CurrentSeed { get; set; }
        

        public LayerMask PickableLayerMask { get; private set; }
        

        private bool initialized;

        private void Awake()
        {
            Humanoid = GetComponent<Humanoid>();
            MonsterAI = GetComponent<MonsterAI>();
            Tameable = GetComponent<Tameable>();
            ZNetView = GetComponent<ZNetView>();

            if (ZNetView != null && ZNetView.GetZDO() != null)
            {
                TamedName = ZNetView.GetZDO().GetString(ZDOVars.s_tamedName);
                Jotunn.Logger.LogInfo($"I, {TamedName} have awoken");
            }

            PickableLayerMask = LayerMask.GetMask("piece_nonsolid");

            var carrotPlant = new Plant("Pickable_Carrot", "$item_carrotseeds", "Carrot_0","CarrotSeeds");

            ValidPlants = new Dictionary<string, Plant>() {
                {"Pickable_Carrot", carrotPlant }
            };
        }

        public void Initialize()
        {
            if (initialized)
                return;

            initialized = true;
            SetInitialState(new IdleState(this));
        }

        public void ChangeState(IState newState)
        {
            if (newState == null)
                return;

            currentState?.OnExit();
            currentState = newState;
            currentState.OnEnter();
        }

        public void SetInitialState(IState initialState)
        {
            if (initialState == null)
                return;

            currentState = initialState;
            currentState.OnEnter();
        }

        public void Tick(float dt)
        {
            currentState?.Tick(dt);
        }
    }
}
