using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTree
{
    public enum NodeState
    {
        RUNNING,
        SUCCESS,
        FAILURE
    }

    public class BTNode
    {
        IBTMachine machine;

        protected List<BTNode> children = new List<BTNode>();

        public BTNode() {
            children = new List<BTNode>();
        }

        public BTNode(List<BTNode> children)
        {
            this.children = children;
        }

        public virtual void RegisterMachine(IBTMachine machine)
        {
            this.machine = machine;
            foreach(BTNode chilld in children)
            {
                chilld.RegisterMachine(machine);
            }

            return;
        }

        public virtual NodeState Eveluate() => NodeState.FAILURE;


        protected void SetData(string key, object value)
        {
            machine.dataBT[key] = value;
        }

        protected object GetData(string key)
        {
            object value = null;
            if (machine.dataBT.TryGetValue(key, out value)) return value;
            else
            {
                //Debug.Log("There are no data that your looking for");
                return value;
            }
        }

        protected bool ClearData(string key)
        {
            if (machine.dataBT.ContainsKey(key))
            {
                machine.dataBT.Remove(key);
                return true;
            }

            return false;
        }
    }
}


