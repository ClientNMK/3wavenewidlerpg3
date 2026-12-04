using UnityEngine;
using UnityEngine.UI;

public class UISkillSlot : MonoBehaviour
{
    [SerializeField] CharacterBase character;
    [SerializeField] Image fill;

    int prevCount;

    private void Update()
    {
        int count = character.SkillCount;
        if (count < prevCount)
            UIEffect.Instance.Punch(transform, 0.25f);
        prevCount = count;

        // 가득 차면 다음 공격에 스킬을 쓴다.
        fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, (float)count / (Define.SkillInterval - 1), Time.deltaTime * 4);
    }
}
