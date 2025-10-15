using UnityEngine;

namespace AestheticPathfinding
{
    /// <summary>
    /// 地标类，表示建筑群落中具有美学价值的重要建筑
    /// </summary>
    [System.Serializable]
    public class Landmark
    {
        [Tooltip("地标对象")]
        public GameObject landmarkObject;
        
        [Tooltip("地标的重要性权重（0-1）")]
        [Range(0, 1)]
        public float importanceWeight = 1.0f;
        
        [Tooltip("是否使用特定的观察点（而非建筑最高点）")]
        public bool useSpecificPoint;
        
        [Tooltip("如果使用特定观察点，设置该点")]
        public Vector3 viewPoint;
    }
}
