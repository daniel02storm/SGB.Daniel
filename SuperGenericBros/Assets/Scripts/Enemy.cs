using UnityEngine;
using System.Collections;

public enum EnemyState {Chill, Angry}
public class Enemy : Danger
{
    public Transform Victim;
    public float ZoomSpeed = 2f;
    private EnemyState mood = EnemyState.Chill;
    private float startPlace;
    private int walkPath = 1;
    private Rigidbody2D RB;
    public float StompHeight = 0.5f;
    private SpriteRenderer enemySprite;
    private bool isDying;
    public float AttackRange = 1f;
    public float DeathTime = 1.3f;
    private Animator anim;

    void Start()
    {
        startPlace = transform.position.x;
        RB = GetComponent<Rigidbody2D>();
        enemySprite = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        if (PlayerPrefs.GetInt("Assist", 0) == 1)
            ZoomSpeed = ZoomSpeed * 0.5f;
    }

    void Update()
    {
        if (isDying) return;

        float distance = Mathf.Abs(Victim.position.x - transform.position.x);
        if (distance < 3f)
            mood = EnemyState.Angry;
        else
            mood = EnemyState.Chill;
        if (mood == EnemyState.Chill)
            WalkPast();
        else
            RunAtVictim();

        anim.Play(distance < AttackRange ? "attack" : "walk");
        enemySprite.flipX = RB.linearVelocity.x < 0;

        if (transform.position.y < -20f)
            Destroy(gameObject);
    }

    void WalkPast()
    {
        if (transform.position.x > startPlace + 2f)
            walkPath = -1;

        if (transform.position.x < startPlace - 2f)
            walkPath = 1;

        RB.linearVelocity = new Vector2(walkPath * ZoomSpeed, RB.linearVelocity.y);
    }

    void RunAtVictim()
    {
        if (Victim.position.x > transform.position.x)
            RB.linearVelocity = new Vector2(ZoomSpeed, RB.linearVelocity.y);
        else
            RB.linearVelocity = new Vector2(-ZoomSpeed, RB.linearVelocity.y);
    }

    void OnDisable()
    {
        if (isDying) return;
        if (RB != null)
            RB.linearVelocity = Vector2.zero;
        if (anim != null && anim.isActiveAndEnabled)
            anim.Play("idle");
    }

    public void Die()
    {
        if (isDying) return;
        isDying = true;
        RB.linearVelocity = Vector2.zero;
        RB.simulated = false;
        anim.Play("death");
        Destroy(gameObject, DeathTime);
    }

    private IEnumerator BlinkThenDestroy()
    {
        for (int blinks = 0; blinks < 3; blinks++)
        {
            enemySprite.enabled = false;
            yield return new WaitForSeconds(0.1f);
            enemySprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        Destroy(gameObject);
    }
    public override void OnPlayerHit(PlayerController player)
    {
        if (player.transform.position.y > transform.position.y + StompHeight)
        {
            player.Bounce();
            Die();
        }
        else
        {
            player.Die();
        }
    }
}