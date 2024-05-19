using BehaviorTree;
using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using Weapons;

#region BT Node for BasicMover Enemy
public class AttackDelay : BTNode
{
    float delayTime;

    string delayDataKey = "AttackDelay";

    public AttackDelay(float delayTime)
    {
        this.delayTime = delayTime;
    }

    public override void RegisterMachine(IBTMachine machine)
    {
        base.RegisterMachine(machine);

        //Set a defalt random delay Time when started
        SetData(delayDataKey, Random.Range(0f, this.delayTime / 2f));
    }

    public override NodeState Eveluate()
    {
        object _delay = GetData(delayDataKey);
        
        //if there are no data of attack delay, attack
        if (_delay == null)
            return NodeState.SUCCESS;

        //if delay are finished, attack
        if ((float)_delay > delayTime)
        {
            ClearData(delayDataKey);//Clear data which was for checking delay
            return NodeState.SUCCESS;
        }

        SetData(delayDataKey, (float)_delay + Time.deltaTime);

        return NodeState.FAILURE;
    }
}

public class AttackAndWait : BTNode
{
    Enemy self;
    Transform selfTransform;

    WeaponPrimary weapon;
    Transform target;

    float delayAfterAttack;

    float _time = 0f;

    public AttackAndWait(Enemy self,Transform target,float delayAfterAttack)
    {
        this.self = self;

        this.selfTransform = self.transform;

        this.weapon = self.WeaponPrimary;
        this.target = target;

        this.delayAfterAttack = delayAfterAttack;

        _time = 0f;
    }

    public override NodeState Eveluate()
    {
        self.SetAnimVecter(Vector2.zero);

        if (_time == 0f)
        {
            Attack();
            
            //StopNavMesh
            NavMeshAgent nav = self.GameObject.GetComponent<NavMeshAgent>();
            nav.isStopped = true;
            nav.velocity = Vector3.zero;
        }

        _time += Time.deltaTime;

        if (_time >= delayAfterAttack){
            _time = 0f;
            SetData("AttackDelay", 0f);
            return NodeState.SUCCESS;
        }

        /*
        //Rotate towards target
        Vector3 dir = target.position - selfTransform.position;
        dir.y = 0;
        dir.Normalize();

        Quaternion angle = Quaternion.LookRotation(dir);

        selfTransform.rotation = Quaternion.Slerp(selfTransform.rotation, angle, 10f * Time.deltaTime);
        */

        return NodeState.RUNNING;
    }

    void Attack()
    {
        if(weapon != null) weapon.ShootWeapon(target.position);
    }
}

public class FollowTarget : BTNode
{
    Transform target;
    NavMeshAgent nmAgent;

    Enemy self;
    //float moveSpeed;

    public FollowTarget(Enemy self,Transform target)
    {
        this.self = self;

        this.target = target;
        this.nmAgent = self.gameObject.GetComponent<NavMeshAgent>();

        this.nmAgent.speed = self.MovementSpeed;
    }

    public override NodeState Eveluate()
    {
        self.SetAnimVecter(Vector2.up * 1.5f);

        if (nmAgent)
        {
            nmAgent.isStopped = false;

            this.nmAgent.speed = self.MovementSpeed;

            nmAgent.SetDestination(target.position);
        }

        return NodeState.RUNNING;
    }
}

public class RotateToTarget : BTNode
{
    Enemy selfEnemy;
    Transform selfTransform;

    Transform target;

    float rotateSpeed;

    public RotateToTarget(Enemy self,Transform target,float rotateSpeed)
    {
        this.selfEnemy = self;
        this.selfTransform = self.transform;

        this.target = target;

        this.rotateSpeed = rotateSpeed;
    }

    public override NodeState Eveluate()
    {
        //Rotate towards target
        Vector3 dir = target.position - selfTransform.position;
        dir.y = 0;
        dir.Normalize();

        Quaternion angle = Quaternion.LookRotation(dir);

        selfTransform.rotation = Quaternion.Slerp(selfTransform.rotation, angle, 10f * Time.deltaTime);

        return NodeState.SUCCESS;
    }
}

#endregion BT Node for BasicMover Enemy

public class Enemy_BasicMover : Enemy
{
    [Header("Attack Setting")]
    [SerializeField] float attackDelay = 2f;
    [SerializeField] float delayAfterAttack = 1f;

    NavMeshAgent nmAgent;

    Transform target;

    protected override BTNode SetUpBT()
    {

        nmAgent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Player").transform;

        //Set the BT node
        BTNode _root = new BTSelector(new List<BTNode> {
            new BTSequence(new List<BTNode>
            {
                new AttackDelay(attackDelay),
                new RotateToTarget(this,target,10f),
                new AttackAndWait(this,target,delayAfterAttack)
            }),
            new FollowTarget(this,target)
        });

        _root.RegisterMachine(this);

        return _root;
    }
}
