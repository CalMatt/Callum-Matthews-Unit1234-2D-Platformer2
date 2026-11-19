using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //Variables for players health
    public int m_MaxHealth = 3;
    public int m_CurrentHealth;

    //Variables for respawn and respawn delay
    public Vector3 m_RespawnPosition;
    public float m_respawnDelay = 0.6f;
    public TextMeshProUGUI m_HealthText;


    //References to components
    Rigidbody2D m_RB;
    PlayerMovement m_PlayerMovement;


    //starts player with max health. Sets respawn position and the time it takes to respwan.
    void Start()
    {
        m_CurrentHealth = m_MaxHealth;
        m_RB = GetComponent<Rigidbody2D>();
        m_PlayerMovement = GetComponent<PlayerMovement>();
        m_RespawnPosition = transform.position;
        UpdateHealthUI();

    }

    // Update is called once per frame
    void Update()
    {

    }
    //take damage. Reduces health
    public void TakeDamage(int amount)
    {
        m_CurrentHealth -= amount;
        //Updates health UI
        UpdateHealthUI();
        //if health is under 0 start the respawn timer
        if(m_CurrentHealth <= 0)
        
        {
            StartCoroutine(RespawnCoroutine());
        }
    }

    public void Heal(int amount)
    {
        //increase health
        m_CurrentHealth += amount;
        //Health cant go over max.
        if(m_CurrentHealth > m_MaxHealth)
        {
            m_CurrentHealth = m_MaxHealth;
        }
        //Update health UI after healing
        UpdateHealthUI();
    }

    public void SetRespawnPosition(Vector3 newRespawnPosition)
    {
        //Set respawn position
        m_RespawnPosition = newRespawnPosition;
    }

        IEnumerator RespawnCoroutine()
    {
        //cant move while dead/respawning.
        if(m_PlayerMovement != null)
        {
            m_PlayerMovement.enabled = false;
        }
        if(m_RB != null)
        {
            m_RB.linearVelocity = Vector2.zero;
        }
        yield return new WaitForSeconds(m_respawnDelay);

        //Respawn at respawn position and reset player health to max.
        transform.position = m_RespawnPosition;
        m_CurrentHealth = m_MaxHealth;
        UpdateHealthUI();

        //Re-enable movement after respawn
        if(m_PlayerMovement != null)
        {
            m_PlayerMovement.enabled = true;
        }


    }

    void UpdateHealthUI()
    {
        //Updates health text on UI.
        if(m_HealthText != null)
        {
            m_HealthText.text = "Health: " + m_CurrentHealth;
        }
    }
}  