using Blo;
using Castle.Core.Smtp;
using Core;
using Dao;
using Dao.Entities;
using Npgsql;
using Repository;
using SemestrLab1_CSHARP.ApiClients;
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestStack.White.UIItems.WindowStripControls;
using static Dao.Entities.tgroup;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SemestrLab1_CSHARP
{
    public partial class Form1 : Form
    {

        /*private AbstractContext<tproperty> propertyContext;
        private AbstractContext<tgroup> groupContext;
        private AbstractContext<trelation> relationContext;

        private TPROPERTYRepository propertyRepository;
        private TGROUPRepository groupRepository;
        private TRELATIONRepository relationRepository;*/

        private readonly TgroupApiClient groupClient;
        private readonly TpropertyApiClient propertyClient;
        private readonly TrelationApiClient relationClient;

        private System.Windows.Forms.ToolStrip toolStrip;
        private Panel mainContainer;
        private SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeView;
        private SplitContainer splitForm;

        private Panel topFormPanel;
        private TextBox topFormTextboxName;
        private TextBox topFormTextboxId;
        private Button topFormSave;
        private Button topFormCancel;

        private Panel buttomFormPanel;
        private TextBox buttomFormTextboxName;
        private TextBox buttomFormTextboxValue;
        private TextBox buttomFormTextBoxId;
        private Button buttomFormSave;
        private Button buttomFormCancel;


        public Form1()
        {
            InitializeComponent();

            string connectionString = "Host=localhost;Port=5432;Database=Core_Entity;Username=postgres;Password=12345;";

            /*propertyContext = new AbstractContext<tproperty>(connectionString);
            groupContext = new AbstractContext<tgroup>(connectionString);
            relationContext = new AbstractContext<trelation>(connectionString);

            propertyRepository = new TPROPERTYRepository(propertyContext);
            groupRepository = new TGROUPRepository(groupContext);
            relationRepository = new TRELATIONRepository(relationContext);*/

            groupClient = new TgroupApiClient();
            propertyClient = new TpropertyApiClient();
            relationClient = new TrelationApiClient();


            toolStrip = new System.Windows.Forms.ToolStrip();
            toolStrip.Dock = DockStyle.Top;
            toolStrip.Font = new Font("Segoe UI", 10f);

            // header
            ToolStripDropDownButton addButton = new ToolStripDropDownButton("Добавить");
            addButton.DisplayStyle = ToolStripItemDisplayStyle.Text;

            ToolStripMenuItem addGroup = new ToolStripMenuItem("Группу");
            ToolStripMenuItem addProperty = new ToolStripMenuItem("Свойство");

            addGroup.Click += appendGroup_Click;
            addProperty.Click += appendProperty_Click;

            addButton.DropDownItems.AddRange(new[] { addGroup, addProperty });

            ToolStripButton editButton = new ToolStripButton("Редактировать");
            editButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            editButton.Click += redaction_Click;

            ToolStripButton deleteButton = new ToolStripButton("Удалить");
            deleteButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            deleteButton.Click += delete_Click;

            toolStrip.Items.AddRange(new ToolStripItem[] { addButton, editButton, deleteButton });

            this.Controls.Add(toolStrip);

            // body
            mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 65, 25, 25),
                BackColor = Color.LightGray
            };
            this.Controls.Add(mainContainer);

            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterWidth = 8,
                BackColor = Color.White
            };

            splitContainer.SplitterDistance = (int)(splitContainer.Width * 0.35);

            treeView = new System.Windows.Forms.TreeView
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            splitContainer.Panel1.Controls.Add(treeView);

            splitForm = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = 6,
                IsSplitterFixed = true,
                BackColor = Color.White
            };

            splitForm.SplitterDistance = (int)(splitForm.Height * 0.5);

            topFormPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.DarkGray
            };

            splitForm.Panel1.Controls.Add(topFormPanel);

            Label topFormLabel = new Label();
            topFormLabel.Text = "Форма редактировния группы";
            topFormLabel.AutoSize = true;
            topFormLabel.Font = new Font("Segoe Ui", 10, FontStyle.Bold);
            topFormLabel.Location = new Point(30, 10);
            topFormPanel.Controls.Add(topFormLabel);

            Label topFormLabelName = new Label();
            topFormLabelName.Text = "Наименование";
            topFormLabelName.AutoSize = true;
            topFormLabelName.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            topFormLabelName.Location = new Point(30, 100);
            topFormPanel.Controls.Add(topFormLabelName);

            Label topFormLabelId = new Label();
            topFormLabelId.Text = "Id";
            topFormLabelId.AutoSize = true;
            topFormLabelId.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            topFormLabelId.Location = new Point(30, 170);
            topFormPanel.Controls.Add(topFormLabelId);

            topFormTextboxName = new TextBox();
            topFormTextboxName.Size = new Size(750, 30);
            topFormTextboxName.Location = new Point(300, 100);
            topFormTextboxName.Enabled = false;
            topFormPanel.Controls.Add(topFormTextboxName);

            topFormTextboxId = new TextBox();
            topFormTextboxId.Size = new Size(750, 30);
            topFormTextboxId.Location = new Point(300, 170);
            topFormTextboxId.Enabled = false;
            topFormPanel.Controls.Add(topFormTextboxId);

            topFormSave = new Button();
            topFormSave.Size = new Size(160, 50);
            topFormSave.Location = new Point(600, 250);
            topFormSave.Text = "Сохранить";
            topFormSave.BackColor = Color.MediumSeaGreen;
            topFormSave.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            topFormSave.TextAlign = ContentAlignment.MiddleCenter;
            topFormSave.Enabled = false;
            topFormPanel.Controls.Add(topFormSave);

            topFormCancel = new Button();
            topFormCancel.Size = new Size(160, 50);
            topFormCancel.Location = new Point(800, 250);
            topFormCancel.Text = "Отмена";
            topFormCancel.BackColor = Color.IndianRed;
            topFormCancel.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            topFormCancel.TextAlign = ContentAlignment.MiddleCenter;
            topFormCancel.Enabled = false;
            topFormCancel.Click += cancelGroup_Click;
            topFormPanel.Controls.Add(topFormCancel);

            buttomFormPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.DarkGray
            };

            splitForm.Panel2.Controls.Add(buttomFormPanel);

            Label buttomFormLabel = new Label();
            buttomFormLabel.Text = "Форма редактировния свойства";
            buttomFormLabel.AutoSize = true;
            buttomFormLabel.Font = new Font("Segoe Ui", 10, FontStyle.Bold);
            buttomFormLabel.Location = new Point(30, 10);
            buttomFormPanel.Controls.Add(buttomFormLabel);

            Label buttomFormLabelName = new Label();
            buttomFormLabelName.Text = "Наименование";
            buttomFormLabelName.AutoSize = true;
            buttomFormLabelName.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            buttomFormLabelName.Location = new Point(30, 100);
            buttomFormPanel.Controls.Add(buttomFormLabelName);

            Label buttomFormLabelValue = new Label();
            buttomFormLabelValue.Text = "Значение";
            buttomFormLabelValue.AutoSize = true;
            buttomFormLabelValue.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            buttomFormLabelValue.Location = new Point(30, 170);
            buttomFormPanel.Controls.Add(buttomFormLabelValue);

            Label buttomFormLabelId = new Label();
            buttomFormLabelId.Text = "Id группы";
            buttomFormLabelId.AutoSize = true;
            buttomFormLabelId.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            buttomFormLabelId.Location = new Point(30, 250);
            buttomFormPanel.Controls.Add(buttomFormLabelId);

            buttomFormTextboxName = new TextBox();
            buttomFormTextboxName.Size = new Size(750, 30);
            buttomFormTextboxName.Location = new Point(300, 100);
            buttomFormTextboxName.Enabled = false;
            buttomFormPanel.Controls.Add(buttomFormTextboxName);

            buttomFormTextboxValue = new TextBox();
            buttomFormTextboxValue.Size = new Size(750, 30);
            buttomFormTextboxValue.Location = new Point(300, 170);
            buttomFormTextboxValue.Enabled = false;
            buttomFormPanel.Controls.Add(buttomFormTextboxValue);

            buttomFormTextBoxId = new TextBox();
            buttomFormTextBoxId.Size = new Size(750, 30);
            buttomFormTextBoxId.Location = new Point(300, 250);
            buttomFormTextBoxId.Enabled = false;
            buttomFormPanel.Controls.Add(buttomFormTextBoxId);

            buttomFormSave = new Button();
            buttomFormSave.Size = new Size(160, 50);
            buttomFormSave.Location = new Point(600, 320);
            buttomFormSave.Text = "Сохранить";
            buttomFormSave.BackColor = Color.MediumSeaGreen;
            buttomFormSave.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            buttomFormSave.TextAlign = ContentAlignment.MiddleCenter;
            buttomFormSave.Enabled = false;
            buttomFormPanel.Controls.Add(buttomFormSave);

            buttomFormCancel = new Button();
            buttomFormCancel.Size = new Size(160, 50);
            buttomFormCancel.Location = new Point(800, 320);
            buttomFormCancel.Text = "Отмена";
            buttomFormCancel.BackColor = Color.IndianRed;
            buttomFormCancel.Font = new Font("Segoe Ui", 10, FontStyle.Regular);
            buttomFormCancel.TextAlign = ContentAlignment.MiddleCenter;
            buttomFormCancel.Enabled = false;
            buttomFormCancel.Click += cancelProperty_Click;
            buttomFormPanel.Controls.Add(buttomFormCancel);

            splitContainer.Panel2.Controls.Add(splitForm);
            mainContainer.Controls.Add(splitContainer);

            this.Controls.SetChildIndex(toolStrip, 0);
            this.Controls.SetChildIndex(mainContainer, 1);

            loadTreeViewData();
        }

        private async Task loadTreeViewData()
        {
            treeView.Nodes.Clear();

            TgroupBlo root = await groupClient.GETById(1);

            if (root == null)
            {
                MessageBox.Show("Корень не найден");
                return;
            }

            TreeNode rootNode = new TreeNode
            {
                Text = root.name,
                Name = root.name,
                Tag = new
                {
                    id = root.id,
                    type = "group"
                },
                NodeFont = new Font("Segoe Ui", 12, FontStyle.Regular)
            };

            treeView.Nodes.Add(rootNode);

            treeView.ItemHeight = 40;
            treeView.Indent = 30;

            appendProperty(rootNode, 1);
            appendNode(rootNode, 1);
        }

        private async Task appendNode(TreeNode parentNode, long parentId)
        {
            List<TrelationBlo> childRelations = await relationClient.GETAllChild(parentId);

            if (childRelations == null)
            {
                return;
            }

            foreach (TrelationBlo childRelation in childRelations)
            {
                TgroupBlo childGroup = await groupClient.GETById(childRelation.childId);

                TreeNode newNode = new TreeNode
                {
                    Text = childGroup.name,
                    Name = childGroup.name,
                    Tag = new
                    {
                        id = childGroup.id,
                        type = "group"
                    },
                    NodeFont = new Font("Segoe Ui", 12, FontStyle.Regular)
                };

                parentNode.Nodes.Add(newNode);

                appendProperty(newNode, childGroup.id);
                appendNode(newNode, childGroup.id);

            }

        }

        private async void appendProperty(TreeNode node, long groupId)
        {
            List<TpropertyBlo> properties = await propertyClient.GETAll();
            List<TpropertyBlo> findedPropery = new List<TpropertyBlo>();

            foreach (TpropertyBlo property in properties)
            {
                if (property.id == groupId)
                {
                    TreeNode propertyNode = new TreeNode
                    {
                        Text = property.name,
                        Name = property.name,
                        Tag = new
                        {
                            id = property.id,
                            value = property.value,
                            group_id = property.groupId,
                            type = "property"
                        },
                        SelectedImageIndex = 2,
                        ForeColor = Color.ForestGreen,
                        NodeFont = new Font("Segoe Ui", 12, FontStyle.Regular)
                    };
                    node.Nodes.Add(propertyNode);
                }
            }

        }
        private async void appendGroup_Click(object sender, EventArgs e)
        {
            topFormPanel.Visible = true;
            buttomFormPanel.Visible = false;
            topFormTextboxId.Enabled = true;
            topFormTextboxName.Enabled = true;
            topFormSave.Enabled = true;
            topFormCancel.Enabled = true;

            topFormSave.Click += createGroup_Click;

            var obj = await groupClient.GETLast();
            long lastId = obj.id + 1;
            if (lastId != null)
            {
                topFormTextboxId.Text = lastId.ToString();
            }
            else
            {
                topFormTextboxId.Text = "1";
            }

        }

        private void appendProperty_Click(object senser, EventArgs e)
        {
            topFormPanel.Visible = false;

            buttomFormSave.Click -= createProperty_Click;
            buttomFormSave.Click -= redactingProperty_Click;

            buttomFormSave.Click += createProperty_Click;

            TreeNode selectedNode = treeView.SelectedNode;

            dynamic data = selectedNode.Tag;
            if (data.type == "propery")
            {
                MessageBox.Show("Вы не выбрали узел");
                return;
            }
            if (selectedNode == null)
            {
                MessageBox.Show("Вы не выбрали узел");
                return;
            }

            buttomFormPanel.Visible = true;

            buttomFormTextboxName.Enabled = true;
            buttomFormTextboxValue.Enabled = true;
            buttomFormTextBoxId.Enabled = true;
            buttomFormSave.Enabled = true;
            buttomFormCancel.Enabled = true;

            buttomFormTextBoxId.Text = data.id.ToString();
        }

        private void redaction_Click(object senser, EventArgs e)
        {

            buttomFormSave.Click -= createProperty_Click;
            buttomFormSave.Click -= redactingProperty_Click;

            TreeNode selectedNode = treeView.SelectedNode;

            dynamic data = selectedNode.Tag;

            if (selectedNode == null)
            {
                MessageBox.Show("Вы не выбрали узел");
                return;
            }

            if (data.type == "group")
            {
                topFormSave.Click -= createGroup_Click;
                topFormSave.Click -= redactingGroup_Click;
                topFormSave.Click += redactingGroup_Click;

                topFormPanel.Visible = true;
                buttomFormPanel.Visible = false;

                topFormTextboxId.Enabled = true;
                topFormTextboxName.Enabled = true;
                topFormSave.Enabled = true;
                topFormCancel.Enabled = true;

                if (data == null)
                {
                    return;
                }

                string name = selectedNode.Text;
                long id = data.id;

                topFormTextboxName.Text = name;
                topFormTextboxId.Text = id.ToString();
            }
            else
            {
                buttomFormSave.Click += redactingProperty_Click;
                buttomFormPanel.Visible = true;
                topFormPanel.Visible = false;

                buttomFormTextBoxId.Enabled = true;
                buttomFormTextboxName.Enabled = true;
                buttomFormTextboxValue.Enabled = true;
                buttomFormSave.Enabled = true;
                buttomFormCancel.Enabled = true;

                buttomFormTextboxName.Text = selectedNode.Text;
                buttomFormTextBoxId.Text = data.id.ToString();
                buttomFormTextboxValue.Text = data.value.ToString();
            }
        }

        private async void delete_Click(object senser, EventArgs e)
        {
            TreeNode selectedNode = treeView.SelectedNode;
            dynamic data = selectedNode.Tag;

            if (selectedNode == null)
            {
                MessageBox.Show("Вы не выбрали узел");
                return;
            }

            if (data.type == "group")
            {
                try
                {
                    deleteAllChild(data.id);
                    MessageBox.Show("Группа удалена");
                    loadTreeViewData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            else
            {
                try
                {
                    await propertyClient.DELETE(data.id);
                    MessageBox.Show("Свойство удалено");
                    loadTreeViewData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении свойства");
                }
            }

        }

        private async void deleteAllChild(long parentId)
        {
            var properyList = await propertyClient.GETAll();
            List<TpropertyBlo> properties = properyList.Where(p => p.groupId == parentId).ToList();

            if (properties != null)
            {
                foreach (TpropertyBlo property in properties)
                {
                    await propertyClient.DELETE(property.id);
                }
            }

            List<TrelationBlo> relations = await relationClient.GETAllChild(parentId);

            if (relations != null)
            {
                foreach (TrelationBlo relation in relations)
                {
                    deleteAllChild(relation.childId);
                }
            }

            TrelationBlo parentRelation = await relationClient.GETParent(parentId);
            if (parentRelation != null)
            {
                await relationClient.DELETE(parentRelation.parentId, parentId);
                await groupClient.DELETE(parentId);
            }
        }

        private async void createGroup_Click(object senser, EventArgs e)
        {
            try
            {
                TreeNode selectedNode = treeView.SelectedNode;
                dynamic data = selectedNode.Tag;

                TgroupBlo newGroup = new TgroupBlo(long.Parse(topFormTextboxId.Text), topFormTextboxName.Text);
                await groupClient.CREATE(newGroup);

                TrelationBlo newRelation = new TrelationBlo(data.id, long.Parse(topFormTextboxId.Text));
                await relationClient.CREATE(newRelation);

                topFormTextboxId.Clear();
                topFormTextboxName.Clear();
                topFormPanel.Visible = false;

                topFormSave.Click -= createGroup_Click;
                MessageBox.Show("Новая группа создана");
                loadTreeViewData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelGroup_Click(object senser, EventArgs e)
        {
            topFormTextboxId.Clear();
            topFormTextboxName.Clear();
            topFormPanel.Visible = false;
        }

        private async void createProperty_Click(object sender, EventArgs e)
        {
            try
            {
                TreeNode selectedNode = treeView.SelectedNode;
                dynamic data = selectedNode.Tag;

                TpropertyBlo newProperty = new TpropertyBlo(long.Parse(buttomFormTextBoxId.Text), buttomFormTextboxName.Text, buttomFormTextboxValue.Text, (int)data.id);
                await propertyClient.CREATE(newProperty);

                buttomFormTextBoxId.Clear();
                buttomFormTextboxName.Clear();
                buttomFormTextboxValue.Clear();
                buttomFormPanel.Visible = false;

                topFormSave.Click -= createProperty_Click;
                MessageBox.Show("Новое свойство создано");
                loadTreeViewData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании свойства");
            }
        }

        private void cancelProperty_Click(object sender, EventArgs e)
        {
            buttomFormTextBoxId.Clear();
            buttomFormTextboxName.Clear();
            buttomFormTextboxValue.Clear();

            buttomFormPanel.Visible = false;
        }

        private async void redactingGroup_Click(object sender, EventArgs e)
        {
            try
            {
                TreeNode selectedNode = treeView.SelectedNode;
                dynamic data = selectedNode.Tag;

                TgroupBlo newGroup = new TgroupBlo(long.Parse(topFormTextboxId.Text), topFormTextboxName.Text);
                await groupClient.UPDATE(newGroup);

                topFormSave.Click -= redactingGroup_Click;
                MessageBox.Show("Группа отредактирована");
                loadTreeViewData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void redactingProperty_Click(object sender, EventArgs e)
        {
            try
            {
                TreeNode selectedNode = treeView.SelectedNode;
                dynamic data = selectedNode.Tag;

                TpropertyBlo newProperty = new TpropertyBlo(long.Parse(buttomFormTextBoxId.Text), buttomFormTextboxName.Text, buttomFormTextboxValue.Text, (int)data.id);
                await propertyClient.UPDATE(newProperty);

                buttomFormTextBoxId.Clear();
                buttomFormTextboxName.Clear();
                buttomFormTextboxValue.Clear();
                buttomFormPanel.Visible = false;

                buttomFormSave.Click -= redactingProperty_Click;
                MessageBox.Show("Свойство отредактирвоано");
                loadTreeViewData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
