using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DragVision.Controls;
using DragVision.Plugin;
using DragVision.Shared.Extensions;
using DragVision.Shared.Models;
using HalconDotNet;
using System.Drawing.Drawing2D;
using System.Net;
using System.Xml.Linq;
using DragVision.Start.Dialog;
using DragVision.Shared.Helper;
using System.Text.Json;
using DragVision.Shared;
using System.IO;

namespace DragVision.Start
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        #region Drag and drop events for the toolbox
        /// <summary>
        /// Handles the ItemDrag event of the treeView1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ItemDragEventArgs"/> instance containing the event data.</param>
        private void treeView1_ItemDrag(object sender, ItemDragEventArgs e)
        {
            var node = e.Item as TreeNode;
            // Only allow dragging when the node is not null and not a root node
            // The Parent of the root node is null, and ensure the node is not a root node (root node Level is 0)
            if (node != null && node.Parent != null && node.Level > 0)
            {
                DoDragDrop(e.Item, DragDropEffects.Move);
            }
        }

        /// <summary>
        /// Handles the DragEnter event of the panelFlow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        private void panelFlow_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TreeNode)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        /// <summary>
        /// Handles the DragDrop event of the panelFlow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        private void panelFlow_DragDrop(object sender, DragEventArgs e)
        {
            // Check if a tab is selected
            if (tabControl1.SelectedTab == null)
            {
                MessageBox.Show("Please select a process tab before adding nodes.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the selected tab exists in flowDic
            if (!flowDic.ContainsKey(tabControl1.SelectedTab))
            {
                MessageBox.Show("The selected process tab is not initialized correctly.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var item = e.Data.GetData(typeof(TreeNode)) as TreeNode;
            FlowNode flowNode = new FlowNode();
            flowNode.FlowNodeName = item.Text;
            flowNode.NodeName = item.Text;  // Set NodeName to match plugin service
            
            // 初始化对应的参数类实例
            flowNode.InitializeParamInterface(item.Text);
            
            var panel = sender as MyPanel;
            flowNode.Location = panel.PointToClient(new Point(e.X, e.Y));

            RegisterMouseEventHandlerHelper.RegisterMouseEventHandler(
                flowNode,
                flowNode_MouseDown,
                MouseEventType.MouseDown
            );

            RegisterMouseEventHandlerHelper.RegisterMouseEventHandler(
                flowNode,
                flowNode_MouseMove,
                MouseEventType.MouseMove
            );

            flowNode.NodeLinkStartClick += FlowNode_NodeLinkStartClick; // Node link start event
            flowNode.NodeLinkEndClick += FlowNode_NodeLinkEndClick; // Node link end event
            flowNode.MouseDoubleClick += FlowNode_MouseDoubleClick; // Node double click event
            flowNode.DeleNode_Click += FlowNode_DeleNode_Click; // Node delete event
            flowNode.DeleInputLink_Click += FlowNode_DeleInputLink_Click; // Node input link delete event
            flowNode.DeleOutputLink_Click += FlowNode_DeleOutputLink_Click; // Node output link delete event

            flowDic[tabControl1.SelectedTab].Add(flowNode); // Add node to the current process tab's value
            panel.Controls.Add(flowNode);
        }

        #endregion





        #region Node double click event
        /// <summary>
        /// Handles the MouseDoubleClick event of the FlowNode control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void FlowNode_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            var node = sender as FlowNode;
            if (node != null)
            {
                // Get the corresponding plugin service and open the configuration window
                var pluginService = PluginFactory.GetPluginService(node);
                if (pluginService != null)
                {
                    pluginService.ShowPluginWindow(node);

                    // Pass data between connected nodes
                    if (node.OutputPathInfos.Count > 0)
                    {
                        foreach (var pathInfo in node.OutputPathInfos)
                        {
                            pathInfo.EndNode.InputParam = node.OutputParam;
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Plugin service for {node.NodeName} not found", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        #endregion


        #region Node delete event
        /// <summary>
        /// Handles the Click event of the FlowNode delete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FlowNode_DeleNode_Click(object? sender, EventArgs e)
        {
            var dialogResult = MessageBox.Show("Are you sure you want to delete this node?", "Confirm", MessageBoxButtons.OKCancel);
            if (dialogResult == DialogResult.OK)
            {
                var node = sender as FlowNode;
                DeleteNodeInputLink(node);
                DeleteNodeOutputLink(node);
                flowDic[tabControl1.SelectedTab].Remove(node);
                var nodePanel = node.Parent as MyPanel;
                nodePanel.Controls.Remove(node);
            }
        }

        #endregion


        #region Node input link delete event

        /// <summary>
        /// Deletes the input link of a node.
        /// </summary>
        /// <param name="node">The node.</param>
        private void DeleteNodeInputLink(FlowNode node)
        {
            if (node != null)
            {
                if (node.InputPathInfo != null)
                {
                    // Delete connection information
                    node.InputPathInfo.StartNode.OutputPathInfos.Remove(node.InputPathInfo);
                    node.InputPathInfo = null;
                    var nodePanel = node.Parent as MyPanel;
                    nodePanel.Invalidate();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the FlowNode input link delete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FlowNode_DeleInputLink_Click(object? sender, EventArgs e)
        {
            var node = sender as FlowNode;

            DeleteNodeInputLink(node);
        }

        #endregion

        #region Node output link delete event
        /// <summary>
        /// Deletes the output link of a node.
        /// </summary>
        /// <param name="node">The node.</param>
        private void DeleteNodeOutputLink(FlowNode node)
        {
            if (node != null)
            {
                if (node.OutputPathInfos.Count > 0)
                {
                    // Delete connection information
                    foreach (var pathInfo in node.OutputPathInfos)
                    {
                        pathInfo.EndNode.InputPathInfo = null;
                    }
                    node.OutputPathInfos.Clear();
                    var nodePanel = node.Parent as MyPanel;
                    nodePanel.Invalidate();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the FlowNode output link delete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FlowNode_DeleOutputLink_Click(object? sender, EventArgs e)
        {
            var node = sender as FlowNode;
            DeleteNodeOutputLink(node);
        }

        #endregion


        private bool isLink = false;

        private ConnectPathInfo currentLinkInfo = null;

        // private List<FlowNode> flowNodeList = new List<FlowNode>();

        /// <summary>
        /// Stores current process information, node collection information, thread-safe ordered dictionary.
        /// </summary>
        private OrderedSafeDictionary<TabPage, List<FlowNode>> flowDic =
            new OrderedSafeDictionary<TabPage, List<FlowNode>>();

        #region  Connection between nodes

        /// <summary>
        /// Handles the NodeLinkStartClick event of the FlowNode control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void FlowNode_NodeLinkStartClick(object? sender, MouseEventArgs e)
        {
            var panel = sender as Panel;
            var node = GetParentFlowNode(panel);
            currentLinkInfo = new ConnectPathInfo();
            if (node != null)
            {
                node.IsConnetorVisible = true;
                currentLinkInfo.StartNode = node;
                var flowPanel = node.Parent as MyPanel;
                var contentPanel = panel.Parent as Panel;
                int x = panel.Left + panel.Width / 2;
                int y = panel.Top + panel.Height;
                currentLinkInfo.StartPoint = flowPanel.PointToClient(
                    contentPanel.PointToScreen(new Point(x, y))
                );
                isLink = true;
            }
        }

        /// <summary>
        /// Handles the NodeLinkEndClick event of the FlowNode control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void FlowNode_NodeLinkEndClick(object? sender, MouseEventArgs e)
        {
            var panel = sender as Panel;
            var endNode = GetParentFlowNode(panel);
            if (endNode != null && endNode != currentLinkInfo.StartNode && isLink)
            {
                endNode.IsConnetorVisible = true;
                currentLinkInfo.EndNode = endNode;
                var flowPanel = endNode.Parent as MyPanel;
                var contentPanel = panel.Parent as Panel;
                int x = panel.Left + panel.Width / 2; // Get the center point of the bottom of the panel
                int y = panel.Top; // e.Top is the distance from the top of the panel to the top of the connector
                currentLinkInfo.EndPoint = flowPanel.PointToClient(
                    contentPanel.PointToScreen(new Point(x, y)) // Convert the connector's top-left point on the panel to screen coordinates, then convert to flowPanel coordinates
                );
                currentLinkInfo.StartNode.OutputPathInfos.Add(currentLinkInfo);
                currentLinkInfo.EndNode.InputPathInfo = currentLinkInfo;

                // Pass data from the start node's output parameter to the end node's input parameter
                currentLinkInfo.EndNode.InputParam = currentLinkInfo.StartNode.OutputParam;

                // Record the connected node information
                //flowNodeList.Add(currentLinkInfo.StartNode);



                // Redraw by calling Invalidate on Mypanel's Paint event
                flowPanel.Invalidate();
            }
            else
            {
                isLink = false;
                currentLinkInfo.StartNode.IsConnetorVisible = false;
                currentLinkInfo = null;
            }
        }

        #endregion


        #region Process node redraw events

        /// <summary>
        /// Handles the Paint event of the panelFlow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PaintEventArgs"/> instance containing the event data.</param>
        private void panelFlow_Paint(object? sender, PaintEventArgs e)
        {
            base.OnPaint(e);
            if (tabControl1.SelectedTab == null)
            {
                return;
            }
            if (flowDic[tabControl1.SelectedTab].Count > 0)
            {
                foreach (var item in flowDic[tabControl1.SelectedTab])
                {
                    if (item.OutputPathInfos.Count > 0)
                    {
                        foreach (var pathInfo in item.OutputPathInfos)
                        {
                            PointLinkToPathHelper.DrawPath(pathInfo.StartPoint, pathInfo.EndPoint, e, flowDic[tabControl1.SelectedTab]);
                        }
                    }
                }
            }
        }




        #endregion


        #region Node movement within the process
        /// <summary>
        /// Handles the MouseDown event of the flow node control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void flowNode_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var control = sender as Control;

                if (control != null)
                {
                    control.Capture = true;
                }
            }
        }

        /// <summary>
        /// Gets the parent flow node.
        /// </summary>
        /// <param name="control">The control.</param>
        /// <returns>The parent flow node.</returns>
        private FlowNode GetParentFlowNode(Control control)
        {
            if (control.Parent is FlowNode)
            {
                return control.Parent as FlowNode;
            }
            else
            {
                return GetParentFlowNode(control.Parent);
            }
        }

        /// <summary>
        /// Handles the MouseMove event of the flow node control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void flowNode_MouseMove(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var control = sender as Control;
                var node = GetParentFlowNode(control);

                if (node != null)
                {
                    SetNodeNewPosion(node, control, e); // Set the new position of the node

                    // Change the position of the connection line when the current node's input/output nodes move
                    SetNodeLinkNewPosion(node);

                    // Set the position of the node's connection lines
                    SetNodeLinkNewPosion(node);
                }
            }
        }

        /// <summary>
        /// Sets the new position of the process node.
        /// </summary>
        /// <param name="node">The current process node.</param>
        /// <param name="control">The control.</param>
        /// <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        private void SetNodeNewPosion(FlowNode node, Control control, MouseEventArgs e)
        {
            var panel = node.Parent as MyPanel;
            node.Left += e.X - control.Width / 2;

            if (node.Left < 0)
                node.Left = 0;
            if (node.Left > panel.Width - node.Width)
                node.Left = panel.Width - node.Width;
            node.Top += e.Y - control.Height / 2;

            if (node.Top < 0)
                node.Top = 0;

            if (node.Top > panel.Height - node.Height)
                node.Top = panel.Height - node.Height;
        }

        /// <summary>
        /// Sets the new position of the node's connection lines.
        /// </summary>
        /// <param name="node">The current process node.</param>
        private void SetNodeLinkNewPosion(FlowNode node)
        {
            var nodePanel = node.Parent as MyPanel;
            if (node.InputPathInfo != null) // If the current node has an input path, change the end point of the path
            {
                // Get the screen coordinates of the top connector
                var endPointFromScreen = node.GetTopConnectorScreenPoint();

                // Convert the screen coordinates of the top connector to nodePanel coordinates
                var endPoint = nodePanel.PointToClient(endPointFromScreen);

                node.InputPathInfo.EndPoint = endPoint;
            }
            if (node.OutputPathInfos.Count > 0) // If the current node has output paths, change the start points of the paths
            {
                foreach (var outputInfo in node.OutputPathInfos)
                {
                    // Get the screen coordinates of the bottom connector
                    var startPointFromScreen = node.GetBottomConnectorScreenPoint();

                    // Convert the screen coordinates of the bottom connector to nodePanel coordinates
                    var startPoint = nodePanel.PointToClient(startPointFromScreen);
                    outputInfo.StartPoint = startPoint;
                }
            }

            // Redraw
            nodePanel.Invalidate();
        }

        #endregion





        #region Form load event
        /// <summary>
        /// Handles the Load event of the FormMain control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FormMain_Load(object sender, EventArgs e)
        {
            // Clear all nodes
            treeView1.Nodes.Clear();

            // Get plugins
            var pluginInfos = PluginFactory.GetAllPluginCategoryAndName();
            var dic = pluginInfos.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.Select(p => p.Name).ToList());
            var rootNodeNames = dic.Keys.ToList();

            // Add categories to the tree view, and add plugins under each category as child nodes
            foreach (var rootNodeName in rootNodeNames)
            {
                TreeNode treeNode = new TreeNode(rootNodeName);
                treeView1.Nodes.Add(treeNode);

                foreach (var childNodeName in dic[rootNodeName])
                {
                    TreeNode childNode = new TreeNode(childNodeName) { ImageIndex=1};
                    treeNode.Nodes.Add(childNode);
                }
            }

            tabControl1.Controls.Clear(); // Clear all tabs
            tabControl1.ContextMenuStrip = contextMenuStrip1; // Set the context menu for the tab control

            PluginFactory.PluginViewAction += PluginFactory_PluginViewAction;

            PluginFactory.PluginMessageAction += PluginFactory_PluginMessageAction;

            dgvLog.AutoGenerateColumns = false;
        }

        #endregion

        #region Add process event
      
        /// <summary>
        /// Handles the Click event of the btnAddFlow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnAddFlow_Click(object sender, EventArgs e)
        { 
            FrmAddFow frmAddFow = new FrmAddFow();
            var dialogResult = frmAddFow.ShowDialog();
            
            if (dialogResult == DialogResult.OK)
            {
                // Get the Tag value
                string pageName = frmAddFow.Tag?.ToString();
                
                // Show for display
                if (string.IsNullOrWhiteSpace(pageName))
                {
                    MessageBox.Show("Please enter the name of the process to create", "Prompt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               
                TabPage tabPage = new TabPage(pageName);
                MyPanel myPanel = new MyPanel();
                myPanel.Dock = DockStyle.Fill;
                myPanel.DragEnter += panelFlow_DragEnter;
                myPanel.DragDrop += panelFlow_DragDrop;
                myPanel.Paint += panelFlow_Paint;
                myPanel.AllowDrop = true;
                tabPage.Controls.Add(myPanel);
                //tabPage.ContextMenuStrip = contextMenuStrip1;

                flowDic.Add(tabPage, new List<FlowNode>());

                tabControl1.TabPages.Add(tabPage);
                // 确保tabControl1.SelectedTab指向新添加的TabPage
                tabControl1.SelectedTab = tabPage;
            }
        }

        #endregion

        #region Process delete event
        /// <summary>
        /// Handles the Click event of the menuItem_DeleteFlow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void menuItem_DeleteFlow_Click(object sender, EventArgs e)
        {
            var selectedPage = tabControl1.SelectedTab;
            var result = MessageBox.Show("Are you sure you want to delete the current process?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                flowDic.Remove(selectedPage);
                tabControl1.Controls.Remove(selectedPage);
            }
        }
        #endregion


        #region Plugin delegate, display the result object in the image
        /// <summary>
        /// Handles the PluginViewAction event of the PluginFactory control.
        /// </summary>
        /// <param name="hobjectList">The list of HObject.</param>
        private void PluginFactory_PluginViewAction(List<HObject> hobjectList)
        {
            halconDisplayControl1.GetHWindow().ClearWindow();
            HOperatorSet.SetColor(halconDisplayControl1.GetHWindow(), "red");
           if(hobjectList!=null&& hobjectList.Count>0)
            {
                foreach (var hObject in hobjectList)
                {
                    halconDisplayControl1.DisplayImage(hObject);
                }
            }
           
        }
        #endregion


        #region Plugin delegate, log messages after processing is complete
        /// <summary>
        /// The list of log models.
        /// </summary>
        private List<LogModel> logList = new List<LogModel>();

        /// <summary>
        /// Handles the PluginMessageAction event of the PluginFactory control.
        /// </summary>
        /// <param name="message">The message.</param>
        private void PluginFactory_PluginMessageAction(string message)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            logList.Add(new LogModel() { Time = currentTime, Message = message });
            dgvLog.DataSource = null;
            dgvLog.DataSource = logList;
        }
        #endregion

        #region Save and load flow methods
        /// <summary>
        /// 保存当前流程到文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private void SaveFlow(string filePath)
        {
            var flowData = new FlowData
            {
                FlowName = tabControl1.SelectedTab?.Text ?? "Unnamed Flow"
            };

            if (tabControl1.SelectedTab != null && flowDic.ContainsKey(tabControl1.SelectedTab))
            {
                foreach (var node in flowDic[tabControl1.SelectedTab])
                {
                    var nodeData = new FlowNodeData
                    {
                        NodeId = node.NodeId.ToString(),
                        NodeName = node.NodeName,
                        XPosition = node.Location.X.ToString(),
                        YPosition = node.Location.Y.ToString(),
                        Parameters = node.Parameters, // 假设FlowNode类有一个Parameters属性来存储节点参数
                        ParamInterface = node.ParamInterface // 添加ParamInterface属性
                    };
                    flowData.Nodes.Add(nodeData);
                }

                // 保存连接信息
                if (tabControl1.SelectedTab != null && flowDic.ContainsKey(tabControl1.SelectedTab))
                {
                    foreach (var node in flowDic[tabControl1.SelectedTab])
                    {
                        if (node.OutputPathInfos != null)
                        {
                            foreach (var pathInfo in node.OutputPathInfos)
                            {
                                var connectionData = new ConnectionData
                                {
                                    StartNodeId = pathInfo.StartNode?.NodeId.ToString() ?? string.Empty,
                        EndNodeId = pathInfo.EndNode?.NodeId.ToString() ?? string.Empty
                                };
                                flowData.Connections.Add(connectionData);
                            }
                        }
                    }
                }
            }

            // 序列化flowData到JSON文件
            var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
            options.Converters.Add(new DragVision.Controls.ParamInterfaceConverter());
            var json = System.Text.Json.JsonSerializer.Serialize(flowData, options);
            System.IO.File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// 从文件加载流程
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private void LoadFlow(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                MessageBox.Show("指定的文件不存在。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 如果没有选中的标签页，则选择第一个标签页
            if (tabControl1.SelectedTab == null && tabControl1.TabPages.Count > 0)
            {
                tabControl1.SelectedTab = tabControl1.TabPages[0];
            }

            // 如果仍然没有选中的标签页，则创建一个新的标签页
            if (tabControl1.SelectedTab == null)
            {
                TabPage newTabPage = new TabPage("导入的流程");
                MyPanel myPanel = new MyPanel();
                myPanel.Dock = DockStyle.Fill;
                myPanel.DragEnter += panelFlow_DragEnter;
                myPanel.DragDrop += panelFlow_DragDrop;
                myPanel.Paint += panelFlow_Paint;
                myPanel.AllowDrop = true;
                newTabPage.Controls.Add(myPanel);
                flowDic.Add(newTabPage, new List<FlowNode>());
                tabControl1.TabPages.Add(newTabPage);
                tabControl1.SelectedTab = newTabPage;
            }

            try
            {
                var json = System.IO.File.ReadAllText(filePath);
                var options = new System.Text.Json.JsonSerializerOptions();
                options.Converters.Add(new DragVision.Controls.ParamInterfaceConverter());
                var flowData = System.Text.Json.JsonSerializer.Deserialize<FlowData>(json, options);

                // 清除当前流程
                if (tabControl1.SelectedTab != null && flowDic.ContainsKey(tabControl1.SelectedTab))
                {
                    flowDic[tabControl1.SelectedTab].Clear();
                    var panel = tabControl1.SelectedTab.Controls[0] as MyPanel;
                    panel?.Controls.Clear();
                }

                // 创建新节点
                var nodeMap = new System.Collections.Generic.Dictionary<string, FlowNode>();
                if (flowData.Nodes != null)
                {
                    foreach (var nodeData in flowData.Nodes)
                    {
                        var flowNode = new FlowNode
                        {
                            NodeName = nodeData.NodeName,
                            FlowNodeName = nodeData.NodeName
                        };
                        
                        // Parse NodeId from string to int
                        if (int.TryParse(nodeData.NodeId, out int parsedNodeId))
                        {
                            flowNode.NodeId = parsedNodeId;
                        }
                        
                        if (int.TryParse(nodeData.XPosition, out int x) && int.TryParse(nodeData.YPosition, out int y))
                        {
                            flowNode.Location = new Point(x, y);
                        }
                        
                        // 设置节点参数
                        if (nodeData.Parameters != null)
                        {
                            flowNode.Parameters = nodeData.Parameters;
                        }
                        
                        // 设置节点参数接口对象
                        if (nodeData.ParamInterface != null)
                        {
                            flowNode.ParamInterface = nodeData.ParamInterface;
                        }

                        // 注册事件处理器
                        RegisterMouseEventHandlerHelper.RegisterMouseEventHandler(
                            flowNode,
                            flowNode_MouseDown,
                            MouseEventType.MouseDown
                        );

                        RegisterMouseEventHandlerHelper.RegisterMouseEventHandler(
                            flowNode,
                            flowNode_MouseMove,
                            MouseEventType.MouseMove
                        );

                        flowNode.NodeLinkStartClick += FlowNode_NodeLinkStartClick;
                        flowNode.NodeLinkEndClick += FlowNode_NodeLinkEndClick;
                        flowNode.MouseDoubleClick += FlowNode_MouseDoubleClick;
                        flowNode.DeleNode_Click += FlowNode_DeleNode_Click;
                        flowNode.DeleInputLink_Click += FlowNode_DeleInputLink_Click;
                        flowNode.DeleOutputLink_Click += FlowNode_DeleOutputLink_Click;

                        // 添加到流程字典和面板
                        if (tabControl1.SelectedTab != null && flowDic.ContainsKey(tabControl1.SelectedTab))
                        {
                            flowDic[tabControl1.SelectedTab].Add(flowNode);
                            var panel = tabControl1.SelectedTab.Controls[0] as MyPanel;
                            panel?.Controls.Add(flowNode);
                        }

                        nodeMap[flowNode.NodeId.ToString()] = flowNode;
                    }
                }

                // 重新创建连接
                if (flowData.Connections != null)
                {
                    foreach (var connectionData in flowData.Connections)
                    {
                        if (nodeMap.ContainsKey(connectionData.StartNodeId) && nodeMap.ContainsKey(connectionData.EndNodeId))
                        {
                            var startNode = nodeMap[connectionData.StartNodeId];
                            var endNode = nodeMap[connectionData.EndNodeId];

                            // 获取屏幕坐标
                            var startPointScreen = startNode.GetBottomConnectorScreenPoint();
                            var endPointScreen = endNode.GetTopConnectorScreenPoint();

                            // 转换为MyPanel坐标
                            var panel = tabControl1.SelectedTab.Controls[0] as MyPanel;
                            var startPoint = panel.PointToClient(startPointScreen);
                            var endPoint = panel.PointToClient(endPointScreen);

                            var pathInfo = new ConnectPathInfo
                            {
                                StartNode = startNode,
                                EndNode = endNode,
                                StartPoint = startPoint,
                                EndPoint = endPoint
                            };

                            startNode.OutputPathInfos.Add(pathInfo);
                            endNode.InputPathInfo = pathInfo;

                            // 传递数据
                            endNode.InputParam = startNode.OutputParam;
                        }
                    }
                }

                // 重绘面板
                if (tabControl1.SelectedTab != null)
                {
                    var panel = tabControl1.SelectedTab.Controls[0] as MyPanel;
                    panel?.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载流程时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the import flow button.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON文件|*.json",
                Title = "导入方案"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadFlow(openFileDialog.FileName);
                MessageBox.Show("方案导入成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #region Menu event handlers for save and load
        /// <summary>
        /// Handles the Click event of the save flow menu item.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void menuItem_SaveFlow_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == null)
            {
                MessageBox.Show("请选择一个流程标签页。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON文件|*.json",
                Title = "保存流程",
                FileName = $"{tabControl1.SelectedTab.Text}.json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                SaveFlow(saveFileDialog.FileName);
                MessageBox.Show("流程保存成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles the Click event of the load flow menu item.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void menuItem_LoadFlow_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON文件|*.json",
                Title = "加载流程"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadFlow(openFileDialog.FileName);
                MessageBox.Show("流程加载成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the export flow button.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == null)
            {
                MessageBox.Show("请选择一个流程标签页。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON文件|*.json",
                Title = "导出方案",
                FileName = $"{tabControl1.SelectedTab.Text}.json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                SaveFlow(saveFileDialog.FileName);
                MessageBox.Show("方案导出成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
