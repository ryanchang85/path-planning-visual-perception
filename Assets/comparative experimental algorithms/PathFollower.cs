using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IGAPathfinding
{
    public class PathFollower : MonoBehaviour
    {
        [Header("路径设置")]
        public IGAPathManager pathManager;
        public float moveSpeed = 5.0f;
        public float rotationSpeed = 10.0f;
        public float waypointDistanceThreshold = 0.5f;
        
        [Header("跟随设置")]
        public bool autoStart = false;
        public bool loopPath = false;
        public bool faceMovementDirection = true;
        
        private List<Vector3> currentPath;
        private int currentWaypointIndex = 0;
        private bool isFollowing = false;
        
        private void Start()
        {
            if (autoStart && pathManager != null)
            {
                // 注册最佳路径找到事件
                pathManager.OnBestPathFound += OnBestPathAvailable;
            }
        }
        
        private void OnDestroy()
        {
            if (pathManager != null)
            {
                pathManager.OnBestPathFound -= OnBestPathAvailable;
            }
        }
        
        /// <summary>
        /// 当最佳路径可用时开始跟随
        /// </summary>
        private void OnBestPathAvailable(PathChromosome bestPath)
        {
            if (pathManager != null)
            {
                SetPath(pathManager.GetFullPath(bestPath));
                StartFollowing();
            }
        }
        
        /// <summary>
        /// 设置要跟随的路径
        /// </summary>
        public void SetPath(List<Vector3> path)
        {
            currentPath = new List<Vector3>(path);
            currentWaypointIndex = 0;
        }
        
        /// <summary>
        /// 开始跟随路径
        /// </summary>
        public void StartFollowing()
        {
            if (currentPath == null || currentPath.Count == 0) return;
            
            isFollowing = true;
            currentWaypointIndex = 0;
        }
        
        /// <summary>
        /// 停止跟随路径
        /// </summary>
        public void StopFollowing()
        {
            isFollowing = false;
        }
        
        private void Update()
        {
            if (!isFollowing || currentPath == null || currentPath.Count <= currentWaypointIndex)
                return;
            
            // 移动到当前路点
            Vector3 targetPosition = currentPath[currentWaypointIndex];
            targetPosition.y = transform.position.y; // 保持Y轴不变
            
            // 移动
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            
            // 旋转面向移动方向
            if (faceMovementDirection)
            {
                Vector3 direction = (targetPosition - transform.position).normalized;
                if (direction.sqrMagnitude > 0.1f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
            }
            
            // 检查是否到达路点
            if (Vector3.Distance(transform.position, targetPosition) < waypointDistanceThreshold)
            {
                currentWaypointIndex++;
                
                // 检查是否到达路径终点
                if (currentWaypointIndex >= currentPath.Count)
                {
                    isFollowing = false;
                    
                    // 如果需要循环路径
                    if (loopPath && currentPath.Count > 0)
                    {
                        currentWaypointIndex = 0;
                        isFollowing = true;
                    }
                }
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            if (currentPath == null || currentPath.Count == 0) return;
            
            Gizmos.color = Color.cyan;
            for (int i = 0; i < currentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
            }
            
            Gizmos.color = Color.yellow;
            foreach (var waypoint in currentPath)
            {
                Gizmos.DrawSphere(waypoint, 0.3f);
            }
        }
    }
}
