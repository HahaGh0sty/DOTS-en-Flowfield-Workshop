using System;
using DOTS.Components.Enemy;
using JUtils;
using UnityEngine;


public class EventBus : SingletonBehaviour<EventBus> {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void OnGameStart() {
        GameObject obj = new("[Event Bus]");
        obj.AddComponent<EventBus>();
        DontDestroyOnLoad(obj);
    }

    public Action<EnemySpawnData> SpawnEnemySignal;
    public Action OnEnemyWaveConcluded;

}