using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    private enum Stage{Safe, Warning, Danger }
    private Stage currentStage = Stage.Safe;

    [SerializeField] private Global global;
    [Header("Timer")]
    [SerializeField] private float timeToTrigger = 5.0f;
    [SerializeField] private float timeToWarning = 3.0f;

    [Header("Sprites")]
    [SerializeField] private Sprite safeSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Sprite dangerSprite;

    private float playerInsideTimer = 0.0f;
    private bool isPlayerInside = false;
    private SpriteRenderer spriteRenderer;
    private bool hasTriggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Global.Instance != null && Global.Instance.isTransitioning)
        {
            return;
        }

        if (hasTriggered == false)
        {
            if (isPlayerInside)
            {
                if (playerInsideTimer < timeToTrigger)
                {
                    playerInsideTimer += Time.deltaTime;
                    CheckSpriteStages(playerInsideTimer);
                    //Debug.Log(playerInsideTimer);
                }

                if (playerInsideTimer >= timeToTrigger)
                {
                    TriggerBattleScene();
                }
            }
            else
            {
                if (playerInsideTimer >= 0.0f)
                {
                    playerInsideTimer -= Time.deltaTime;
                    CheckSpriteStages(playerInsideTimer);
                    //Debug.Log(playerInsideTimer);
                }
            }
        }
    }
    
    private void CheckSpriteStages(float currentTimer)
    {
        if (currentTimer >= timeToTrigger && currentStage != Stage.Danger)
        {
            currentStage = Stage.Danger;
            spriteRenderer.sprite = dangerSprite;
        }
        else if (currentTimer >= timeToWarning && currentTimer < timeToTrigger && currentStage != Stage.Warning)
        {
            currentStage = Stage.Warning;
            spriteRenderer.sprite = warningSprite;
        }
        else if(currentTimer <= timeToWarning && currentStage != Stage.Safe)
        {
            currentStage = Stage.Safe;
            spriteRenderer.sprite = safeSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            Debug.Log("Player Exist");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            Debug.Log("Player Left");
        }
    }

    private void TriggerBattleScene()
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.battleTriggerSound, 0.3f);
        playerInsideTimer = 0.0f;
        global.StartCoroutine(global.ChangeSceneBattle());
        //spriteRenderer.sprite = safeSprite; 
        hasTriggered = true;
        Global.Instance.cutsceneFlag = 2;
        Debug.Log("Battle Triggered!!");
    }
}
