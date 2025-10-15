using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 路径记录器，记录漫游路径和对应的显著性得分
    /// </summary>
    [Serializable]
    public class PathRecord
    {
        public string pathName;
        public List<Vector3> waypoints = new List<Vector3>();
        public float totalSaliencyScore;
        public Dictionary<string, float> buildingScores = new Dictionary<string, float>();
        public float recordingTime;
    }
    
    public class PathRecorder : MonoBehaviour
    {
        [Header("引用")]
        public PathSaliencyEvaluator evaluator;
        public Transform pathSource; // 路径来源（如相机或角色）
        
        [Header("记录设置")]
        public float waypointInterval = 1f; // 记录路点的时间间隔
        public string defaultPathName = "路径";
        
        // 当前记录状态
        private bool isRecording = false;
        private PathRecord currentRecord;
        private float lastWaypointTime;
        
        // 存储所有记录
        public List<PathRecord> pathRecords = new List<PathRecord>();
        
        // 事件
        public event Action<PathRecord> OnPathRecorded;
        public event Action OnRecordingStarted;
        public event Action OnRecordingStopped;
        
        /// <summary>
        /// 开始记录路径
        /// </summary>
        public void StartRecording()
        {
            if (isRecording || evaluator == null || pathSource == null)
                return;
                
            isRecording = true;
            currentRecord = new PathRecord
            {
                pathName = $"{defaultPathName} {pathRecords.Count + 1}",
                recordingTime = Time.time
            };
            
            // 记录起始点
            currentRecord.waypoints.Add(pathSource.position);
            lastWaypointTime = Time.time;
            
            // 重置评估器
            evaluator.ResetEvaluation();
            
            OnRecordingStarted?.Invoke();
            Debug.Log("开始记录路径...");
        }
        
        /// <summary>
        /// 停止记录路径
        /// </summary>
        public void StopRecording()
        {
            if (!isRecording || currentRecord == null)
                return;
                
            isRecording = false;
            
            // 记录结束点
            currentRecord.waypoints.Add(pathSource.position);
            
            // 记录总得分
            currentRecord.totalSaliencyScore = evaluator.TotalAccumulatedScore;
            
            // 记录各建筑得分
            var buildingScores = evaluator.GetAllAccumulatedScores();
            foreach (var kvp in buildingScores)
            {
                currentRecord.buildingScores[kvp.Key.name] = kvp.Value;
            }
            
            // 记录总时间
            currentRecord.recordingTime = Time.time - currentRecord.recordingTime;
            
            // 保存记录
            pathRecords.Add(currentRecord);
            
            OnPathRecorded?.Invoke(currentRecord);
            OnRecordingStopped?.Invoke();
            
            Debug.Log($"路径记录完成 - 得分: {currentRecord.totalSaliencyScore:F4}");
        }
        
        /// <summary>
        /// 删除指定路径记录
        /// </summary>
        public void DeleteRecord(PathRecord record)
        {
            if (pathRecords.Contains(record))
            {
                pathRecords.Remove(record);
            }
        }
        
        /// <summary>
        /// 清空所有记录
        /// </summary>
        public void ClearAllRecords()
        {
            pathRecords.Clear();
        }
        
        /// <summary>
        /// 获取得分最高的路径
        /// </summary>
        public PathRecord GetHighestScorePath()
        {
            if (pathRecords.Count == 0)
                return null;
                
            PathRecord highest = pathRecords[0];
            foreach (var record in pathRecords)
            {
                if (record.totalSaliencyScore > highest.totalSaliencyScore)
                {
                    highest = record;
                }
            }
            
            return highest;
        }
        
        private void Update()
        {
            if (isRecording && pathSource != null)
            {
                // 定期记录路点
                if (Time.time - lastWaypointTime >= waypointInterval)
                {
                    currentRecord.waypoints.Add(pathSource.position);
                    lastWaypointTime = Time.time;
                }
            }
        }
        
        private void OnDrawGizmos()
        {
            // 绘制当前记录的路径
            if (isRecording && currentRecord != null && currentRecord.waypoints.Count > 1)
            {
                Gizmos.color = Color.green;
                for (int i = 0; i < currentRecord.waypoints.Count - 1; i++)
                {
                    Gizmos.DrawLine(currentRecord.waypoints[i], currentRecord.waypoints[i + 1]);
                }
            }
            
            // 绘制已保存的路径
            Gizmos.color = Color.blue;
            foreach (var record in pathRecords)
            {
                if (record.waypoints.Count > 1)
                {
                    for (int i = 0; i < record.waypoints.Count - 1; i++)
                    {
                        Gizmos.DrawLine(record.waypoints[i], record.waypoints[i + 1]);
                    }
                }
            }
        }
    }
}
