using System.Collections.Generic;
using _Scripts.Agent.Players.QuestSystem.QuestBinder;
using _Scripts.DevLib.ModuleSystem;

namespace _Scripts.Agent.Players.QuestSystem
{
    public class QuestModule : Module, IQuestModule, IAfterInitModule
    {
        private Dictionary<QuestKey, List<Quest>> _questDict;
        private AbstractQuestUpdateModule[] _updateModules = System.Array.Empty<AbstractQuestUpdateModule>();

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _questDict = new();

        }

        public void AfterInit()
        {
            _updateModules = GetComponentsInChildren<AbstractQuestUpdateModule>();

            foreach (AbstractQuestUpdateModule questModule in _updateModules)
            {
                questModule.Init(_owner);
            }
        }

        public Quest AddQuest(QuestSo questSo)
        {
            QuestKey key = questSo.QuestKey;
            if (!_questDict.TryGetValue(key, out List<Quest> questList))
            {
                questList = new List<Quest>();
                _questDict.Add(questSo.QuestKey, questList);
            }
            
            Quest quest = new Quest(questSo);
            questList.Add(quest);

            return quest;
        }
        
        public void AddQuestAmount(QuestKey key, float amount)
        {
            if (_questDict.TryGetValue(key, out List<Quest> questList))
            {
                foreach (Quest quest in questList)
                {
                    quest.AddAmount(amount);
                }
            }
        }

        public void SetQuestAmount(QuestKey key, float amount)
        {
            if (_questDict.TryGetValue(key, out List<Quest> questList))
            {
                foreach (Quest quest in questList)
                {
                    quest.SetAmount(amount);
                }
            }
        }

        public void ClearQuests()
        {
            _questDict.Clear();

            foreach (AbstractQuestUpdateModule updateModule in _updateModules)
            {
                if (updateModule != null)
                    updateModule.ResetProgress();
            }
        }
    }
}