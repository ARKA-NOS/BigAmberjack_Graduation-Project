using System.Collections;
using _Scripts._Core._Debug;
using _Scripts.Agent.Enemies.Bosses;
using _Scripts.UI.RunEnd;
using UnityEngine;

namespace _Scripts.Maps.New_Map.BossMapSystem
{
    // 보스맵의 보스가 모두 처치되면 탐험 종료(BossCleared)를 알린다. 보스맵 프리팹의 루트에 붙인다.
    // 결과창이 뜨면 게임 시간이 멈추므로, 사망 연출이 끝나 보스가 제거된 뒤 보상 코인이 들어올 시간까지 기다린다.
    public class BossClearReporter : MonoBehaviour
    {
        [Tooltip("보스가 사라진 뒤 결과창을 열기까지 기다리는 시간(초)")]
        [SerializeField, Min(0f)] private float resultDelay = 2.5f;

        private IEnumerator Start()
        {
            BossBase[] bosses = GetComponentsInChildren<BossBase>(true);

            if (bosses.Length == 0)
            {
                FDebug.LogWarning("[BossClearReporter] 보스맵에 보스가 없어 클리어를 알릴 수 없습니다.", this);
                yield break;
            }

            yield return new WaitUntil(() => AreAllRemoved(bosses));
            yield return new WaitForSeconds(resultDelay);

            RunEndEvents.RaiseRunEnded(RunEndReason.BossCleared);
        }

        // 적은 사망 연출을 마친 뒤 스스로 파괴된다.
        private static bool AreAllRemoved(BossBase[] bosses)
        {
            foreach (BossBase boss in bosses)
            {
                if (boss != null)
                    return false;
            }

            return true;
        }
    }
}
