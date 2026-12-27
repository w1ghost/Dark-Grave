using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{

    private Vector2 movement;
    private Rigidbody2D rb;
    public float hp = 100;
    public float maxhp = 100;
    public TextMeshProUGUI hpText;
    public Animator anim;
    public SpriteRenderer sr;
    public GameObject Hitbox;
    bool isAttacking = false;
    float curentspeed = 3f;
    public HotBar hotbar; // посилання на скрипт HotBar
    public GameMenu gameMenu; // посилання на скрипт GameMenu
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale == 0f) // якщо гра на паузі, то не виконуємо код нижче
        {
            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.x < 0) // якщо рух вліво
        {
            transform.localScale = new Vector3(-0.6f, 0.6f, 0.6f);
        }

        else if (movement.x > 0) // якщо рух вправо
        {
            transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && !isAttacking)
        {
            isAttacking = true;
            anim.Play("PlayerAttack");
            Hitbox.SetActive(true);
            Invoke("HideHitbox", 1.25f);
        }

        if (isAttacking == false)
        {
            if (movement.x != 0 || movement.y != 0)
            {
                anim.Play("PlayerWalk");
            }
            else
            {
                anim.Play("PlayerIdle");
            }
        }

	    if (Input.GetKey(KeyCode.LeftShift)) // sprint
        {
            curentspeed = 6f;
        }
        else
        {
            curentspeed = 3f;
        }

    }

    void FixedUpdate() // метод для фізики
    {
        rb.MovePosition(rb.position + movement.normalized * curentspeed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name.Contains("Apple"))
        {
            if (hotbar == null)
            {
                Debug.LogError("Не прив'язаний Hotbar у PlayerController!");
                return;
            }

            SpriteRenderer itemSr = other.GetComponentInChildren<SpriteRenderer>();
            if (itemSr == null)
            {
                Debug.LogError("На яблуці немає компонента SpriteRenderer!");
                return;
            }

            if (hotbar.AddItem("Apple", itemSr.sprite))
            {
                Destroy(other.gameObject);
            }
        }

        if (other.name.Contains("Meet"))
        {
            SpriteRenderer itemSr = other.GetComponentInChildren<SpriteRenderer>();
            if (itemSr == null)
            {
                Debug.LogError("На зіллі немає компонента SpriteRenderer!");
                return;
            }
            if (hotbar.AddItem("Meet", itemSr.sprite))
            {
                Destroy(other.gameObject);
            }
        }
    }

    public void Heal(float amount)
    {
        hp = Mathf.Clamp(hp + amount, 0, maxhp);
        hpText.text = "HP: " + hp;
    }

    public void TakeDamage(int damage) // метод для отримання шкоди
    {
        hp -= damage; 
        hpText.text = "HP: " + hp;
        

        if(hp <= 0)
        {
            hp = 0;
            hpText.text = "HP: 0";
            gameMenu.ShowGameOver(); // викликаємо метод ShowGameOver() з GameMenu
        }
    }

    void HideHitbox() // метод для приховування хитбоксу після атаки
    {
        Hitbox.SetActive(false);

        isAttacking = false;
    }


}