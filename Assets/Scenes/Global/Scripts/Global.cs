using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class Global : MonoBehaviour
{
    [SerializeField] private CombatData combatData;
    [SerializeField] private Transform overWorldScene;
    [SerializeField] private Transform battleScene;
    [SerializeField] private GlobalCanvas globalCanvas;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private CutsceneManager cutsceneManager;


    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform battleCameraPosition;
    [SerializeField] private Transform playerPosition;

    public static Global Instance { get; private set; }
    public bool isTransitioning { get; set; } = false;
    public bool isPlaying { get; private set; } = false;

    public int cutsceneFlag { get; set; } = 0;
    

    private CameraFollow2D cameraFollowScript;
    
    void Start()
    {
        Instance = this;
        cameraFollowScript = mainCamera.GetComponent<CameraFollow2D>();
        //TriggerCutscene();
    }

    public IEnumerator ChangeSceneBattle()
    {
        isTransitioning = true;
        if (cameraFollowScript != null) cameraFollowScript.enabled = false;
       
        yield return StartCoroutine(globalCanvas.FadeOut(1.5f));

        overWorldScene.gameObject.SetActive(false);

        battleScene.gameObject.SetActive(true);

        Vector3 targetPosition = battleCameraPosition.position;

        targetPosition.z = -10f;
        mainCamera.transform.position = targetPosition;
      
        mainCamera.orthographicSize = 5;

        battleManager.InstantiateBattle();

        yield return new WaitForSeconds(0.3f);

        yield return StartCoroutine(globalCanvas.FadeIn(0.5f));
        isTransitioning = false;

    }
    public IEnumerator ChangeSceneOverworld()
    {
        yield return StartCoroutine(globalCanvas.FadeOut(1.5f));
        ResetBattleScene();

        battleScene.gameObject.SetActive(false);
        overWorldScene.gameObject.SetActive(true);

        Vector3 targetPosition = playerPosition.position;
        targetPosition.z = -10f;
        mainCamera.transform.position = targetPosition;

        mainCamera.orthographicSize = 10;

        if (cameraFollowScript != null) cameraFollowScript.enabled = true;

        yield return new WaitForSeconds(0.3f);

        yield return StartCoroutine(globalCanvas.FadeIn(0.5f));
        TriggerCutscene();
    }

    public void ResetBattleScene()
    {
        combatData.SaveActivePlayer();
        foreach (ActiveEntities entities in combatData.activeEntities)
        {
            Destroy(entities.realObject);
        }

       combatData.activeEntities.Clear();
    }

    public void TriggerCutscene()
    {   
       cutsceneManager.PlayCutscene(cutsceneFlag);
        
    }

    //public void MoveCamera(Transform other)
    //{
      //  mainCamera.transform.position = other.position;
    //}
}
