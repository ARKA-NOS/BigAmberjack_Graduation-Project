using _Scripts._Core._EventSystem;
using _Scripts.Agent.Players.Modules;
using _Scripts.DevLib.ModuleSystem;
using _Scripts.UI.PlayerUI.InteractUI_system;
using UnityEngine;

namespace _Scripts.Agent.Players.InteractSystem
{
    public class InteractModule : AbstractPlayerModule
    {
        [SerializeField] private LayerMask interactLayer;
        [SerializeField] private float interactDistance = 5;
        
        private const int ResultSize = 64;
        
        private ContactFilter2D contactFilter;
        
        private ICanInteract _interact;
        
        private Collider2D[] result;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            result = new Collider2D[ResultSize];

            contactFilter.useTriggers = true;
            contactFilter.useLayerMask = true;
            contactFilter.layerMask = interactLayer;
            
            PlayerInput.OnInteractKeyPressed += InteractKeyPressed;
        }

        private void OnDestroy()
        {
            PlayerInput.OnInteractKeyPressed -= InteractKeyPressed;
        }

        private void InteractKeyPressed()
        {
            _interact?.Interact(_owner);
        }
        
        private void FixedUpdate()
        {
            _interact = null;

            int count = Physics2D.OverlapCircle(transform.position, interactDistance, contactFilter, result);
            
            float minDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider2D currentCollider = result[i];
                float currentDistance = Vector2.Distance(transform.position, currentCollider.transform.position);

                if (minDistance > currentDistance && currentCollider.TryGetComponent(out ICanInteract interact))
                {
                    minDistance = currentDistance;
                    _interact =  interact;
                }
            }
        }

        private void Update()
        {
            SetInteractUI();
        }

        private void SetInteractUI()
            => EventBus<InteractUISettingEvent>.Raise(
                InteractUIEvent.InteractUISettingEvent.Init(
                    TryGetInteractPos(out Vector2 pos), pos));
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, interactDistance);

            if (!TryGetInteractPos(out Vector2 pos)) return;
            
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(pos, 0.3f);
        }
        
        private bool TryGetInteractPos(out Vector2 pos)
        {
            bool a = _interact as Object != null;
            pos = a ? _interact.Position : Vector2.zero;
            return a;
        }
    }
}