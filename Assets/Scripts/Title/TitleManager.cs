using UnityEngine;

/// <summary>
/// 타이틀 씬의 메인 관리자.
/// 씬 시작 시 Continue 버튼의 활성/비활성 상태를 결정한다.
/// 빈 GameObject에 부착하여 사용한다.
/// </summary>
public class TitleManager : MonoBehaviour
{
    [Header("버튼 참조")]
    [SerializeField] private TitleButtonController continueButton;
    [SerializeField] private TitleButtonController newGameButton;
    [SerializeField] private TitleButtonController exitButton;

    private void Start()
    {
        InitializeButtons();
    }

    /// <summary>
    /// 버튼들의 초기 상태를 설정한다.
    /// Continue 버튼은 세이브 파일 존재 여부에 따라 활성/비활성 결정.
    /// </summary>
    private void InitializeButtons()
    {
        bool hasSaveData = SaveDataManager.SaveFileExists();

        continueButton.SetInteractable(hasSaveData);
        newGameButton.SetInteractable(true);
        exitButton.SetInteractable(true);

        Debug.Log($"[TitleManager] 타이틀 초기화 완료. 세이브 파일 존재: {hasSaveData}");
    }
}
