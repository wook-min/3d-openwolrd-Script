using System.Collections.Generic;
using UnityEngine;

public class AnimationPreview : MonoBehaviour
{
    [Header("클립")]
    [SerializeField] List<AnimationClip> clipList;

    [Header("빈 스테이트")]
    [SerializeField] string stateName = "Test";
    [SerializeField] string clipName = "TestClip";

    Animator animator;
    AnimatorOverrideController overrideController;

    int index = 0;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = overrideController;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            PlayCurrent();

        if (Input.GetKeyDown(KeyCode.Q))
            Prev();

        if (Input.GetKeyDown(KeyCode.E))
            Next();
    }

    void PlayCurrent()
    {
        if (clipList.Count <= 0) return;

        overrideController[clipName] = clipList[index];
        animator.Play(stateName, 0, 0f);
    }

    void Next()
    {
        index = (index + 1) % clipList.Count;
        PlayCurrent();
    }

    void Prev()
    {
        index--;
        if (index < 0) index = 0;
        PlayCurrent();
    }


}
