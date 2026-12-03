using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVitals : MonoBehaviour
{
    private const int MaxHealth = 3;
    private const float DamageCooldown = 1f;

    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Image[] hearts;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip crashSound;

    public int Score { get; private set; }
    public int Health { get; private set; } = MaxHealth;

    private float damageAllowedAt;

    private void Awake()
    {
        RefreshHearts();
        RefreshScore();
    }

    public void CollectCoin()
    {
        Score++;
        RefreshScore();
    }

    public void TakeDamage()
    {
        if (Health == 0 || Time.time < damageAllowedAt)
            return;

        damageAllowedAt = Time.time + DamageCooldown;
        if (Health == 1)
        {
            LoseAllHealth();
            return;
        }

        Health--;
        PlayImpact();
        RefreshHearts();
    }

    public void LoseAllHealth()
    {
        if (Health == 0)
            return;

        Health = 0;
        PlayImpact();
        RefreshHearts();
        gameManager.GameOver();
    }

    private void PlayImpact()
    {
        if (audioSource && crashSound)
            audioSource.PlayOneShot(crashSound);
    }

    private void RefreshHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < Health ? fullHeart : emptyHeart;
    }

    private void RefreshScore()
    {
        scoreText.text = $"×{Score}";
    }
}
