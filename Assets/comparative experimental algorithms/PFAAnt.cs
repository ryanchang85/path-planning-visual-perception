using System;
using System.Collections.Generic;
using UnityEngine;

namespace PotentialFieldACO
{
    public class PFAAnt
    {
        public List<PFANode> Path { get; private set; }
        public float PathLength { get; private set; }
        public bool ReachedTarget { get; private set; }
        
        private PFANode startNode;
        private PFANode targetNode;
        private PFANode currentNode;
        private HashSet<PFANode> visitedNodes;
        private PFANode[,,] grid;
        private int gridSizeX;
        private int gridSizeY;
        private int gridSizeZ;
        
        public PFAAnt(PFANode startNode, PFANode targetNode, PFANode[,,] grid, int sizeX, int sizeY, int sizeZ)
        {
            this.startNode = startNode;
            this.targetNode = targetNode;
            this.grid = grid;
            this.gridSizeX = sizeX;
            this.gridSizeY = sizeY;
            this.gridSizeZ = sizeZ;
            
            Path = new List<PFANode>();
            visitedNodes = new HashSet<PFANode>();
            PathLength = 0;
            ReachedTarget = false;
            
            Initialize();
        }
        
        private void Initialize()
        {
            if (startNode != null && !startNode.IsObstacle)
            {
                currentNode = startNode;
                Path.Add(currentNode);
                visitedNodes.Add(currentNode);
            }
        }
        
        /// <summary>
        /// Move the ant one step towards the target
        /// </summary>
        /// <param name="parameters">PFA parameters</param>
        /// <returns>True if movement was successful</returns>
        public bool Move(PFAParameters parameters)
        {
            // Check if we've already reached the target
            if (currentNode == targetNode)
            {
                ReachedTarget = true;
                return false;
            }
            
            // Get valid neighbors
            List<PFANode> neighbors = GetValidNeighbors();
            
            if (neighbors.Count == 0)
                return false; // No valid moves
            
            // Select next node based on pheromone and heuristic information
            PFANode nextNode = SelectNextNode(neighbors, parameters);
            
            if (nextNode == null)
                return false;
            
            // Update path
            Path.Add(nextNode);
            visitedNodes.Add(nextNode);
            
            // Update path length
            PathLength += Vector3.Distance(currentNode.WorldPosition, nextNode.WorldPosition);
            
            // Update current node
            currentNode = nextNode;
            
            // Check if we've reached the target
            if (currentNode == targetNode)
            {
                ReachedTarget = true;
            }
            
            return true;
        }
        
        /// <summary>
        /// Get all valid neighboring nodes
        /// </summary>
        private List<PFANode> GetValidNeighbors()
        {
            List<PFANode> neighbors = new List<PFANode>();
            
            // Check all 26 possible neighbors in 3D grid (excluding self)
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        // Skip current node
                        if (x == 0 && y == 0 && z == 0)
                            continue;
                            
                        int checkX = currentNode.X + x;
                        int checkY = currentNode.Y + y;
                        int checkZ = currentNode.Z + z;
                        
                        // Check if within grid bounds
                        if (checkX >= 0 && checkX < gridSizeX &&
                            checkY >= 0 && checkY < gridSizeY &&
                            checkZ >= 0 && checkZ < gridSizeZ)
                        {
                            PFANode neighbor = grid[checkX, checkY, checkZ];
                            
                            // Check if node is valid (not obstacle and not visited)
                            if (!neighbor.IsObstacle && !visitedNodes.Contains(neighbor))
                            {
                                neighbors.Add(neighbor);
                            }
                        }
                    }
                }
            }
            
            return neighbors;
        }
        
        /// <summary>
        /// Select next node using the ACO probability formula
        /// </summary>
        private PFANode SelectNextNode(List<PFANode> neighbors, PFAParameters parameters)
        {
            // Calculate total probability denominator
            float total = 0;
            foreach (var neighbor in neighbors)
            {
                total += Mathf.Pow(neighbor.Pheromone, parameters.Alpha) * 
                         Mathf.Pow(neighbor.Heuristic, parameters.Beta);
            }
            
            // If total is zero, select randomly
            if (total <= 0)
            {
                return neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
            }
            
            // Calculate probabilities for each neighbor
            float[] probabilities = new float[neighbors.Count];
            for (int i = 0; i < neighbors.Count; i++)
            {
                probabilities[i] = (Mathf.Pow(neighbors[i].Pheromone, parameters.Alpha) * 
                                   Mathf.Pow(neighbors[i].Heuristic, parameters.Beta)) / total;
            }
            
            // Select node based on probabilities
            float randomValue = UnityEngine.Random.Range(0f, 1f);
            float cumulativeProbability = 0f;
            
            for (int i = 0; i < neighbors.Count; i++)
            {
                cumulativeProbability += probabilities[i];
                if (randomValue <= cumulativeProbability)
                {
                    return neighbors[i];
                }
            }
            
            // Fallback in case of floating point error
            return neighbors[neighbors.Count - 1];
        }
        
        /// <summary>
        /// Deposit pheromone along the path
        /// </summary>
        public void DepositPheromone(float Q)
        {
            // Only deposit if path is valid and reached target
            if (PathLength <= 0 || !ReachedTarget)
                return;
                
            float pheromoneToDeposit = Q / PathLength;
            
            foreach (var node in Path)
            {
                node.Pheromone += pheromoneToDeposit;
            }
        }
    }
}
