using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DragVision.Controls;
using DragVision.Plugin.Service;
using HalconDotNet;

namespace DragVision.Plugin
{
    public class PluginFactory
    {
        /// <summary>
        /// 当前流程节点
        /// </summary>
        public static FlowNode CurrentNode { get; set; } = null;

        /// <summary>
        /// 插件委托,用于插件服务执行完成后让视图进行显示
        /// </summary>
        public static Action< List<HObject>> PluginViewAction { get; set; } = null;

        /// <summary>
        /// 插件消息委托,用于插件服务执行完成后添加相应的日志
        /// </summary>
        public static Action<string> PluginMessageAction { get; set; } = null;

        /// <summary>
        /// 获取所有插件的类别和名称
        /// </summary>
        /// <returns></returns>
        public static List<PluginInfo> GetAllPluginCategoryAndName()
        {
            List<PluginInfo> pluginInfos = new List<PluginInfo>();

            // 获取当前程序集
            Assembly assembly = Assembly.GetExecutingAssembly();

            // 获取所有继承自BasePluginService的类型
            var pluginTypes = assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(BasePluginService)) && !t.IsAbstract);

            foreach (var type in pluginTypes)
            {
                // 获取Category和DisplayName特性
                var categoryAttr = type.GetCustomAttribute<CategoryAttribute>();
                var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();

                if (categoryAttr != null && displayNameAttr != null)
                {
                    pluginInfos.Add(new PluginInfo
                    {
                        Category = categoryAttr.Category,
                        Name = displayNameAttr.DisplayName
                    });
                }
            }

            return pluginInfos;
        }

        /// <summary>
        /// 根据流程节点获取插件服务
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        public static IPlugin GetPluginService(FlowNode node)
        {
            // 获取当前程序集
            Assembly assembly = Assembly.GetExecutingAssembly();

            // 获取所有继承自BasePluginService的类型
            var pluginTypes = assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(BasePluginService)) && !t.IsAbstract);

            foreach (var type in pluginTypes)
            {
                // 获取DisplayName特性
                var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();

                if (displayNameAttr != null && displayNameAttr.DisplayName == node.NodeName)
                {
                    // 创建实例
                    return (IPlugin)Activator.CreateInstance(type);
                }
            }

            return null;
        }
    }
}
