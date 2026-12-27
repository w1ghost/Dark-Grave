using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public float speed = 10f;
    public float chaseDistance = 100f; 
    public float hp = 3;
    public SpriteRenderer sr;
    public float attackCooldown = 10f;
    private float lastAttackTime;
    public Animator anim;
    private Vector2 movement;
    bool isAttacking = false;
    Transform player;
       void Start()
    {
        player = GameObject.Find("Player").transform;
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (player.position.x < transform.position.x)
        {
            sr.flipX = true;
        }

        else
        {
            sr.flipX = false;
        }

        if(!isAttacking)
        {
            if (Vector2.Distance(transform.position, player.position) < chaseDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
                anim.Play("Enemy_Walk");
            }

            else
            {
                anim.Play("Enemy_Idle");
            }
        }

    }

    public void TakeDamage(int damage)
    {
        hp = hp - damage;

        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name.Contains("Player"))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                isAttacking = true;
                anim.Play("Enemy_Walk");

                collision.gameObject.GetComponent<PlayerController>().TakeDamage(25);
                lastAttackTime = Time.time;

                Invoke("ResetWalk", 0.5f);
            }
        }
    }

    void ResetWalk()
    {
        isAttacking = false;
    }
}
