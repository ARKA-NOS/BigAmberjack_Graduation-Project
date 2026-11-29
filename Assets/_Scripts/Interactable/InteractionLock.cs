using System;
using System.Collections;
using System.Collections.Generic;
using _Scripts.Agent.Enemies;
using _Scripts.Maps;
using UnityEngine;

namespace _Scripts.Interactable
{
    // 상자/NPC 같은 상호작용 오브젝트에 붙여서, 주변 반경 안에 살아 있는 적이 있으면 상호작용을 잠근다.
    // 적을 모두 처치하거나 적이 반경 밖으로 나가면 다시 열린다. (출구 Portal에는 붙이지 않는다)
    // 주변 적은 물리 조회로 찾으므로 RoomController가 없는 맵이나 테스트 씬에서도 잠긴다.
    // RoomController 아래에 있으면 방의 판정도 함께 본다. 반경 안의 웨이브형 전투 구역이 진행 중이면,
    // 적 유무와 상관없이 마지막 웨이브가 끝날 때까지 잠근다.
    // 실제로 상호작용을 막는 건 이 컴포넌트를 구독하는 쪽(Chest, Npc)이 LockChanged를 받아 처리한다.
    public class InteractionLock : MonoBehaviour
    {
        private const float CheckInterval = 0.2f;

        [Tooltip("이 반경 안에 살아 있는 적이 있으면 잠긴다.")]
        [SerializeField, Min(0f)] private float lockRadius = 8f;
        [Tooltip("적을 찾을 레이어. 기본값은 Enemy.")]
        [SerializeField] private LayerMask enemyLayer = 1 << 8;
        [Tooltip("잠겨 있을 때 켜지는 표시(자물쇠 아이콘 등). 비워두면 표시하지 않는다.")]
        [SerializeField] private GameObject lockedVisual;

        private readonly List<Collider2D> _hits = new();
        private RoomController _room;
        private Coroutine _routine;

        public bool IsLocked { get; private set; }

        public event Action<bool> LockChanged;

        private void Awake()
        {
            _room = GetComponentInParent<RoomController>();

            if (lockedVisual != null)
                lockedVisual.SetActive(false);
        }

        private void OnEnable()
        {
            _routine = StartCoroutine(CheckRoutine());
        }

        private void OnDisable()
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = null;
        }

        private IEnumerator CheckRoutine()
        {
            WaitForSeconds interval = new WaitForSeconds(CheckInterval);

            while (true)
            {
                Refresh();
                yield return interval;
            }
        }

        private void Refresh()
        {
            bool locked = HasAliveEnemyNearby() ||
                          (_room != null && _room.IsInteractionLocked(transform.position, lockRadius));

            if (locked == IsLocked)
                return;

            IsLocked = locked;

            if (lockedVisual != null)
                lockedVisual.SetActive(locked);

            LockChanged?.Invoke(locked);
        }

        private bool HasAliveEnemyNearby()
        {
            ContactFilter2D filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(enemyLayer);

            int count = Physics2D.OverlapCircle(transform.position, lockRadius, filter, _hits);

            for (int i = 0; i < count; i++)
            {
                EnemyBase enemy = _hits[i].GetComponentInParent<EnemyBase>();

                if (RoomController.IsAlive(enemy))
                    return true;
            }

            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, lockRadius);
        }
    }
}
