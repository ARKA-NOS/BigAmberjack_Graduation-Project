using _Scripts._Core._EventSystem;
using UnityEngine;

namespace _Scripts.UI.RewardFeedback
{
    // 보상을 받은 위치에 글자를 띄워 달라는 요청. 게임 쪽은 이것만 부르고 팝업은 모른다.
    public readonly struct RewardTextData
    {
        public Vector3 Position { get; }
        public string Text { get; }
        // 스탯 감소처럼 손해인 변화. 팝업이 색을 다르게 표시한다.
        public bool IsLoss { get; }

        public RewardTextData(Vector3 position, string text, bool isLoss)
        {
            Position = position;
            Text = text;
            IsLoss = isLoss;
        }
    }

    public class RewardTextEvent : TemplateEvent<RewardTextEvent, RewardTextData>
    {
    }

    public static class RewardTextEvents
    {
        private static readonly RewardTextEvent RewardText = new();

        public static void Show(Vector3 position, string text, bool isLoss = false)
            => EventBus<RewardTextEvent>.Raise(RewardText.Init(new RewardTextData(position, text, isLoss)));
    }
}
