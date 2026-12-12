using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight object pool for ParticleSystem bursts to avoid runtime Instantiate/Destroy allocations.
/// </summary>
public static class EffectPool
{
    private static readonly Dictionary<ParticleSystem, Queue<ParticleSystem>> Pools = new();

    public static void Spawn(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;

        if (!Pools.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<ParticleSystem>();
            Pools[prefab] = queue;
        }

        ParticleSystem instance = null;
        while (queue.Count > 0 && instance == null)
        {
            var candidate = queue.Dequeue();
            if (candidate != null && !candidate.IsAlive(true))
            {
                instance = candidate;
            }
        }

        if (instance == null)
        {
            instance = Object.Instantiate(prefab, position, Quaternion.identity);
            var main = instance.main;
            main.stopAction = ParticleSystemStopAction.None;
        }
        else
        {
            instance.transform.position = position;
        }

        instance.gameObject.SetActive(true);
        instance.Play(true);
        queue.Enqueue(instance);
    }

    public static void Clear()
    {
        Pools.Clear();
    }
}
