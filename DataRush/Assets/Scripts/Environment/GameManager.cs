using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int CurrentScore { get; set; } = 0;
    [Header("Player Settings")]
    public Material playerMaterial; // Reference to the player's material
    public Color playerColor;
    public bool canGetHit = true;
    public bool isEndless = false;
    [Header("UI Connections")]
    public TextMeshProUGUI scoreText; // Reference to the UI Text component
    public GameObject gameOverPanel; // Reference to the Game Over UI panel
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI blipCoinTotal;
    public TextMeshProUGUI loseFinalScoreText; // Reference to final score text on game over screen
    public TextMeshProUGUI loseHighScoreText;
    public TextMeshProUGUI loseBlipCoinTotal;
    public GameObject newBestText; // This text only gets shown if the player achieves a new high score
    public GameObject EndingScreen;
    [Tooltip("Name of location where high score for this level is stored. Make sure it is unique or else!!!")]
    public string highScoreName;
    public bool Playerhurt = false;
    public bool PlayerDead = false;

    [SerializeField] private float regenDelay = 5f; // Delay before health regeneration starts

    [Header("Powerup Settings")]
    private int scoreMultiplier = 1;
    private bool multPowerupActive = false;
    private float multPowerupDuration = 0f;
    [SerializeField, Range(0.5f, 30f)] public float baseMultPowerupDuration = 15f;
    public GameObject Shield; //reference to vfx
    public GameObject shieldAura;
    public GameObject goldAura;

    private bool invulnPowerupActive = false;
    private float invulnPowerupDuration = 0f;
    private bool endScreenActive = false;
    [SerializeField, Range(0.5f, 30f)] public float baseInvulnPowerupDuration = 10f;

    private bool blasterPowerupActive = false;
    private float blasterPowerupDuration = 0f;
    [SerializeField, Range(0.5f, 30f)] public float baseBlasterPowerupDuration = 12f;
    private PlayerBlaster blaster;

    [Header("Powerup UI Connections")]
    [SerializeField] public GameObject[] durationBars; // 0 = Mult, 1 = Blaster, 2 = Invuln
    [SerializeField] public Image[] durationBarFills;
    public Sprite[] Firewalls;

    [Header("Misc")]
    public int blipCoinCount;

    private void Start()
    {
        shieldAura = GameObject.FindGameObjectWithTag("Shielded");
        goldAura = GameObject.FindGameObjectWithTag("Gold");
    }

    private void Awake()
    {
        // 2. Enforce the single-instance constraint
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Enforce only one instance exists
            return;
        }
        playerMaterial.color = playerColor; // Set the player's material color to the specified color
        Instance = this;
        UpdateUI();

        blaster = Component.FindAnyObjectByType<PlayerBlaster>(); // Get the playerblaster in the scene
        
        EndingScreen.SetActive(false);
    }

    private void Update()
    {
        if (PlayerDead && !endScreenActive)
        {
            Time.timeScale = 0; // Pause the game
            InitializeLoseScreen(); // Set up Game Over UI
            if (!isEndless)
            {
                gameOverPanel.SetActive(true); // Show the Game Over UI panel
            }
            SoundManager.Instance.PlaySound("GameOver", .15f);
            endScreenActive = true;
        }
        if (multPowerupActive) // mult powerup timer
        {
            multPowerupDuration -= Time.deltaTime;
            durationBarFills[0].fillAmount = multPowerupDuration / baseMultPowerupDuration;
            if (multPowerupDuration <= 0)
            {
                multPowerupActive = false;
                scoreMultiplier = 1;
                durationBars[0].SetActive(false);
                goldAura.GetComponent<SkinnedMeshRenderer>().enabled = false;
            }
        }
        if (invulnPowerupActive) // invulnerability powerup timer
        {
            invulnPowerupDuration -= Time.deltaTime;
            durationBarFills[2].fillAmount = invulnPowerupDuration / baseInvulnPowerupDuration;
            if (invulnPowerupDuration <= 0)
            {
                invulnPowerupActive = false;
                canGetHit = true;
                durationBars[2].SetActive(false);
                Shield.gameObject.SetActive(false);
                shieldAura.GetComponent<SkinnedMeshRenderer>().enabled = false;
            }
        }
        if (blasterPowerupActive) // blaster powerup timer
        {
            blasterPowerupDuration -= Time.deltaTime;
            durationBarFills[1].fillAmount = blasterPowerupDuration / baseBlasterPowerupDuration;
            if (blasterPowerupDuration <= 0)
            {
                blasterPowerupActive = false;
                if (blaster != null)
                {
                    blaster.DeactivateBlaster();
                }
                durationBars[1].SetActive(false);
            }
        }
    }

    public void AddScore(int points)
    {
        int modifiedScore = points * scoreMultiplier;
        if (modifiedScore >= 1)
            TextSpawner.Instance.spawnText("+" + modifiedScore, Color.green);
        else if (modifiedScore < 0)
        {
            modifiedScore = points; // Don't want the score multiplier to affect negative points, that's a bit harsh
            TextSpawner.Instance.spawnText(modifiedScore.ToString(), Color.red);
        }

        CurrentScore += modifiedScore;
        UpdateUI();
    }

    public void UpdateUI() // Removed this from update to prevent needlessly calling it every frame, instead only called when values are changed.
    {
        scoreText.text = CurrentScore.ToString();

    }

    public void ReduceHealth(int damage)
    {
        if (canGetHit && Playerhurt == false)
        {
            SoundManager.Instance.PlaySound("CharacterDamage", 1f);
            Playerhurt = true;
            UpdateUI();
            canGetHit = false;
            playerMaterial.color = Color.red; // Change the player's material color to red
            StartCoroutine(HealCoroutine());
            Invoke("ResetCanGetHit", 1f); // Adjust the delay as needed

        }
        else if (canGetHit && Playerhurt == true)
        {
            PlayerDead = true;
        }
    }
    private IEnumerator HealCoroutine()
    {
        Image damageAura = GameObject.FindGameObjectWithTag("DamageAura").GetComponent<Image>();
        damageAura.enabled = true; // Enable the damage aura
        damageAura.sprite = Firewalls[0];
        yield return new WaitForSeconds(regenDelay/3); // Wait for 1/3 of the regenDelay
        damageAura.sprite = Firewalls[1];
        yield return new WaitForSeconds(regenDelay/3); // Wait for 1/3 of the regenDelay
        damageAura.sprite = Firewalls[2];
        yield return new WaitForSeconds(regenDelay/3); // Wait for 1/3 of the regenDelay
        damageAura.enabled = false; // Disable the damage aura
        Playerhurt = false; // Reset the Playerhurt flag
    }
    private void ResetCanGetHit()
    {
        canGetHit = true;
        playerMaterial.color = playerColor; // Reset the player's material color to the specified color
    }
    // Call when a multiplier powerup is picked up
    public void MultiplierPowerup()
    {
        goldAura.GetComponent<SkinnedMeshRenderer>().enabled = true; 
        scoreMultiplier *= 2; // 2x Mult powerups can stack
        multPowerupDuration = baseMultPowerupDuration;
        multPowerupActive = true;
        durationBarFills[0].fillAmount = multPowerupDuration;
        durationBars[0].SetActive(true);
    }
    // Call when Invulnerability powerup is picked up (or maybe a debug function if needed for testing)
    public void InvulnerabilityPowerup()
    {
        canGetHit = false;
        invulnPowerupDuration = baseInvulnPowerupDuration;
        invulnPowerupActive = true;
        durationBarFills[2].fillAmount = invulnPowerupDuration;
        durationBars[2].SetActive(true);
        Shield.gameObject.SetActive(true);
        shieldAura.GetComponent<SkinnedMeshRenderer>().enabled = true;
    }
    // Call when player pickes up Blaster powerup
    public void BlasterPowerup()
    {
        blasterPowerupActive = true;
        blasterPowerupDuration = baseBlasterPowerupDuration;

        if (blaster != null)
        {
            blaster.ActivateBlaster();
        }
        durationBarFills[2].fillAmount = blasterPowerupDuration;
        durationBars[1].SetActive(true);
    }
    public void pauseTrash() // used to pause the powerups when the player is tricking so they don't just get wasted mid jump
    {
        if (GameObject.FindGameObjectWithTag("trash") != null)
        {
            GameObject.FindGameObjectWithTag("trash").GetComponent<NavMeshAgent>().speed = 0;
        }
    }
    public void unpauseTrash()
    {
        if (GameObject.FindGameObjectWithTag("trash") != null)
        {
            GameObject.FindGameObjectWithTag("trash").GetComponent<NavMeshAgent>().speed = 10;
        }
    }
    public void PauseBlaster() // used to pause this powerup, mostly for the ramps so you don't just shoot wildly mid jump
    {
        if (blasterPowerupActive && blaster != null && durationBars[1] != null)
        {
            blaster.DeactivateBlaster();
            blasterPowerupActive = false;
            durationBars[1].SetActive(false);
        }
    }

    public void UnpauseBlaster() // unpauses the blaster if any duration was remaining on the powerup
    {
        if (blasterPowerupDuration > 0 && blaster != null)
        {
            blaster.ActivateBlaster();
            blasterPowerupActive = true;
            durationBars[1].SetActive(true);
        }
    }

    public void PauseInvuln()
    {
        invulnPowerupActive = false;
        if (durationBars[2] != null)
        {
            durationBars[2].SetActive(false);
        }
    }

    public void UnpauseInvuln()
    {
        if (invulnPowerupDuration > 0 && durationBars[2] != null)
        {
            invulnPowerupActive = true;
            durationBars[2].SetActive(true);
        }
    }

    public bool IsInvulnerable()
    {
        return invulnPowerupActive;
    }

    public void InitializeWinScreen()
    {
        if (EndingScreen.activeSelf) // Don't repeat this if the end screen is already active!
        {
            return;
        }

        int highScoreValue = 0;
        finalScoreText.text = " " + CurrentScore.ToString();
        blipCoinTotal.text = " " + blipCoinCount.ToString();
        if (PlayerPrefs.HasKey(highScoreName)) // Check if a high score has already been set for this level
        {
            highScoreValue = PlayerPrefs.GetInt(highScoreName);
        }

        if (CurrentScore > highScoreValue)
        {
            newBestText.SetActive(true);
            highScoreText.text = " " + CurrentScore.ToString();
            PlayerPrefs.SetInt(highScoreName, CurrentScore); // Store new high score
        }
        else
        {
            newBestText.SetActive(false);
            highScoreText.text = " " + highScoreValue.ToString();
        }
        EndingScreen.SetActive(true);
        endScreenActive = true;
    }

    public void InitializeLoseScreen()
    {
        if (gameOverPanel.activeSelf || EndingScreen.activeSelf) //don't repeat
        {
            return;
        }

        if (isEndless) // if playing endless mode, getting a game over will still count your high score.
        {
            int highScoreValue = 0;
            finalScoreText.text = " " + CurrentScore.ToString();
            blipCoinTotal.text = " " + blipCoinCount.ToString();
            if (PlayerPrefs.HasKey(highScoreName)) // Check if a high score has already been set for this level
            {
                highScoreValue = PlayerPrefs.GetInt(highScoreName);
            }

            if (CurrentScore > highScoreValue)
            {
                newBestText.SetActive(true);
                highScoreText.text = " " + CurrentScore.ToString();
                PlayerPrefs.SetInt(highScoreName, CurrentScore); // Store new high score
            }
            else
            {
                newBestText.SetActive(false);
                highScoreText.text = " " + highScoreValue.ToString();
            }
            gameOverPanel.SetActive(false);
            EndingScreen.SetActive(true);
        }
        else
        {
            loseFinalScoreText.text = " " + CurrentScore.ToString();
            loseBlipCoinTotal.text = " " + blipCoinCount.ToString();
            if (PlayerPrefs.HasKey(highScoreName))
            {
                loseHighScoreText.text = " " + PlayerPrefs.GetInt(highScoreName).ToString();
            }
            else
            {
                loseHighScoreText.text = " N/A";
            }
        }
    }
}
