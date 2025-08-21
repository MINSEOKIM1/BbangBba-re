using System;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using Random = Unity.Mathematics.Random;

public class DOTweenPrac : MonoBehaviour
{
    public static DOTweenPrac Instance;
    
    public RectTransform rectTarget;
    public TMP_Text startGuide;
    public CanvasGroup canvasGroup;
    public CanvasGroup gameoverCanvas;

    public TMP_Text timeText;
    public TMP_Text scoreText;
    public TMP_Text stageText;

    public Transform cameraTransform;

    private bool _ready;
    private bool _isStarted;
    private bool _isGameOver;
    
    public bool IsGameOver => _isGameOver;

    public GameObject[] spawns;
    public int[] buffs;

    public int score = 0;
    public int maxScore = 0;

    public int stage;
    public float timeElapsed;

    public float spawnRate;
    public float spawnTimer;
    public float buffTimer;

    public Vector3 spawnPos;

    private Cream cream;
    public Handle handle;

    private void Awake()
    {
        DOTween.Init();
        
        Time.timeScale = 1;
        
        Instance = this;
    }

    private void Start()
    {
        Debug.Log("HERE");
        
        rectTarget
            .DOAnchorPos(new Vector2(0, 200), 2f)
            .SetEase(Ease.OutBounce)
            .OnComplete(() =>
            {
                startGuide
                    .DOFade(1f, 1f)
                    .OnComplete(() => _ready = true);
                rectTarget.DOScale(Vector3.one * 1.2f, 0.4f)
                    .SetLoops(-1, LoopType.Yoyo); 
                
                InputSystem.onAnyButtonPress
                    .CallOnce(
                        _ => StartGame()
                    );
            });
    }

    private void Update()
    {
        if (_isStarted)
        {
            timeElapsed += Time.deltaTime;
            buffTimer += Time.deltaTime;
            
            timeText.text = string.Format(
                "{0:00}:{1:00}",
                Mathf.FloorToInt(timeElapsed / 60),
                Mathf.FloorToInt(timeElapsed % 60));
            
            if (buffTimer >= 10)
            {
                stage++;
                OnStageChanged(stage);
                buffTimer = 0;
            }

            if (stage >= 3)
            {
                cream.BecomeJumpCream();
            }
        }
    }

    private void StartGame()
    {
        canvasGroup
            .DOFade(0f, 0.5f)
            .SetEase(Ease.OutBounce)
            .OnComplete(() =>
            {
                scoreText.GetComponent<RectTransform>().DOAnchorPos(new Vector2(-150f, -50f), 1f);
                timeText.GetComponent<RectTransform>().DOAnchorPos(new Vector2(150f, -50f), 1f)
                    .OnComplete(() =>
                    {
                        _ready = false;
                        _isStarted = true;
                        _isGameOver = false;

                        stage = 1;
                        timeElapsed = 0f;
                        score = 0;

                        spawnTimer = 5;
                        cream = Instantiate(spawns[0], spawnPos, Quaternion.identity).GetComponent<Cream>();
                        cream.GetComponent<Rigidbody2D>().AddTorque(100f);
                        
                        OnStageChanged(stage);
                    });
            });
    }

    private void OnStageChanged(int stageNum)
    {
        stageText.GetComponent<RectTransform>().anchoredPosition = Vector2.right * -1300f;
        stageText.text = "Stage " + stageNum;
        
        Sequence seq = DOTween.Sequence();
        
        seq.Append(
            stageText.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(0f, 0f), 1f)
                .SetEase(Ease.OutQuart)
            );

        seq.Append(
            stageText.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(1300f, 0f), 1f)
                .SetEase(Ease.InQuart)
        );
        
        cream.ScaleUp();

        if (stage == 2)
        {
            cream.Weird();
        }
        
        if (stage == 4)
        {
            handle.BecomeShakingHandle();
        }
    }

    public void GameOver(Vector3 gameOverPos)
    {
        Time.timeScale = 0f;

        maxScore = score;

        _isGameOver = true;

        cameraTransform.GetComponent<Camera>()
            .DOOrthoSize(2f, 1f)
            .SetEase(Ease.InBack)
            .SetUpdate(true);
        cameraTransform
            .DOMove(gameOverPos + Vector3.forward * -10f, 1f)
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                gameoverCanvas
                    .DOFade(255f, 1f)
                    .OnComplete(() =>
                    {
                        InputSystem.onAnyButtonPress
                            .CallOnce(
                                _ => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex)
                            );
                    })
                    .SetUpdate(true);
                timeText.GetComponent<RectTransform>()
                    .DOAnchorPos(new Vector2(1000f, -600f), 1f)
                    .SetEase(Ease.InExpo)
                    .SetUpdate(true);
                timeText
                    .DOColor(Color.white, 1f)
                    .SetUpdate(true);
            });
    }
}
