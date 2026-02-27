using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using DG.Tweening.Core.Easing;

// 텍스트 튀는 연출을 도와주는 스크립트입니다.
public class TypewriterEffect : MonoBehaviour
{
    [Header("텍스트 관련")]
    [SerializeField] private TMP_Text text; // 출력할 텍스트
    [SerializeField] private RectTransform bounceTarget; // 튈 대상 (보통 텍스트의 rectTransform)

    [Header("타이핑 관련")]
    [SerializeField] private float charsPerSecond = 28f; // 초당 글자 수
    [SerializeField] private float punctuationPause = 0.25f; // 문장 끝에서 잠깐 멈추는 시간
    [SerializeField] private string punctuation = ".,!?…";

    [Header("바운스 FX")]
    [SerializeField] private float bounceScale = 1.06f; // 커지는 배율
    [SerializeField] private float bounceIn = 0.08f; // 커지는 시간
    [SerializeField] private float bounceOut = 0.08f; // 돌아오는 시간
    [SerializeField] private Ease easeIn = Ease.OutBack;
    [SerializeField] private Ease easeOut = Ease.InOutQuad;

    [Header("등장 FX (옵션)")]
    [SerializeField] private CanvasGroup rootCanvasGroup; // 등장 페이드 주고 싶으면 넣기
    [SerializeField] private float appearFade = 0.15f;

    [Header("가상 트윈 구현용 변수들")]
    [SerializeField] private float yOffset = 8f;
    [SerializeField] private float animDuration = 0.15f;
    [SerializeField] private Ease easeType = Ease.OutCubic;

    private Coroutine typingCo;
    private Sequence appearSeq;
    private bool isTyping;
    public bool IsTyping => isTyping;
    private bool requestSkip; // 스킵 요청 플래그
    public bool RequestSkip { get { return requestSkip; } }

    private void Awake()
    {
        if (!bounceTarget) bounceTarget = text ? text.rectTransform : transform as RectTransform;
        DOTween.Init(false, true, LogBehaviour.ErrorsOnly);

        rootCanvasGroup.alpha = 0f;
    }

    /// <summary>
    /// 타이핑 시작. 기존 타이핑 중이면 중단 후 재시작
    /// </summary>
    public void StartTyping(string fullText, float? cpsOverride = null)
    {
        StopTyping();

        if (rootCanvasGroup)
        {
            rootCanvasGroup.alpha = 0f;
            appearSeq = DOTween.Sequence()
                .Append(rootCanvasGroup.DOFade(1f, appearFade))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        text.text = fullText;
        text.maxVisibleCharacters = 0;
        isTyping = true;
        requestSkip = false;

        float cps = cpsOverride.HasValue ? cpsOverride.Value : charsPerSecond;
        typingCo = StartCoroutine(CoType(fullText, cps));
    }

    /// <summary>
    /// 현재 라인을 전부 즉시 출력(스킵)
    /// </summary>
    public void Skip()
    {
        if (isTyping)
            requestSkip = true;
    }

    /// <summary>
    /// 안전 정지
    /// </summary>
    public void StopTyping()
    {
        if (typingCo != null)
        {
            StopCoroutine(typingCo);
            typingCo = null;
        }
        isTyping = false;
        requestSkip = false;

        if (appearSeq != null && appearSeq.IsActive())
            appearSeq.Kill();

        if (bounceTarget)
            bounceTarget.DOKill();

        if (text) text.DOKill();
    }

    #region DOTween 이용 타이핑
    private IEnumerator CoType(string fullText, float cps)
    {
        float perCharDelay = 1f / Mathf.Max(1f, cps);
        int total = fullText.Length;
        text.text = fullText;
        text.maxVisibleCharacters = 0;
        isTyping = true;

        text.ForceMeshUpdate();
        var textInfo = text.textInfo;

        // 글자 등장 위치 조정 (현재는 위쪽으로)
        text.rectTransform.anchoredPosition = new Vector2(0, 6f);

        // 위치 트윈
        text.rectTransform.DOAnchorPosY(0f, 0.2f)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true)
            .SetLink(gameObject);

        for (int i = 0; i < total; i++)
        {
            if (requestSkip)
            {
                text.maxVisibleCharacters = total;
                break;
            }

            text.maxVisibleCharacters = i + 1;
            text.ForceMeshUpdate();

            var info = textInfo.characterInfo[i];
            if (info.isVisible)
            {
                int matIndex = info.materialReferenceIndex;
                int vertIndex = info.vertexIndex;
                var verts = textInfo.meshInfo[matIndex].vertices;

                Vector3[] original = new Vector3[4];
                for (int j = 0; j < 4; j++)
                {
                    original[j] = verts[vertIndex + j];
                    verts[vertIndex + j] += new Vector3(0, yOffset, 0);
                }
                text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);

                // DOTween 가상 트윈으로 부드럽게 내려오기
                DOVirtual.Float(0, 1, animDuration, t =>
                {
                    float eased = DOVirtual.EasedValue(0f, 1f, t, easeType);
                    for (int j = 0; j < 4; j++)
                        verts[vertIndex + j] = Vector3.Lerp(original[j] + new
                            Vector3(0, yOffset, 0), original[j], eased);

                    text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);

                })
                .SetEase(easeType)
                .SetUpdate(true)
                .SetLink(gameObject);

            }

