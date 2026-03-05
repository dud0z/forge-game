using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 타이틀 화면의 개별 버튼을 제어하는 컴포넌트.
/// 각 버튼 GameObject에 부착한다.
/// </summary>
public class TitleButtonController : MonoBehaviour
{
    public enum ButtonType
    {
        Continue,
        NewGame,
        Exit
    }

    [Header("버튼 설정")]
    [SerializeField] private ButtonType buttonType;

    [Header("컴포넌트 참조")]
    [SerializeField] private Button button;
    [SerializeField] private Image buttonImage;

    [Header("비활성화 시 색상")]
    [SerializeField] private Color disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private Color normalColor = Color.white;

    public ButtonType Type => buttonType;

    /// <summary>
    /// 버튼을 활성/비활성 상태로 설정한다.
    /// 비활성 시 회색으로 표시되고 클릭 불가.
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
        buttonImage.color = interactable ? normalColor : disabledColor;
    }

    /// <summary>
    /// Continue 버튼 클릭 시 호출.
    /// </summary>
    public void OnContinueClicked()
    {
        Debug.Log("[TitleButtonController] Continue 버튼 클릭 - 세이브 로드 후 게임 재개 (미구현)");
        // TODO: SaveDataManager.LoadGame();
        // TODO: SceneManager.LoadScene("gameplay_scene");
    }

    /// <summary>
    /// New Game 버튼 클릭 시 호출.
    /// </summary>
    public void OnNewGameClicked()
    {
        Debug.Log("[TitleButtonController] New Game 버튼 클릭 - 인트로 씬으로 전환");
        SceneManager.LoadScene("Intro_scene");
    }

    /// <summary>
    /// Exit 버튼 클릭 시 호출. 애플리케이션을 종료한다.
    /// </summary>
    public void OnExitClicked()
    {
        Debug.Log("[TitleButtonController] Exit 버튼 클릭 - 게임 종료");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
