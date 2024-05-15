using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTree {
    public class BTSelector : BTNode
    {
        public BTSelector(List<BTNode> children) : base(children) { }

        public override NodeState Eveluate()
        {
            foreach(BTNode node in children)
            {
                switch (node.Eveluate())
                {
                    case NodeState.FAILURE:
                        continue;
                    case NodeState.SUCCESS:
                        return NodeState.SUCCESS;
                    case NodeState.RUNNING:
                        return NodeState.RUNNING;
                    default:
                        continue;
                }
            }

            return NodeState.FAILURE;
        }
    }
}


