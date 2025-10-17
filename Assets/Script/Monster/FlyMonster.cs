using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class FlyMonster : Monster
{
    public GameObject PointPrefab;
    public GameObject Mark;
    public GameObject NoPass;
    public GameObject Player;
    public LayerMask PassMask;
    public BoxCollider2D box;

    public SpriteRenderer Sprite;

    //使用int类型，避免float的精度问题
    private Vector2Int[] directions;

    public int StepDistance;
    
    [Tooltip("判定物体到达下个检查点的可容忍的误差范围")]
    public float ArrivalDistance;
    public Vector2Int TargetPos;

    Stack<Vector2Int> Stack;

    public Rigidbody2D Rb;
    public Animator Animator;

    private Coroutine CurrentCoroutine;

    GameObject Mark1 = null;

    private void Awake()
    {
        Rb= GetComponent<Rigidbody2D>();
        Health = 25;
        MaxHealth = 25;
        TargetPos = new Vector2Int(1000, 1000);
        Sprite = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();
        box= GetComponent<BoxCollider2D>();
    }
    void Start()
    {
        //缓存方向数组减少 GC

        directions = new Vector2Int[] { new Vector2Int(0, StepDistance), new Vector2Int(StepDistance, 0), new Vector2Int(0, -StepDistance), new Vector2Int(-StepDistance, 0) };

        Player = GameObject.Find("Player");
        StartCoroutine(FindPlayer());

    }
    public override void ChangeHealth(float Damage)
    {
        base.ChangeHealth(Damage);
        if (Health<=0)
        {
            Destroy(box);
            Animator.SetBool("Die", true);
        
        }
    }
    IEnumerator FindPlayer()
    {
        while (true)
        {
            AFind();
            yield return new WaitForSeconds(0.25f);
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
    public int Manhattan(Vector2Int a, Vector2Int b)
    {
        return (int)(Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y));
    }

    public bool NoPath(Vector2Int start, Vector2Int end, LayerMask Layer)
    {
        RaycastHit2D hit2d = Physics2D.Raycast(start, (end-start), (end - start).magnitude, Layer);
       
        return hit2d.collider != null;

    }
    public void AFind()
    {
        
        Dictionary<Vector2Int, Vector2Int> Vdict = new Dictionary<Vector2Int, Vector2Int>();
        Stack = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(
        Mathf.RoundToInt(transform.position.x),  // x分量四舍五入为整数
        Mathf.RoundToInt(transform.position.y)   // y分量四舍五入为整数
         );

        Vector2Int end = new Vector2Int(
        Mathf.RoundToInt(Player.transform.position.x),  // x分量四舍五入为整数
        Mathf.RoundToInt(Player.transform.position.y)   // y分量四舍五入为整数
         );
       
        HashSet<Vector2Int> set = new HashSet<Vector2Int>();
        List<Vector2Int> SortList = new List<Vector2Int>();
        set.Add(start);
        SortList.Add(start);
        StartCoroutine(AFindObj( Vdict,SortList, set, start, end));
    }
    IEnumerator AFindObj(Dictionary<Vector2Int, Vector2Int> Vdict, List<Vector2Int> List, HashSet<Vector2Int> set, Vector2Int start, Vector2Int end)
    {
        while (List.Count > 0)
        {
            
                List.Sort((Vector2Int a, Vector2Int b) =>
                {
                return (Manhattan(start, a) + Manhattan(end, a)) - (Manhattan(start, b) + Manhattan(end, b));
                });
                Vector2Int current = List[0];
                List.RemoveAt(0);
                if (Mathf.Abs((current - end).magnitude) < 0.5)
                {
                    end = current;
                    break;
                }

                foreach (Vector2Int v in directions)
                {
                    //yield return new WaitForSeconds(0.05f);
                    Vector2Int newPoint = v + current;
                    //地图边界
                    if (Mathf.Abs(newPoint.x) > 150f || Mathf.Abs(newPoint.y) > 150f)
                    {
                        continue;
                    }
                    if (set.Contains(newPoint))
                    {
                        continue;
                    }
                    if (NoPath(current, newPoint, PassMask))
                    {
                        continue;
                    }
                    Vdict[newPoint] = current;

                    List.Add(newPoint);


                    foreach (var existing in set)
                    {
                        if (Vector2Int.Distance(existing, newPoint) < 0.001f) // 极小的阈值
                        {
                            Debug.LogWarning($"重复节点！现有: {existing.x}, 新节点: {newPoint.x}");
                            break;
                        }
                    }
                    set.Add(newPoint);
                    //GameObject.Instantiate(PointPrefab, new Vector3(newPoint.x, newPoint.y, 0), Quaternion.identity);
                }

            //帧分片处理避免主线程阻塞
            //原代码问题：一次性处理所有节点，计算量大时导致卡顿
            //优化：每帧只处理 50 个节点，然后 yield return null 让出 CPU
                yield return null;
            
           
        }

        Vector2Int b = end;
        Stack.Push(end);

        while (Vdict.ContainsKey(b))
        {

            Vector2Int a = Vdict[b];
            Stack.Push(a);
            b = a;
        }
        Stack.Pop();

        //while (Stack.Count > 0)
        //{
        //    Vector2Int p = Stack.Pop();
        //    yield return null;
        //    //yield return new WaitForSeconds(0.5f);

        //    GameObject.Instantiate(Mark, new Vector3(p.x,p.y,0), Quaternion.identity);


        //}

    }


    public void Move()
    {
        Vector2 direction = (TargetPos - (Vector2)transform.position).normalized;


        if (TargetPos != new Vector2Int(1000, 1000))
        {
            if (Vector2.Distance(TargetPos, transform.position) <= ArrivalDistance)
            {

                TargetPos = new Vector2Int(1000, 1000);
                Rb.velocity = Vector2.zero;
                Destroy(Mark1);

            }
            Rb.velocity = direction * MoveSpeed;
            if(Rb.velocity.x>=0)
            {
                Sprite.flipX = false;
            }
            else
            {
                Sprite.flipX=true;
            }



        }
        else
        {
            if (Stack.Count > 0)
            {

                TargetPos = Stack.Pop();

            }
        }
        

       
        

    }
   
}
