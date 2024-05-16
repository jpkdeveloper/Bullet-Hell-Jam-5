using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Entities;
using BehaviorTree;
using UnityEngine.AI;

public class Enemy_Stop : Enemy//Stopping Enemy like turret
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
                new RotateToTarget(this,target,10f),
                new AttackDelay(attackDelay),          
                new AttackAndWait(this,target,delayAfterAttack)
            })
        });

        _root.RegisterMachine(this);

        return _root;
    }
}
