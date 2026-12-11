using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public EnemyTower enemyTower;
    public FriendTower friendTower;

    public int score = 0;

    List<GameObject> CoolList = new List<GameObject>();     // 공격 대기 유닛 리스트

    IEnumerator CoolTime(GameObject obj, float time)
    {
        CoolList.Add(obj);
        yield return new WaitForSeconds(time);
        CoolList.Remove(obj);
    }

    void FriendAttack()
    {
        Unit[] friends = FindObjectsByType<Unit>();
        Enemy[] enemys = FindObjectsByType<Enemy>();

        foreach (Unit f in friends)
        {
            if (CoolList.Contains(f.gameObject)) continue;

            bool attacked = false;

            foreach (Enemy e in enemys)
            {
                if (Vector2.Distance(f.transform.position, e.transform.position) <= f.unitData.attackRange)
                {
                    e.EnemyHp -= f.unitData.attackPower;
                    if (e.EnemyHp <= 0) 
                    {
                        score += 1;
                        Destroy(e.gameObject); 
                    }
                    attacked = true;
                    break;
                }
            }

            if (attacked == false && enemyTower != null)
            {
                Collider2D towerCol = enemyTower.GetComponent<Collider2D>();
                Vector2 towerPoint = towerCol.ClosestPoint(f.transform.position);

                if (Vector2.Distance(f.transform.position, towerPoint) <= f.unitData.attackRange)
                {
                    enemyTower.EnmTower_TakeDamage(f.unitData.attackPower);
                    attacked = true;
                }
            }

            if (attacked == true)
            {
                StartCoroutine(CoolTime(f.gameObject, f.unitData.attackDelay));
            }
        }
    }

    void EnemyAttack()
    {
        Enemy[] enemys = FindObjectsByType<Enemy>();

        foreach (Enemy e in enemys)
        {
            if (e.Touch == false || e.CollidingOBJ == null)
            {
                continue;
            }
            if (e.CollidingOBJ.CompareTag("PlyBarrier"))
            {
                continue;
            }
            if (CoolList.Contains(e.gameObject))
            {
                continue;
            }
            if (e.CollidingOBJ.CompareTag("Team"))
            {
                e.CollidingOBJ.GetComponent<Unit>().TakeDamage(e.EnemyAtk);
                StartCoroutine(CoolTime(e.gameObject, e.Cool));
            }
            else if (e.CollidingOBJ.CompareTag("OurTower"))
            {
                e.CollidingOBJ.GetComponent<FriendTower>().FriTower_TakeDamage(e.EnemyAtk);
                StartCoroutine(CoolTime(e.gameObject, e.Cool));
            }
        }
    }

    void LaserAttack()
    {
        GameObject[] laser = GameObject.FindGameObjectsWithTag("Laser");
        Enemy[] enemys = FindObjectsByType<Enemy>();

        foreach (GameObject l in laser)
        {
            if (CoolList.Contains(l)) continue;

            foreach (Enemy e in enemys)
            {
                if (Vector2.Distance(l.transform.position, e.transform.position) <= 1.0f)
                {
                    e.EnemyHp -= 10f;
                    if (e.EnemyHp <= 0)
                    {
                        score += 1;
                        Destroy(e.gameObject);
                    }
                }
            }
            StartCoroutine(CoolTime(l, 5.6f));
        }
    }

    void Update()
    {
        if (enemyTower == null) enemyTower = FindAnyObjectByType<EnemyTower>();
        if (friendTower == null) friendTower = FindAnyObjectByType<FriendTower>();

        FriendAttack();
        EnemyAttack();
        LaserAttack();
    }
}
