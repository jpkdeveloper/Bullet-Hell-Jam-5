using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Entities
{

    public class BossManager : MonoBehaviour
    {
        [Serializable]
        public struct BossNodes
        {
            [field: SerializeField] public BossNode Node_1 { get; private set; }
            [field: SerializeField] public BossNode Node_2 { get; private set; }
            [field: SerializeField] public BossNode Node_3 { get; private set; }
            [field: SerializeField] public BossNode Node_4 { get; private set; }
            [field: SerializeField] public BossNode Node_5 { get; private set; }
            [field: SerializeField] public BossNode Node_6 { get; private set; }
            [field: SerializeField] public BossNode Node_7 { get; private set; }
            [field: SerializeField] public BossNode Node_8 { get; private set; }
            [field: SerializeField] public BossNode Node_9 { get; private set; }
        }

        [field: SerializeField] public BossNodes BossNodeLocations { get; private set; }
        public BossSO BossSO { get; private set; }

        public void InsertBossSO(BossSO bossSO)
        {
            BossSO = bossSO;

            //It's a little crude but lessens the need to error check editor mistakes!

            BossNodeLocations.Node_1.InsertBossNodeData(bossSO.Node_1);
            BossNodeLocations.Node_2.InsertBossNodeData(bossSO.Node_2);
            BossNodeLocations.Node_3.InsertBossNodeData(bossSO.Node_3);
            BossNodeLocations.Node_4.InsertBossNodeData(bossSO.Node_4);
            BossNodeLocations.Node_5.InsertBossNodeData(bossSO.Node_5);
            BossNodeLocations.Node_6.InsertBossNodeData(bossSO.Node_6);
            BossNodeLocations.Node_7.InsertBossNodeData(bossSO.Node_7);
            BossNodeLocations.Node_8.InsertBossNodeData(bossSO.Node_8);
            BossNodeLocations.Node_9.InsertBossNodeData(bossSO.Node_9);

        }


    }

}