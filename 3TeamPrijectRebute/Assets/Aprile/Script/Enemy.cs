using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float EnemyAtk = 0f;
    public float EnemyHp = 0f;
    public float EnemySpeed = 0f;
    public float Cool = 0f;
    public bool Touch = false;
    public bool IsAttacking = false;
    public bool Bomb;
    public GameObject CollidingOBJ;
    private Animator GolemAnim;

    private void Start()
    {
        GolemAnim = GetComponentInChildren<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Team") || collision.gameObject.CompareTag("OurTower") || collision.gameObject.CompareTag("PlyBarrier"))
        {
            Touch = true;
            CollidingOBJ = collision.gameObject;
        }

    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Team") || collision.gameObject.CompareTag("OurTower") || collision.gameObject.CompareTag("PlyBarrier"))
        {
            Touch = false;
        }
    }
    private void Update()
    {
        if (Touch == false)
        {
            transform.position += Vector3.right * EnemySpeed * Time.deltaTime;
        }
        else
        {
            if (IsAttacking == false)
            {
                IsAttacking = true;
                StartCoroutine("EnemyAttack");
            }
        }
        if (EnemyHp <= 0)
        {
            Destroy(gameObject);
        }
    }
    IEnumerator EnemyAttack()
    {
        Debug.Log(this.gameObject + "이/가 공격시작");
        if (this.gameObject.name.Contains("Golem"))
        {
            GolemAnim.SetTrigger("AttackTrigger");
        }
        yield return new WaitForSeconds(Cool);
        if (CollidingOBJ != null)
        {
            IsAttacking = false;
            Debug.Log(this.gameObject.name + "이/가 " + EnemyAtk + "의 데미지로 공격함");
            if (Bomb == true) // 기어 봄버 전용 1회공격 코드
            {
                Debug.Log("부숴짐");
                Destroy(gameObject);
            }
        }
    }
}