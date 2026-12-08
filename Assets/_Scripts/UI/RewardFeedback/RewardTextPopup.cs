using TMPro;
using UnityEngine;

namespace _Scripts.UI.RewardFeedback
{
    // 월드에 잠깐 떠올랐다가 흐려지며 사라지는 보상 글자. 데미지 인디케이터와 비슷한 연출이다.
    [DisallowMultipleComponent, RequireComponent(typeof(TextMeshPro))]
    public class RewardTextPopup : MonoBehaviour
    {
        [SerializeField] private Color gainColor = new(0.35f, 1f, 0.45f, 1f);
        [SerializeField] private Color lossColor = new(1f, 0.4f, 0.4f, 1f);
        [SerializeField, Min(0.1f)] private float duration = 1.2f;
        [Tooltip("사라질 때까지 위로 떠오르는 거리(월드 단위)")]
        [SerializeField, Min(0f)] private float riseDistance = 1f;
        [Tooltip("전체 수명 중 흐려지기 시작하는 시점")]
        [SerializeField, Range(0f, 0.95f)] private float fadeStart = 0.55f;

        private TextMeshPro _label;
        private Vector3 _origin;
        private float _startedAt;

        private void Awake()
        {
            _label = GetComponent<TextMeshPro>();
        }

        public void Show(RewardTextData data)
        {
            _origin = data.Position;
            _startedAt = Time.time;
            _label.text = data.Text;
            _label.color = data.IsLoss ? lossColor : gainColor;
            transform.position = _origin;
        }

        private void Update()
        {
            float t = Mathf.Clamp01((Time.time - _startedAt) / duration);

            transform.position = _origin + Vector3.up * (riseDistance * Mathf.SmoothStep(0f, 1f, t));
            _label.alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fadeStart, 1f, t));

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
