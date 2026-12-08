using _Scripts._Core._EventSystem;
using UnityEngine;

namespace _Scripts.UI.RewardFeedback
{
    // RewardTextEvents 요청을 받아 팝업을 만든다. 플레이어 UI 프리팹에 하나만 둔다.
    public class RewardTextSpawner : MonoBehaviour
    {
        [SerializeField] private RewardTextPopup popupPrefab;
        [Tooltip("받은 위치에서 이만큼 위(머리 위)에 띄운다.")]
        [SerializeField] private Vector2 offset = new(0f, 2f);

        private void OnEnable() => EventBus<RewardTextEvent>.Subscribe(HandleRewardText);

        private void OnDisable() => EventBus<RewardTextEvent>.UnSubscribe(HandleRewardText);

        private void HandleRewardText(RewardTextEvent evt)
        {
            if (popupPrefab == null)
            {
                Debug.LogWarning($"[{name}] Reward Text Popup 프리팹이 지정되지 않았습니다.", this);
                return;
            }

            RewardTextData data = evt.Value;
            RewardTextData shifted = new(data.Position + (Vector3)offset, data.Text, data.IsLoss);
            Instantiate(popupPrefab).Show(shifted);
        }
    }
}
