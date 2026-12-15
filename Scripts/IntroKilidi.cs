using UnityEngine;
using UnityEngine.Playables;

public class IntroKilidi : MonoBehaviour
{
    public PlayableDirector timeline;
    public MonoBehaviour[] kapatilacaklar;

    void Awake()
    {
        foreach (var b in kapatilacaklar)
            if (b != null) b.enabled = false;
    }

    void OnEnable()
    {
        if (timeline != null) timeline.stopped += Ac;
    }

    void OnDisable()
    {
        if (timeline != null) timeline.stopped -= Ac;
    }

    void Ac(PlayableDirector d)
    {
        foreach (var b in kapatilacaklar)
            if (b != null) b.enabled = true;
    }
}