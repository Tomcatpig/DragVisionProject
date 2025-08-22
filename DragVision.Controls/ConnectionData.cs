using System;

namespace DragVision.Controls
{
    /// <summary>
    /// 连接数据类，用于序列化和反序列化节点之间的连接信息
    /// </summary>
    public class ConnectionData
    {
        /// <summary>
        /// 起始节点ID
        /// </summary>
        public string StartNodeId { get; set; }
        
        /// <summary>
        /// 结束节点ID
        /// </summary>
        public string EndNodeId { get; set; }
    }
}