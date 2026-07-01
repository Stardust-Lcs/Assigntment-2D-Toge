using UnityEngine;
using UnityEngine.Playables;

public class CutsceneManager : MonoBehaviour
{
    private PlayableDirector playableDirector;
    [SerializeField] private PlayableAsset cutscene1;
    [SerializeField] private PlayableAsset cutscene2;

    void Start()
    {
        playableDirector = GetComponent<PlayableDirector>();

        playableDirector.stopped += OnCutsceneEnded;
    }


    public void PlayCutscene(int cutsceneFlag)
    {
        PlayableAsset selectedTimelline = null;

        if (cutsceneFlag == 1)
        {
            selectedTimelline = cutscene1;
        }
        else if (cutsceneFlag == 2)
        {
            selectedTimelline = cutscene2;
        }
        else
        {
            return;
        }

        if (selectedTimelline != null && playableDirector != null)
        {
            if (Global.Instance != null) Global.Instance.isTransitioning = true;

            playableDirector.playableAsset = selectedTimelline;
            playableDirector.Play();
        }
    }

    private void OnCutsceneEnded(PlayableDirector director)
    {
        if(Global.Instance != null)
        {
            Global.Instance.isTransitioning = false;
            Global.Instance.cutsceneFlag = 0;
        }
    }
}
