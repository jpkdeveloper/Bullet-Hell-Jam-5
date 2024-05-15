using BehaviorTree;
using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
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
    WeaponPrimary weapon;
    Transform target;

    float delayAfterAttack;

    float _time = 0f;

    public AttackAndWait(WeaponPrimary weapon,Transform target,float delayAfterAttack)
    {
        this.weapon = weapon;
        this.target = target;

        this.delayAfterAttack = delayAfterAttack;

        _time = 0f;
    }

    public override NodeState Eveluate()
    {
        if (_time == 0f) Attack();

        _time += Time.deltaTime;

        if (_time >= delayAfterAttack){
            _time = 0f;
            SetData("AttackDelay", 0f);
            return NodeState.SUCCESS;
        }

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

    public FollowTarget(Transform target, NavMeshAgent nmAgent)
    {
        this.target = target;
        this.nmAgent = nmAgent;
    }

    public override NodeState Eveluate()
    {
        if(nmAgent) nmAgent.SetDestination(target.position);

        return NodeState.RUNNING;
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
                new AttackAndWait(WeaponPrimary,target,delayAfterAttack)
            }),
            new FollowTarget(target,nmAgent)
        });

        _root.RegisterMachine(this);

        return _root;
    }
}
