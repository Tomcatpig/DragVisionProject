using System;
using System.Collections.Generic;

namespace DragVision.Controls
{
    /// <summary>
    /// 流程数据类，用于序列化和反序列化整个流程的信息
    /// </summary>
    public class FlowData
    {
        /// <summary>
        /// 流程名称
        /// </summary>
        public string FlowName { get; set; }
        
        /// <summary>
        /// 流程节点列表
        /// </summary>
        public List<FlowNodeData> Nodes { get; set; } = new List<FlowNodeData>();
        
        /// <summary>
        /// 连接信息列表
        /// </summary>
        public List<ConnectionData> Connections { get; set; } = new List<ConnectionData>();
    }
}