using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;
    public int maxHealth = 3;
    private int currentHealth;
    private bool isInvincible = false;
    public float invincibilityDuration = 1f;
    public GameObject[] heartIcons;

    
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHeartUI();
    }
    
    void Update()
    {
        // Get mouse position in world space
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f; 
    
        // Calculate direction from player to mouse
        Vector2 direction = (mousePos - transform.position).normalized;
    
        // Rotate player to face mouse
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    
        // Shoot
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Vector2 shootDirection = transform.up;
    
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Shoot(shootDirection);
    }
    
    
    public void TakeDamage(int damage)
    {
        if (isInvincible) return;
        
        int heartToBlink = currentHealth - 1; 
    
        currentHealth -= damage;
        UpdateHeartUI();
    
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityFrames(heartToBlink));
        }
    }
    
    void UpdateHeartUI()
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            heartIcons[i].SetActive(i < currentHealth);
        }
    }
    
    IEnumerator InvincibilityFrames(int heartIndex)
    {
        isInvincible = true;
    
        // Make sure the life is active
        if (heartIndex >= 0 && heartIndex < heartIcons.Length && heartIcons[heartIndex] != null)
        {
            GameObject targetHeart = heartIcons[heartIndex];
        
            // Blink life
            for (int i = 0; i < 5; i++)
            {
                targetHeart.SetActive(false);
                yield return new WaitForSeconds(0.1f);
                targetHeart.SetActive(true);
                yield return new WaitForSeconds(0.1f);
            }
        }
    
        // Final UI update
        UpdateHeartUI();
        isInvincible = false;
    }

    void Die()
    {
        SceneManager.LoadScene("lose");
    }
}