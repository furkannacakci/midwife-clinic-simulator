using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace MidwifeClinic.Clinical
{
    public static class RuntimeNavMeshBaker
    {
        private static NavMeshData navMeshData;
        private static NavMeshDataInstance navMeshInstance;

        public static void BakeClinic()
        {
            if (navMeshInstance.valid)
            {
                navMeshInstance.Remove();
            }

            navMeshData = new NavMeshData();
            List<NavMeshBuildSource> sources = new();
            List<NavMeshBuildMarkup> markups = new();
            Bounds bounds = new Bounds(Vector3.zero, new Vector3(42f, 8f, 38f));

            NavMeshBuilder.CollectSources(
                bounds,
                ~0,
                NavMeshCollectGeometry.PhysicsColliders,
                0,
                markups,
                sources);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = 0.38f;
            settings.agentHeight = 1.7f;
            settings.agentSlope = 35f;
            settings.agentClimb = 0.25f;

            if (NavMeshBuilder.UpdateNavMeshData(navMeshData, settings, sources, bounds))
            {
                navMeshInstance = NavMesh.AddNavMeshData(navMeshData);
            }
        }
    }
}
