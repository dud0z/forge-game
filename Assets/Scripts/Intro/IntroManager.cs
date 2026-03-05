using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

/// <summary>
/// 인트로 씬의 슬라이드쇼를 제어하는 메인 매니저.
/// </summary>
public class IntroManager : MonoBehaviour
{
    [Header("데이터")]
    [SerializeField] private IntroSlideData slideData;

    [Header("UI 참조")]
    [SerializeField] private Image slideImage;
    [SerializeField] private CanvasGroup slideCanvasGroup;
    [SerializeField] private TextMeshProUGUI dialogueText;

    private int currentSlideIndex = 0;
    private bool isTransitioning = false;
    private float slideTimer = 0f;
    private bool waitingForAdvance = false;

    private void Start()
    {
        slideCanvasGroup.alpha = 0f;
        dialogueText.text = "";
        ShowSlide(0);
    }

    private void Update()
    {
        if (isTransitioning)
            return;

        if (waitingForAdvance)
        {
            // 자동 진행 타이머
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
            {
                AdvanceToNextSlide();
                return;
            }

            // 클릭/키보드로 즉시 넘기기
            if (IsAdvanceInputDetected())
            {
                AdvanceToNextSlide();
            }
        }
    }

    private bool IsAdvanceInputDetected()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            return true;
        return false;
    }

    private void ShowSlide(int index)
    {
        currentSlideIndex = index;
        StartCoroutine(TransitionToSlide(index));
    }

    private IEnumerator TransitionToSlide(int index)
    {
        isTransitioning = true;
        waitingForAdvance = false;
        dialogueText.text = "";

        // 페이드 아웃 (첫 슬라이드가 아닌 경우)
        if (slideCanvasGroup.alpha > 0f)
        {
            yield return StartCoroutine(Fade(slideCanvasGroup, 1f, 0f, slideData.fadeDuration));
        }

        // 슬라이드 이미지 설정
        SlideEntry entry = slideData.slides[index];
        if (entry.image != null)
        {
            slideImage.sprite = entry.image;
            slideImage.color = Color.white;
        }
        else
        {
            slideImage.sprite = null;
            slideImage.color = Color.clear;
        }

        // 페이드 인
        yield return StartCoroutine(Fade(slideCanvasGroup, 0f, 1f, slideData.fadeDuration));

        // 대사 텍스트 즉시 표시
        if (!string.IsNullOrEmpty(entry.dialogueText))
        {
            dialogueText.text = entry.dialogueText;
        }

        isTransitioning = false;

        // 자동 진행 타이머 시작
        slideTimer = entry.displayDuration;
        waitingForAdvance = true;
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float elapsed = 0f;
        group.alpha = from;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        group.alpha = to;
    }

    private void AdvanceToNextSlide()
    {
        waitingForAdvance = false;
        int nextIndex = currentSlideIndex + 1;
        if (nextIndex < slideData.slides.Length)
        {
            ShowSlide(nextIndex);
        }
        else
        {
            StartCoroutine(TransitionToNextScene());
        }
    }

    private IEnumerator TransitionToNextScene()
    {
        isTransitioning = true;
        yield return StartCoroutine(Fade(slideCanvasGroup, 1f, 0f, slideData.fadeDuration));
        SceneManager.LoadScene(slideData.nextSceneName);
    }
}
