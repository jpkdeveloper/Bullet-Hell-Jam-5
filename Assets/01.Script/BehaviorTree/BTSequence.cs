using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTree
{
    public class BTSequence : BTNode
    {
        public BTSequence(List<BTNode> children) : base(children) { }

        public override NodeState Eveluate()
        {
            foreach (BTNode node in children)
            {
                switch (node.Eveluate())
                {
                    case NodeState.FAILURE:
                        return NodeState.FAILURE;
                    case NodeState.SUCCESS:
                        continue;
                    case NodeState.RUNNING:
                        return NodeState.RUNNING;
                    default:
                        continue;
                }
            }

            return NodeState.SUCCESS;
        }
    }
}
