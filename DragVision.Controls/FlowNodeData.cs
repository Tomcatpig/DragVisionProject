
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DragVision.Controls
{
    /// <summary>
    /// 流程节点数据类，用于序列化和反序列化流程节点信息
    /// </summary>
    public class FlowNodeData 
    { 
        /// <summary>
        /// 构造函数，初始化Parameters属性
        /// </summary>
        public FlowNodeData()
        {
            Parameters = new Dictionary<string, object>();
        }

        /// <summary>
        /// 节点ID
        /// </summary>
        public string NodeId { get; set; }
        
        /// <summary>
        /// 节点名称
        /// </summary>
        public string NodeName { get; set; }  
        
        /// <summary>
        /// 节点X坐标
        /// </summary>
        public string XPosition { get; set; }
        
        /// <summary>
        /// 节点Y坐标
        /// </summary>
        public string YPosition { get; set; }
        
        /// <summary>
        /// 节点参数
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; }
        
        /// <summary>
        /// 节点参数接口对象
        /// </summary>
        [JsonConverter(typeof(DragVision.Controls.ParamInterfaceConverter))]
        public ParamInterface ParamInterface { get; set; }
    }
}