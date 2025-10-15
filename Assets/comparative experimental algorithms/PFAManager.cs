using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PotentialFieldACO
{
    public class PFAManager : MonoBehaviour
    {
        public PFAParameters parameters = new PFAParameters();
        public PFAController controller;
        
        private PFANode[,,] grid;
        private List<PFAAnt> ants;
        private PFANode startNode;
        private PFANode targetNode;
        private List<PFANode> obstacleNodes;
        
        private List<PFANode> bestPathNodes;
        private List<Vector3> bestPath;
        private float bestPathLength = float.MaxValue;
        
        private int gridSizeX;
        private int gridSizeY;
        private int gridSizeZ;
        
        // Visualization objects
        private List<GameObject> visualizationObjects = new List<GameObject>();
        private LineRenderer pathRenderer;
        
        private void Awake()
        {
            // Create path renderer
            pathRenderer = gameObject.AddComponent<LineRenderer>();
            pathRenderer.enabled = false;
            pathRenderer.widthMultiplier = parameters.PathWidth;
            pathRenderer.positionCount = 0;
        }
        
        private void Start()
        {
            // Initialize grid
            InitializeGrid();
            
            // If no controller is assigned, try to find one
            if (controller == null)
            {
                controller = FindObjectOfType<PFAController>();
            }
        }
        
        /// <summary>
        /// Initialize the navigation grid
        /// </summary>
        public void InitializeGrid()
        {
            // Clear previous visualization
            ClearVisualization();
            
            // Calculate grid dimensions based on size and node size
            gridSizeX = Mathf.RoundToInt(parameters.GridSize.x / parameters.NodeSize);
            gridSizeY = Mathf.RoundToInt(parameters.GridSize.y / parameters.NodeSize);
            gridSizeZ = Mathf.RoundToInt(parameters.GridSize.z / parameters.NodeSize);
            
            // Create grid
            grid = new PFANode[gridSizeX, gridSizeY, gridSizeZ];
            obstacleNodes = new List<PFANode>();
            
            // Calculate grid origin (centered on this object)
            Vector3 gridOrigin = transform.position - 
                                new Vector3(parameters.GridSize.x / 2, 
                                           parameters.GridSize.y / 2, 
                                           parameters.GridSize.z / 2);
            
            // Populate grid
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        // Calculate world position
                        Vector3 worldPosition = gridOrigin + new Vector3(
                            x * parameters.NodeSize + parameters.NodeSize / 2,
                            y * parameters.NodeSize + parameters.NodeSize / 2,
                            z * parameters.NodeSize + parameters.NodeSize / 2
                        );
                        
                        // Check if this node is an obstacle
                        bool isObstacle = Physics.CheckSphere(worldPosition, 
                                                             parameters.NodeSize / 2 - 0.05f, 
                                                             parameters.ObstacleLayer);
                        
                        // Create node
                        PFANode node = new PFANode(worldPosition, x, y, z, isObstacle);
                        grid[x, y, z] = node;
                        
                        // Add to obstacle list if it's an obstacle
                        if (isObstacle)
                        {
                            obstacleNodes.Add(node);
                        }
                        
                        // Initialize pheromone
                        node.Pheromone = parameters.InitialPheromone;
                    }
                }
            }
            
            // Visualize grid if enabled
            if (parameters.VisualizeGrid)
            {
                VisualizeGridNodes();
            }
            
            // Update path renderer
            UpdatePathRenderer();
        }
        
        /// <summary>
        /// Set the start point for pathfinding
        /// </summary>
        public void SetStartPoint(Vector3 worldPosition)
        {
            // Find the grid node closest to the world position
            startNode = GetNodeFromWorldPosition(worldPosition);
            
            // Ensure start node is not an obstacle
            if (startNode != null && startNode.IsObstacle)
            {
                Debug.LogWarning("Start point is inside an obstacle!");
                startNode = null;
            }
            
            UpdateNodeVisualization();
        }
        
        /// <summary>
        /// Set the target point for pathfinding
        /// </summary>
        public void SetTargetPoint(Vector3 worldPosition)
        {
            // Find the grid node closest to the world position
            targetNode = GetNodeFromWorldPosition(worldPosition);
            
            // Ensure target node is not an obstacle
            if (targetNode != null && targetNode.IsObstacle)
            {
                Debug.LogWarning("Target point is inside an obstacle!");
                targetNode = null;
            }
            
            UpdateNodeVisualization();
        }
        
        /// <summary>
        /// Get the grid node at the specified world position
        /// </summary>
        private PFANode GetNodeFromWorldPosition(Vector3 worldPosition)
        {
            // Calculate grid origin
            Vector3 gridOrigin = transform.position - 
                                new Vector3(parameters.GridSize.x / 2, 
                                           parameters.GridSize.y / 2, 
                                           parameters.GridSize.z / 2);
            
            // Calculate local position relative to grid origin
            Vector3 localPosition = worldPosition - gridOrigin;
            
            // Calculate grid coordinates
            int x = Mathf.Clamp(Mathf.FloorToInt(localPosition.x / parameters.NodeSize), 0, gridSizeX - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(localPosition.y / parameters.NodeSize), 0, gridSizeY - 1);
            int z = Mathf.Clamp(Mathf.FloorToInt(localPosition.z / parameters.NodeSize), 0, gridSizeZ - 1);
            
            return grid[x, y, z];
        }
        
        /// <summary>
        /// Run the Potential Field Ant Colony algorithm
        /// </summary>
        public IEnumerator RunPFA(Action<List<Vector3>> onComplete)
        {
            // Validate start and target points
            if (startNode == null || targetNode == null)
            {
                Debug.LogError("Start or target point not set!");
                onComplete?.Invoke(null);
                yield break;
            }
            
            if (startNode == targetNode)
            {
                Debug.Log("Start and target points are the same!");
                onComplete?.Invoke(new List<Vector3> { startNode.WorldPosition });
                yield break;
            }
            
            // Initialize best path
            bestPathNodes = new List<PFANode>();
            bestPath = new List<Vector3>();
            bestPathLength = float.MaxValue;
            
            // Initialize ants
            InitializeAnts();
            
            // Run iterations
            for (int i = 0; i < parameters.MaxIterations; i++)
            {
                // Update controller with current iteration
                controller?.UpdateIterationCount(i);
                
                // Update potential fields for all nodes
                UpdatePotentialFields();
                
                // Move all ants
                MoveAllAnts();
                
                // Update best path
                UpdateBestPath();
                
                // Evaporate pheromones
                EvaporatePheromones();
                
                // Deposit pheromones
                DepositPheromones();
                
                // Visualize current best path
                VisualizeBestPath();
                
                // Wait for next frame
                yield return null;
            }
            
            // Return best path found
            onComplete?.Invoke(bestPath);
        }
        
        /// <summary>
        /// Initialize the ant colony
        /// </summary>
        private void InitializeAnts()
        {
            ants = new List<PFAAnt>();
            
            for (int i = 0; i < parameters.AntCount; i++)
            {
                ants.Add(new PFAAnt(startNode, targetNode, grid, gridSizeX, gridSizeY, gridSizeZ));
            }
        }
        
        /// <summary>
        /// Update potential fields for all nodes
        /// </summary>
        private void UpdatePotentialFields()
        {
            if (targetNode == null) return;
            
            // Convert obstacle list to array for performance
            PFANode[] obstacles = obstacleNodes.ToArray();
            
            // Update potential fields for all nodes
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        PFANode node = grid[x, y, z];
                        node.CalculatePotentialField(targetNode.WorldPosition, obstacles, parameters);
                        node.CalculateHeuristic(targetNode.WorldPosition, parameters);
                    }
                }
            }
        }
        
        /// <summary>
        /// Move all ants along their paths
        /// </summary>
        private void MoveAllAnts()
        {
            foreach (var ant in ants)
            {
                // Reset ant for new iteration
                ant.Path.Clear();
                ant.PathLength = 0;
                ant.ReachedTarget = false;
                ant.Initialize();
                
                // Move ant until it reaches target or gets stuck
                int maxSteps = gridSizeX * gridSizeY * gridSizeZ; // Prevent infinite loops
                int steps = 0;
                
                while (!ant.ReachedTarget && steps < maxSteps)
                {
                    if (!ant.Move(parameters))
                        break;
                        
                    steps++;
                }
            }
        }
        
        /// <summary>
        /// Update the best path found so far
        /// </summary>
        private void UpdateBestPath()
        {
            foreach (var ant in ants)
            {
                if (ant.ReachedTarget && ant.PathLength < bestPathLength)
                {
                    bestPathLength = ant.PathLength;
                    bestPathNodes = new List<PFANode>(ant.Path);
                    
                    // Convert node path to world positions
                    bestPath = new List<Vector3>();
                    foreach (var node in bestPathNodes)
                    {
                        bestPath.Add(node.WorldPosition);
                    }
                }
            }
        }
        
        /// <summary>
        /// Evaporate pheromones on all nodes
        /// </summary>
        private void EvaporatePheromones()
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        PFANode node = grid[x, y, z];
                        node.Pheromone *= (1 - parameters.Rho);
                        
                        // Ensure pheromone doesn't drop below initial value
                        if (node.Pheromone < parameters.InitialPheromone)
                        {
                            node.Pheromone = parameters.InitialPheromone;
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Deposit pheromones based on ant paths
        /// </summary>
        private void DepositPheromones()
        {
            foreach (var ant in ants)
            {
                ant.DepositPheromone(parameters.Q);
            }
        }
        
        /// <summary>
        /// Reset pheromone levels to initial value
        /// </summary>
        public void ResetPheromones()
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        grid[x, y, z].Pheromone = parameters.InitialPheromone;
                    }
                }
            }
            
            // Clear best path
            bestPathNodes.Clear();
            bestPath.Clear();
            bestPathLength = float.MaxValue;
            
            // Update visualization
            UpdatePathRenderer();
        }
        
        #region Visualization Methods
        
        /// <summary>
        /// Visualize all grid nodes
        /// </summary>
        private void VisualizeGridNodes()
        {
            // Clear previous visualization
            ClearVisualization();
            
            // Create visualization objects
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        PFANode node = grid[x, y, z];
                        
                        // Skip visualization for empty space if not needed
                        if (node.IsObstacle || parameters.VisualizeGrid)
                        {
                            GameObject nodeObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            nodeObj.transform.position = node.WorldPosition;
                            nodeObj.transform.localScale = Vector3.one * parameters.NodeSize * 0.9f;
                            nodeObj.transform.parent = transform;
                            nodeObj.name = $"Node_{x}_{y}_{z}";
                            
                            // Set color based on node type
                            Renderer renderer = nodeObj.GetComponent<Renderer>();
                            if (node.IsObstacle)
                            {
                                renderer.material.color = parameters.ObstacleColor;
                            }
                            else
                            {
                                renderer.material.color = parameters.NodeColor;
                            }
                            
                            visualizationObjects.Add(nodeObj);
                        }
                    }
                }
            }
            
            // Set visualization duration
            if (parameters.VisualizationDuration > 0)
            {
                StartCoroutine(HideVisualizationAfterDelay(parameters.VisualizationDuration));
            }
            
            // Update node colors for start and target
            UpdateNodeVisualization();
        }
        
        /// <summary>
        /// Update visualization for start and target nodes
        /// </summary>
        private void UpdateNodeVisualization()
        {
            foreach (var obj in visualizationObjects)
            {
                // Find the node corresponding to this visualization object
                PFANode node = GetNodeFromWorldPosition(obj.transform.position);
                
                if (node != null)
                {
                    Renderer renderer = obj.GetComponent<Renderer>();
                    
                    // Set color based on node type
                    if (node == startNode)
                    {
                        renderer.material.color = parameters.StartColor;
                    }
                    else if (node == targetNode)
                    {
                        renderer.material.color = parameters.TargetColor;
                    }
                    else if (node.IsObstacle)
                    {
                        renderer.material.color = parameters.ObstacleColor;
                    }
                    else
                    {
                        renderer.material.color = parameters.NodeColor;
                    }
                }
            }
        }
        
        /// <summary>
        /// Visualize the best path found
        /// </summary>
        private void VisualizeBestPath()
        {
            if (bestPath != null && bestPath.Count > 0)
            {
                UpdatePathRenderer();
            }
        }
        
        /// <summary>
        /// Update the path renderer with current best path
        /// </summary>
        private void UpdatePathRenderer()
        {
            if (bestPath == null || bestPath.Count <= 1)
            {
                pathRenderer.enabled = false;
                return;
            }
            
            pathRenderer.enabled = true;
            pathRenderer.positionCount = bestPath.Count;
            pathRenderer.SetPositions(bestPath.ToArray());
            pathRenderer.material.color = parameters.PathColor;
        }
        
        /// <summary>
        /// Clear all visualization objects
        /// </summary>
        private void ClearVisualization()
        {
            foreach (var obj in visualizationObjects)
            {
                Destroy(obj);
            }
            
            visualizationObjects.Clear();
        }
        
        /// <summary>
        /// Hide visualization after a delay
        /// </summary>
        private IEnumerator HideVisualizationAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            ClearVisualization();
        }
        
        #endregion
    }
}
