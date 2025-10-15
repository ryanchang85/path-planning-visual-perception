using UnityEngine;

namespace PotentialFieldACO
{
    [System.Serializable]
    public class PFAParameters
    {
        [Header("ACO Basic Parameters")]
        [Tooltip("Number of ants in the colony")]
        public int AntCount = 50;
        
        [Tooltip("Maximum number of iterations")]
        public int MaxIterations = 100;
        
        [Tooltip("Pheromone importance factor")]
        [Range(0.1f, 5f)]
        public float Alpha = 1f;
        
        [Tooltip("Heuristic information importance factor")]
        [Range(0.1f, 5f)]
        public float Beta = 2f;
        
        [Tooltip("Pheromone evaporation rate (0-1)")]
        [Range(0.01f, 0.99f)]
        public float Rho = 0.1f;
        
        [Tooltip("Initial pheromone amount")]
        public float InitialPheromone = 1f;
        
        [Tooltip("Pheromone deposit factor")]
        public float Q = 100f;
        
        [Header("Grid Parameters")]
        [Tooltip("Size of the navigation grid in world units")]
        public Vector3 GridSize = new Vector3(20, 10, 20);
        
        [Tooltip("Size of each node in the grid")]
        public float NodeSize = 1f;
        
        [Tooltip("Layer mask for obstacles")]
        public LayerMask ObstacleLayer;
        
        [Tooltip("Height offset for obstacle checking")]
        public float HeightOffset = 0.5f;
        
        [Header("Potential Field Parameters")]
        [Tooltip("Coefficient for obstacle repulsion force")]
        public float RepulsionCoefficient = 5f;
        
        [Tooltip("Coefficient for target attraction force")]
        public float AttractionCoefficient = 3f;
        
        [Tooltip("Radius of influence for obstacles")]
        public float ObstacleInfluenceRadius = 2f;
        
        [Tooltip("Weight of potential field in path selection (0-1)")]
        [Range(0f, 1f)]
        public float PotentialFieldWeight = 0.3f;
        
        [Header("Visualization")]
        [Tooltip("Whether to visualize the grid")]
        public bool VisualizeGrid = true;
        
        [Tooltip("Duration to show visualization (0 = permanent)")]
        public float VisualizationDuration = 0f;
        
        [Tooltip("Color for obstacle nodes")]
        public Color ObstacleColor = Color.red;
        
        [Tooltip("Color for normal nodes")]
        public Color NodeColor = Color.gray;
        
        [Tooltip("Color for start node")]
        public Color StartColor = Color.blue;
        
        [Tooltip("Color for target node")]
        public Color TargetColor = Color.yellow;
        
        [Tooltip("Color for the optimal path")]
        public Color PathColor = Color.green;
        
        [Tooltip("Width of the path line")]
        public float PathWidth = 0.1f;
    }
}
