using UnityEngine;

namespace PotentialFieldACO
{
    public class PFANode
    {
        public Vector3 WorldPosition;
        public bool IsObstacle;
        public float Pheromone;
        public float Heuristic;
        public float PotentialFieldValue;
        
        // Grid coordinates
        public int X;
        public int Y;
        public int Z;
        
        // For path reconstruction
        public PFANode Parent;
        
        public PFANode(Vector3 worldPosition, int x, int y, int z, bool isObstacle)
        {
            WorldPosition = worldPosition;
            X = x;
            Y = y;
            Z = z;
            IsObstacle = isObstacle;
            Pheromone = 0;
            Heuristic = 0;
            PotentialFieldValue = 0;
            Parent = null;
        }
        
        /// <summary>
        /// Calculate the potential field value for this node
        /// </summary>
        /// <param name="targetPosition">Target position (attraction source)</param>
        /// <param name="obstacles">List of obstacle nodes</param>
        /// <param name="parameters">PFA parameters</param>
        public void CalculatePotentialField(Vector3 targetPosition, PFANode[] obstacles, PFAParameters parameters)
        {
            // Reset potential field value
            PotentialFieldValue = 0;
            
            // If this is an obstacle, potential is not calculated
            if (IsObstacle)
                return;
            
            // Calculate attraction force from target
            float distanceToTarget = Vector3.Distance(WorldPosition, targetPosition);
            float attraction = parameters.AttractionCoefficient * distanceToTarget;
            
            // Calculate repulsion force from obstacles
            float repulsion = 0;
            
            foreach (var obstacle in obstacles)
            {
                float distanceToObstacle = Vector3.Distance(WorldPosition, obstacle.WorldPosition);
                
                // Only consider obstacles within influence radius
                if (distanceToObstacle < parameters.ObstacleInfluenceRadius && distanceToObstacle > 0.001f)
                {
                    // Repulsion force is inversely proportional to distance
                    float obstacleRepulsion = (1 / distanceToObstacle - 1 / parameters.ObstacleInfluenceRadius) *
                                             (1 / distanceToObstacle * distanceToObstacle) *
                                             parameters.RepulsionCoefficient;
                    
                    repulsion += obstacleRepulsion;
                }
            }
            
            // Total potential field value (attraction + repulsion)
            PotentialFieldValue = attraction + repulsion;
        }
        
        /// <summary>
        /// Calculate heuristic value based on distance and potential field
        /// </summary>
        /// <param name="targetPosition">Target position</param>
        /// <param name="parameters">PFA parameters</param>
        public void CalculateHeuristic(Vector3 targetPosition, PFAParameters parameters)
        {
            float distance = Vector3.Distance(WorldPosition, targetPosition);
            
            // Avoid division by zero
            if (distance < 0.001f)
            {
                Heuristic = 0;
                return;
            }
            
            // Basic heuristic is inverse distance to target
            float distanceHeuristic = 1 / distance;
            
            // If potential field weight is 0, we only use distance heuristic
            if (parameters.PotentialFieldWeight <= 0)
            {
                Heuristic = distanceHeuristic;
                return;
            }
            
            // Calculate potential-based heuristic (lower potential is better)
            float potentialHeuristic = 0;
            if (PotentialFieldValue > 0.001f)
            {
                potentialHeuristic = 1 / PotentialFieldValue;
            }
            else
            {
                potentialHeuristic = float.MaxValue;
            }
            
            // Combine heuristics using potential field weight
            Heuristic = (1 - parameters.PotentialFieldWeight) * distanceHeuristic + 
                       parameters.PotentialFieldWeight * potentialHeuristic;
        }
    }
}