            char c = fullText[i];
            float delay = perCharDelay;
            if (punctuation.IndexOf(c) >= 0)
                delay += punctuationPause;

            float t = 0f;
            while (t < delay)
            {
                if (requestSkip) break;
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        isTyping = false;
        requestSkip = false;
        typingCo = null;
    }
    #endregion

    #region 단순 텍스트 조작
    private IEnumerator CoType(string fullText, float cps, bool easyText)
    {
        // 글자당 시간
        float perCharDelay = 1f / Mathf.Max(1f, cps);
        int total = fullText.Length;
        text.text = fullText;
        text.maxVisibleCharacters = 0;
        isTyping = true;

        // 텍스트 갱신되면 인덱스가 무효화 되므로 재취득
        text.ForceMeshUpdate();
        var textInfo = text.textInfo;

        for (int i = 0; i < total; i++)
        {
            if (requestSkip)
            {
                text.maxVisibleCharacters = total;
                break;
            }

            text.maxVisibleCharacters = i + 1;
            text.ForceMeshUpdate();

            // 공백이 아닌 텍스트만 적용
            var Info = textInfo.characterInfo[i];
            if (Info.isVisible)
            {
                int matIndex = Info.materialReferenceIndex;
                int vertIndex = Info.vertexIndex;

                Color32[] vertexColors = textInfo.meshInfo[matIndex].colors32;

                // 글자 페이드 인 0 > 255
                float dur = 0.15f; // 150ms
                float tFade = 0f;
                while (tFade < dur)
                {
                    float k = Mathf.Clamp01(tFade / dur);
                    byte a = (byte)Mathf.RoundToInt(Mathf.Lerp(0, 255, k));
                    vertexColors[vertIndex + 0].a = (byte)a;
                    vertexColors[vertIndex + 1].a = (byte)a;
                    vertexColors[vertIndex + 2].a = (byte)a;
                    vertexColors[vertIndex + 3].a = (byte)a;
                    text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
                    tFade += Time.unscaledDeltaTime;
                    yield return null;
                }
            }

            char c = fullText[i];
            float delay = perCharDelay;
            if (punctuation.IndexOf(c) >= 0)
                delay += punctuationPause;

            float t = 0f;
            while (t < delay)
            {
                if (requestSkip) break;
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        isTyping = false;
        requestSkip = false;
        typingCo = null;
    }

    #endregion
    /// <summary>
    /// 텍스트 통통 튀기기(커졌다가 원상복구)
    /// </summary>
    private void PlayBounce(RectTransform target, float scale, float inDur, float outDur, 
        Ease inEase, Ease outEase)
    {
        if (!target) return;

        // 기존 트윈 정리
        target.DOKill();

        Vector3 baseScale = target.localScale;
        Sequence BSeq = DOTween.Sequence().SetLink(target.gameObject);
        BSeq.Append(target.DOScale(baseScale * scale, inDur)).SetEase(inEase)
            .Append(target.DOScale(baseScale, outDur).SetEase(outEase))
            .SetUpdate(true);
    }
}
