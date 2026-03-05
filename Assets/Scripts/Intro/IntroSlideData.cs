using UnityEngine;

/// <summary>
/// 단일 슬라이드의 데이터.
/// </summary>
[System.Serializable]
public class SlideEntry
{
    [Tooltip("슬라이드에 표시할 이미지 (비어있으면 검정화면)")]
    public Sprite image;

    [Tooltip("슬라이드 중앙에 표시할 대사 텍스트")]
    [TextArea(2, 5)]
    public string dialogueText;

    [Tooltip("이 슬라이드가 표시되는 시간 (초). 이 시간이 지나면 자동으로 다음 슬라이드로 넘어감")]
    public float displayDuration = 3f;
}

/// <summary>
/// 인트로 슬라이드쇼의 전체 데이터를 담는 ScriptableObject.
/// </summary>
[CreateAssetMenu(fileName = "IntroSlideData", menuName = "Forge/Intro Slide Data")]
public class IntroSlideData : ScriptableObject
{
    [Header("슬라이드 목록")]
    public SlideEntry[] slides;

    [Header("전환 설정")]
    [Tooltip("페이드 인/아웃 시간 (초)")]
    public float fadeDuration = 0.5f;

    [Header("씬 전환")]
    [Tooltip("인트로 완료 후 전환할 씬 이름")]
    public string nextSceneName = "gameplay_scene";
}
