using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class QuestDetail : MonoBehaviour
{
    [Header("패널 관련")]
    [SerializeField] private QuestPanel panel;
    [SerializeField] private QuestSpriteTable table; // 스프라이트 가져오는 스크립트

    [Header("퀘스트 리스트")]
    [SerializeField] private QuestList questList;

    private QuestElement currentElement;

    private IEnumerator Start()
    {
        yield return AddAllEvent();
    }

    private void OnEnable()
    {
        questList.OnQuestInputed += RefreshEvent;
    }

    // 초기에 로드된 퀘스트 리스트의 버튼 이벤트 구독
    private IEnumerator AddAllEvent()
    {
        yield return new WaitUntil(() => questList.IsInit);
        foreach (var data in questList.QuestDict)
        {
            data.Value.AddAction(() => ChangeImage(data.Value));
        }
    }

    // 버튼의 이벤트가 바뀌는 시점 : 리스트에 add할때(새롭게 Queue에서 꺼내서 혹은 생성해서
    // 딕셔너리에 넣을 때)

    private void RefreshEvent(int questId)
    {
        var element = questList.QuestDict[questId];

        element.RemoveAction();
        element.AddAction(() => ChangeImage(element));
        element.AddAction(async () => await OpenPanel(questId));
    }

    // 버튼 눌렀을 때 현재 선택된 탭을 표시
    private void ChangeImage(QuestElement element)
    {
        if (currentElement == element || currentElement == null) return;

        currentElement.SetFilledImage(false);
        element.SetFilledImage(true);

        currentElement = element;
    }

    // 버튼 눌렀을 때 패널 오픈
    private async Task OpenPanel(int questId)
    {
        var data = QuestManager.Instance.QuestTable[questId];
        var currentLang = SettingsManager.Instance.CurrentSettings.language;

        panel.SetTitle(data.title.GetText(currentLang));
        panel.SetDesText(data.description.GetText(currentLang));

        Sprite sprite = await table.LoadSpriteAsync(questId);

        panel.SetDesImage(sprite);
    }
}
