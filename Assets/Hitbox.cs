using JetBrains.Annotations;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;


public class Hitbox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Хітбокс торкнувся: " + other.name);
        Enemy enemy = other.GetComponent<Enemy>();

        if (enemy != null )
        {
            enemy.TakeDamage(1);

        }


    }

}
