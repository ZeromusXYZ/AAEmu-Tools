namespace AAEmu.DBViewer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("NPC");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Skill");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Slave");
            lbTableNames = new System.Windows.Forms.ListBox();
            tcViewer = new System.Windows.Forms.TabControl();
            tpSettings = new System.Windows.Forms.TabPage();
            label153 = new System.Windows.Forms.Label();
            btnFindClientDataDirectory = new System.Windows.Forms.Button();
            BtnAdditionalServerDb = new System.Windows.Forms.Button();
            lAppVersion = new System.Windows.Forms.Label();
            BtnDeleteProfile = new System.Windows.Forms.Button();
            TSaveProfileName = new System.Windows.Forms.TextBox();
            BtnSaveProfileAs = new System.Windows.Forms.Button();
            BtnLoadProfile = new System.Windows.Forms.Button();
            label145 = new System.Windows.Forms.Label();
            LbProfiles = new System.Windows.Forms.ListBox();
            lCurrentPakFile = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            btnFindGameClient = new System.Windows.Forms.Button();
            btnOpenServerDB = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            cbItemSearchLanguage = new System.Windows.Forms.ComboBox();
            tpTables = new System.Windows.Forms.TabPage();
            label149 = new System.Windows.Forms.Label();
            CbSimpleSqlSourceDb = new System.Windows.Forms.ComboBox();
            cbSimpleSQL = new System.Windows.Forms.ComboBox();
            label29 = new System.Windows.Forms.Label();
            tFilterTables = new System.Windows.Forms.TextBox();
            label41 = new System.Windows.Forms.Label();
            btnSimpleSQL = new System.Windows.Forms.Button();
            dgvSimple = new System.Windows.Forms.DataGridView();
            tpCurrentRecord = new System.Windows.Forms.TabPage();
            labelCurrentDataInfo = new System.Windows.Forms.Label();
            dgvCurrentData = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpLocalizer = new System.Windows.Forms.TabPage();
            label93 = new System.Windows.Forms.Label();
            dgvLocalized = new System.Windows.Forms.DataGridView();
            Column48 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column49 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column51 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column50 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tSearchLocalized = new System.Windows.Forms.TextBox();
            tpMap = new System.Windows.Forms.TabPage();
            groupBox20 = new System.Windows.Forms.GroupBox();
            btnFindAllQuestSpheres = new System.Windows.Forms.Button();
            eQuestSignSphereSearch = new System.Windows.Forms.TextBox();
            cbQuestSignSphereSearchShowAll = new System.Windows.Forms.CheckBox();
            label130 = new System.Windows.Forms.Label();
            btnShowEntityAreaShape = new System.Windows.Forms.Button();
            btnFindAllHousing = new System.Windows.Forms.Button();
            label129 = new System.Windows.Forms.Label();
            btnFindAllSubzone = new System.Windows.Forms.Button();
            label131 = new System.Windows.Forms.Label();
            groupBox19 = new System.Windows.Forms.GroupBox();
            btnFindAllTransferPaths = new System.Windows.Forms.Button();
            label128 = new System.Windows.Forms.Label();
            btnLoadCustomPaths = new System.Windows.Forms.Button();
            label148 = new System.Windows.Forms.Label();
            BtnLoadUntMovement = new System.Windows.Forms.Button();
            tExportedObjFilter = new System.Windows.Forms.TextBox();
            groupBox18 = new System.Windows.Forms.GroupBox();
            btnLoadCustomAAEmuJson = new System.Windows.Forms.Button();
            btnLoadAAEmuWater = new System.Windows.Forms.Button();
            groupBox17 = new System.Windows.Forms.GroupBox();
            BtnLoadDoodadsFromPak = new System.Windows.Forms.Button();
            cbLoadFromInstanceSelect = new System.Windows.Forms.ComboBox();
            BtnLoadNpcSpawnersFromPak = new System.Windows.Forms.Button();
            btnMap = new System.Windows.Forms.Button();
            tpV1 = new System.Windows.Forms.TabPage();
            btnExportDoodadSpawnData = new System.Windows.Forms.Button();
            btnExportNPCSpawnData = new System.Windows.Forms.Button();
            btnExportDataForVieweD = new System.Windows.Forms.Button();
            lSpace = new System.Windows.Forms.Label();
            tpAchievements = new System.Windows.Forms.TabPage();
            LAchievementReward = new System.Windows.Forms.Label();
            LAchievementIcon = new System.Windows.Forms.Label();
            RtAchievementInfo = new System.Windows.Forms.RichTextBox();
            BtnAchievementFilter = new System.Windows.Forms.Button();
            TSearchAchievements = new System.Windows.Forms.TextBox();
            TvAchievements = new System.Windows.Forms.TreeView();
            tpBuffs = new System.Windows.Forms.TabPage();
            cbSearchBuffs = new System.Windows.Forms.ComboBox();
            groupBox14 = new System.Windows.Forms.GroupBox();
            splitContainer2 = new System.Windows.Forms.SplitContainer();
            cbBuffsHideEmpty = new System.Windows.Forms.CheckBox();
            label85 = new System.Windows.Forms.Label();
            tvBuffTriggers = new System.Windows.Forms.TreeView();
            tvPopup = new System.Windows.Forms.ContextMenuStrip(components);
            tvPopupMenuName = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            tvPopupCopyTree = new System.Windows.Forms.ToolStripMenuItem();
            tvPopupCopyNode = new System.Windows.Forms.ToolStripMenuItem();
            ilMiniIcons = new System.Windows.Forms.ImageList(components);
            label97 = new System.Windows.Forms.Label();
            flpBuff = new System.Windows.Forms.FlowLayoutPanel();
            lBuffAddGMCommand = new System.Windows.Forms.Label();
            lBuffTags = new System.Windows.Forms.Label();
            label117 = new System.Windows.Forms.Label();
            lBuffDuration = new System.Windows.Forms.Label();
            label119 = new System.Windows.Forms.Label();
            label109 = new System.Windows.Forms.Label();
            rtBuffDesc = new System.Windows.Forms.RichTextBox();
            buffIcon = new System.Windows.Forms.Label();
            lBuffName = new System.Windows.Forms.Label();
            label105 = new System.Windows.Forms.Label();
            lBuffId = new System.Windows.Forms.Label();
            label113 = new System.Windows.Forms.Label();
            btnSearchBuffs = new System.Windows.Forms.Button();
            label115 = new System.Windows.Forms.Label();
            dgvBuffs = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column52 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpDoodads = new System.Windows.Forms.TabPage();
            cbSearchDoodads = new System.Windows.Forms.ComboBox();
            tcDoodads = new System.Windows.Forms.TabControl();
            tpDoodadInfo = new System.Windows.Forms.TabPage();
            groupBox9 = new System.Windows.Forms.GroupBox();
            lDoodadGroupRemovedByHouse = new System.Windows.Forms.Label();
            label77 = new System.Windows.Forms.Label();
            lDoodadGroupGuardOnFieldTime = new System.Windows.Forms.Label();
            label72 = new System.Windows.Forms.Label();
            lDoodadGroupIsExport = new System.Windows.Forms.Label();
            label56 = new System.Windows.Forms.Label();
            label62 = new System.Windows.Forms.Label();
            lDoodadGroupName = new System.Windows.Forms.Label();
            label68 = new System.Windows.Forms.Label();
            label70 = new System.Windows.Forms.Label();
            groupBox8 = new System.Windows.Forms.GroupBox();
            lDoodadSaveIndun = new System.Windows.Forms.Label();
            label55 = new System.Windows.Forms.Label();
            lDoodadRestrictZoneID = new System.Windows.Forms.Label();
            label126 = new System.Windows.Forms.Label();
            lDoodadNoCollision = new System.Windows.Forms.Label();
            label124 = new System.Windows.Forms.Label();
            lDoodadDespawnOnCollision = new System.Windows.Forms.Label();
            label122 = new System.Windows.Forms.Label();
            lDoodadGrowthTime = new System.Windows.Forms.Label();
            label120 = new System.Windows.Forms.Label();
            lDoodadFactionID = new System.Windows.Forms.Label();
            label118 = new System.Windows.Forms.Label();
            lDoodadChildable = new System.Windows.Forms.Label();
            label116 = new System.Windows.Forms.Label();
            lDoodadParentable = new System.Windows.Forms.Label();
            label114 = new System.Windows.Forms.Label();
            lDoodadLoadModelFromWorld = new System.Windows.Forms.Label();
            label112 = new System.Windows.Forms.Label();
            lDoodadForceUpAction = new System.Windows.Forms.Label();
            label110 = new System.Windows.Forms.Label();
            lDoodadMarkModel = new System.Windows.Forms.Label();
            label108 = new System.Windows.Forms.Label();
            lDoodadClimateID = new System.Windows.Forms.Label();
            label106 = new System.Windows.Forms.Label();
            lDoodadCollideVehicle = new System.Windows.Forms.Label();
            label104 = new System.Windows.Forms.Label();
            lDoodadCollideShip = new System.Windows.Forms.Label();
            label102 = new System.Windows.Forms.Label();
            lDoodadSimRadius = new System.Windows.Forms.Label();
            label100 = new System.Windows.Forms.Label();
            lDoodadTargetDecalSize = new System.Windows.Forms.Label();
            label98 = new System.Windows.Forms.Label();
            lDoodadUseTargetHighlight = new System.Windows.Forms.Label();
            label96 = new System.Windows.Forms.Label();
            lDoodadUseTargetSilhouette = new System.Windows.Forms.Label();
            label94 = new System.Windows.Forms.Label();
            lDoodadUseTargetDecal = new System.Windows.Forms.Label();
            label92 = new System.Windows.Forms.Label();
            lDoodadShowMinimap = new System.Windows.Forms.Label();
            label90 = new System.Windows.Forms.Label();
            lDoodadGroupID = new System.Windows.Forms.Label();
            label88 = new System.Windows.Forms.Label();
            lDoodadMilestoneID = new System.Windows.Forms.Label();
            label86 = new System.Windows.Forms.Label();
            lDoodadForceToDTopPriority = new System.Windows.Forms.Label();
            label84 = new System.Windows.Forms.Label();
            lDoodadUseCreatorFaction = new System.Windows.Forms.Label();
            label82 = new System.Windows.Forms.Label();
            lDoodadModelKindID = new System.Windows.Forms.Label();
            label80 = new System.Windows.Forms.Label();
            lDoodadMaxTime = new System.Windows.Forms.Label();
            label78 = new System.Windows.Forms.Label();
            lDoodadMinTime = new System.Windows.Forms.Label();
            label75 = new System.Windows.Forms.Label();
            lDoodadPercent = new System.Windows.Forms.Label();
            label73 = new System.Windows.Forms.Label();
            lDoodadMgmtSpawn = new System.Windows.Forms.Label();
            label67 = new System.Windows.Forms.Label();
            lDoodadShowName = new System.Windows.Forms.Label();
            label64 = new System.Windows.Forms.Label();
            lDoodadOnceOneInteraction = new System.Windows.Forms.Label();
            label53 = new System.Windows.Forms.Label();
            lDoodadModel = new System.Windows.Forms.Label();
            label71 = new System.Windows.Forms.Label();
            lDoodadID = new System.Windows.Forms.Label();
            label69 = new System.Windows.Forms.Label();
            lDoodadOnceOneMan = new System.Windows.Forms.Label();
            lDoodadName = new System.Windows.Forms.Label();
            label58 = new System.Windows.Forms.Label();
            label60 = new System.Windows.Forms.Label();
            tpDoodadFunctions = new System.Windows.Forms.TabPage();
            groupBox10 = new System.Windows.Forms.GroupBox();
            lDoodadPhaseFuncsActualType = new System.Windows.Forms.Label();
            lDoodadPhaseFuncsActualId = new System.Windows.Forms.Label();
            label136 = new System.Windows.Forms.Label();
            lDoodadFuncGroupIsMsgToZone = new System.Windows.Forms.Label();
            label111 = new System.Windows.Forms.Label();
            lDoodadFuncGroupSoundID = new System.Windows.Forms.Label();
            label107 = new System.Windows.Forms.Label();
            lDoodadFuncGroupSoundTime = new System.Windows.Forms.Label();
            label103 = new System.Windows.Forms.Label();
            lDoodadFuncGroupModel = new System.Windows.Forms.Label();
            label99 = new System.Windows.Forms.Label();
            lDoodadFuncGroupComment = new System.Windows.Forms.Label();
            label95 = new System.Windows.Forms.Label();
            lDoodadFuncGroupPhaseMsg = new System.Windows.Forms.Label();
            label91 = new System.Windows.Forms.Label();
            lDoodadFuncGroupKindID = new System.Windows.Forms.Label();
            label87 = new System.Windows.Forms.Label();
            lDoodadFuncGroupID = new System.Windows.Forms.Label();
            label79 = new System.Windows.Forms.Label();
            lDoodadFuncGroupName = new System.Windows.Forms.Label();
            label66 = new System.Windows.Forms.Label();
            dgvDoodadFuncGroups = new System.Windows.Forms.DataGridView();
            Column27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column33 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column54 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpDoodadTools = new System.Windows.Forms.TabPage();
            lDoodadRemoveGMCommand = new System.Windows.Forms.Label();
            lDoodadAddGMCommand = new System.Windows.Forms.Label();
            btnShowDoodadOnMap = new System.Windows.Forms.Button();
            tpDoodadWorkflow = new System.Windows.Forms.TabPage();
            cbDoodadWorkflowHideEmpty = new System.Windows.Forms.CheckBox();
            tvDoodadDetails = new System.Windows.Forms.TreeView();
            btnSearchDoodads = new System.Windows.Forms.Button();
            label46 = new System.Windows.Forms.Label();
            dgvDoodads = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column31 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column53 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpFactions = new System.Windows.Forms.TabPage();
            groupBox7 = new System.Windows.Forms.GroupBox();
            lFactionHostilePirate = new System.Windows.Forms.Label();
            label49 = new System.Windows.Forms.Label();
            lFactionHostileHaranya = new System.Windows.Forms.Label();
            label47 = new System.Windows.Forms.Label();
            lFactionHostileNuia = new System.Windows.Forms.Label();
            label76 = new System.Windows.Forms.Label();
            groupBox6 = new System.Windows.Forms.GroupBox();
            lFactionMotherID = new System.Windows.Forms.Label();
            label65 = new System.Windows.Forms.Label();
            lFactionDiplomacyLinkID = new System.Windows.Forms.Label();
            label63 = new System.Windows.Forms.Label();
            lFactionIsDiplomacyTarget = new System.Windows.Forms.Label();
            label61 = new System.Windows.Forms.Label();
            lFactionGuardLink = new System.Windows.Forms.Label();
            label57 = new System.Windows.Forms.Label();
            lFactionAggroLink = new System.Windows.Forms.Label();
            label54 = new System.Windows.Forms.Label();
            LFactionPoliticalSystemID = new System.Windows.Forms.Label();
            label52 = new System.Windows.Forms.Label();
            lFactionOwnerTypeID = new System.Windows.Forms.Label();
            label50 = new System.Windows.Forms.Label();
            label44 = new System.Windows.Forms.Label();
            lFactionOwnerName = new System.Windows.Forms.Label();
            lFactionOwnerID = new System.Windows.Forms.Label();
            label48 = new System.Windows.Forms.Label();
            label45 = new System.Windows.Forms.Label();
            lFactionName = new System.Windows.Forms.Label();
            lFactionID = new System.Windows.Forms.Label();
            label59 = new System.Windows.Forms.Label();
            btnFactionsAll = new System.Windows.Forms.Button();
            btnSearchFaction = new System.Windows.Forms.Button();
            label42 = new System.Windows.Forms.Label();
            tSearchFaction = new System.Windows.Forms.TextBox();
            dgvFactions = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpItems = new System.Windows.Forms.TabPage();
            cbItemSearch = new System.Windows.Forms.ComboBox();
            label139 = new System.Windows.Forms.Label();
            cbItemSearchType = new System.Windows.Forms.ComboBox();
            cbItemSearchRange = new System.Windows.Forms.ComboBox();
            label135 = new System.Windows.Forms.Label();
            label83 = new System.Windows.Forms.Label();
            cbItemSearchItemCategoryTypeList = new System.Windows.Forms.ComboBox();
            label51 = new System.Windows.Forms.Label();
            cbItemSearchItemArmorSlotTypeList = new System.Windows.Forms.ComboBox();
            btnFindItemSkill = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            lItemImplId = new System.Windows.Forms.Label();
            label140 = new System.Windows.Forms.Label();
            lItemTags = new System.Windows.Forms.Label();
            label127 = new System.Windows.Forms.Label();
            lItemAddGMCommand = new System.Windows.Forms.Label();
            itemIcon = new System.Windows.Forms.Label();
            rtItemDesc = new System.Windows.Forms.RichTextBox();
            lItemLevel = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            lItemCategory = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            lItemName = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            lItemID = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            btnItemSearch = new System.Windows.Forms.Button();
            dgvItem = new System.Windows.Forms.DataGridView();
            Item_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Item_Name_EN_US = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnFindItemInLoot = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            tpLoot = new System.Windows.Forms.TabPage();
            label141 = new System.Windows.Forms.Label();
            groupBox11 = new System.Windows.Forms.GroupBox();
            btnFindLootNpc = new System.Windows.Forms.Button();
            LLootPackGroupNumber = new System.Windows.Forms.Label();
            label74 = new System.Windows.Forms.Label();
            LLootGroupPackID = new System.Windows.Forms.Label();
            label101 = new System.Windows.Forms.Label();
            btnLootSearch = new System.Windows.Forms.Button();
            label7 = new System.Windows.Forms.Label();
            tLootSearch = new System.Windows.Forms.TextBox();
            dgvLoot = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LootGroupRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpNPCs = new System.Windows.Forms.TabPage();
            cbSearchNPC = new System.Windows.Forms.ComboBox();
            groupBox13 = new System.Windows.Forms.GroupBox();
            cbNpcCollapseLoot = new System.Windows.Forms.CheckBox();
            tvNPCInfo = new System.Windows.Forms.TreeView();
            btnShowNpcLoot = new System.Windows.Forms.Button();
            btnShowNPCsOnMap = new System.Windows.Forms.Button();
            lNPCTags = new System.Windows.Forms.Label();
            label125 = new System.Windows.Forms.Label();
            lGMNPCSpawn = new System.Windows.Forms.Label();
            lNPCTemplate = new System.Windows.Forms.Label();
            label81 = new System.Windows.Forms.Label();
            btnSearchNPC = new System.Windows.Forms.Button();
            label39 = new System.Windows.Forms.Label();
            dgvNPCs = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column34 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpQuests = new System.Windows.Forms.TabPage();
            panel1 = new System.Windows.Forms.Panel();
            cbQuestSearch = new System.Windows.Forms.ComboBox();
            label89 = new System.Windows.Forms.Label();
            btnQuestsSearch = new System.Windows.Forms.Button();
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            groupBox12 = new System.Windows.Forms.GroupBox();
            rtQuestText = new System.Windows.Forms.RichTextBox();
            dgvQuests = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column35 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column36 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lQuestAddGMCommand = new System.Windows.Forms.Label();
            btnQuestFindRelatedOnMap = new System.Windows.Forms.Button();
            cbQuestWorkflowHideEmpty = new System.Windows.Forms.CheckBox();
            tvQuestWorkflow = new System.Windows.Forms.TreeView();
            tpSchedules = new System.Windows.Forms.TabPage();
            tcScheduleTypes = new System.Windows.Forms.TabControl();
            tpScheduleIRL = new System.Windows.Forms.TabPage();
            lbSchedulesIRL = new System.Windows.Forms.ListBox();
            tpScheduleGame = new System.Windows.Forms.TabPage();
            lbSchedulesGame = new System.Windows.Forms.ListBox();
            tpTowerDefs = new System.Windows.Forms.TabPage();
            lbTowerDefs = new System.Windows.Forms.ListBox();
            tpAttendance = new System.Windows.Forms.TabPage();
            cbAttendanceFilter = new System.Windows.Forms.ComboBox();
            lbAttendance = new System.Windows.Forms.ListBox();
            tvSchedule = new System.Windows.Forms.TreeView();
            tpSkills = new System.Windows.Forms.TabPage();
            splitContainer3 = new System.Windows.Forms.SplitContainer();
            cbSkillSearch = new System.Windows.Forms.ComboBox();
            label9 = new System.Windows.Forms.Label();
            btnSkillSearch = new System.Windows.Forms.Button();
            dgvSkills = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tcSkillInfo = new System.Windows.Forms.TabControl();
            tpSkillInfo = new System.Windows.Forms.TabPage();
            groupBox2 = new System.Windows.Forms.GroupBox();
            lSkillTags = new System.Windows.Forms.Label();
            label123 = new System.Windows.Forms.Label();
            rtSkillDescription = new System.Windows.Forms.RichTextBox();
            lSkillGCD = new System.Windows.Forms.Label();
            label20 = new System.Windows.Forms.Label();
            lSkillCooldown = new System.Windows.Forms.Label();
            label17 = new System.Windows.Forms.Label();
            lSkillLabor = new System.Windows.Forms.Label();
            label14 = new System.Windows.Forms.Label();
            lSkillMana = new System.Windows.Forms.Label();
            label12 = new System.Windows.Forms.Label();
            lSkillCost = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            skillIcon = new System.Windows.Forms.Label();
            lSkillName = new System.Windows.Forms.Label();
            label16 = new System.Windows.Forms.Label();
            lSkillID = new System.Windows.Forms.Label();
            label18 = new System.Windows.Forms.Label();
            tpSkillItems = new System.Windows.Forms.TabPage();
            dgvSkillProducts = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dgvSkillReagents = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label13 = new System.Windows.Forms.Label();
            labelSkillReagents = new System.Windows.Forms.Label();
            tpSkillExecution = new System.Windows.Forms.TabPage();
            label150 = new System.Windows.Forms.Label();
            btnSkillTreeCollapse = new System.Windows.Forms.Button();
            btnCopySkillExecutionTree = new System.Windows.Forms.Button();
            gbSkillPlotEventInfo = new System.Windows.Forms.GroupBox();
            lPlotEventTargetUpdate = new System.Windows.Forms.Label();
            lPlotEventSourceUpdate = new System.Windows.Forms.Label();
            lPlotEventAoE = new System.Windows.Forms.Label();
            lPlotEventTickets = new System.Windows.Forms.Label();
            lPlotEventP9 = new System.Windows.Forms.Label();
            lPlotEventP8 = new System.Windows.Forms.Label();
            lPlotEventP7 = new System.Windows.Forms.Label();
            lPlotEventP6 = new System.Windows.Forms.Label();
            lPlotEventP5 = new System.Windows.Forms.Label();
            lPlotEventP4 = new System.Windows.Forms.Label();
            lPlotEventP3 = new System.Windows.Forms.Label();
            lPlotEventP2 = new System.Windows.Forms.Label();
            lPlotEventP1 = new System.Windows.Forms.Label();
            tvSkill = new System.Windows.Forms.TreeView();
            cmPlotBookmarks = new System.Windows.Forms.ContextMenuStrip(components);
            tsmiPlotBookmarkHeader = new System.Windows.Forms.ToolStripMenuItem();
            tssPlotBookmark1 = new System.Windows.Forms.ToolStripSeparator();
            tpSpheres = new System.Windows.Forms.TabPage();
            TvSpheres = new System.Windows.Forms.TreeView();
            CbSearchSpheres = new System.Windows.Forms.ComboBox();
            BtnSearchSpheres = new System.Windows.Forms.Button();
            label144 = new System.Windows.Forms.Label();
            DgvSpheres = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column40 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column39 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column41 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpTags = new System.Windows.Forms.TabPage();
            label138 = new System.Windows.Forms.Label();
            tvTagInfo = new System.Windows.Forms.TreeView();
            btnSearchTags = new System.Windows.Forms.Button();
            dgvTags = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label137 = new System.Windows.Forms.Label();
            tSearchTags = new System.Windows.Forms.TextBox();
            tpTrade = new System.Windows.Forms.TabPage();
            lbSpecialtyNpcs = new System.Windows.Forms.ListBox();
            lTradeRate = new System.Windows.Forms.Label();
            tbTradeRate = new System.Windows.Forms.TrackBar();
            label152 = new System.Windows.Forms.Label();
            lTradeMultiplier = new System.Windows.Forms.Label();
            label142 = new System.Windows.Forms.Label();
            lTradeRoute = new System.Windows.Forms.Label();
            label133 = new System.Windows.Forms.Label();
            label134 = new System.Windows.Forms.Label();
            lTradeRatio = new System.Windows.Forms.Label();
            lTradeProfit = new System.Windows.Forms.Label();
            label132 = new System.Windows.Forms.Label();
            label121 = new System.Windows.Forms.Label();
            lbTradeDestination = new System.Windows.Forms.ListBox();
            lbTradeSource = new System.Windows.Forms.ListBox();
            tpSlaves = new System.Windows.Forms.TabPage();
            groupBox15 = new System.Windows.Forms.GroupBox();
            tvSlaveInfo = new System.Windows.Forms.TreeView();
            lSlaveName = new System.Windows.Forms.Label();
            label143 = new System.Windows.Forms.Label();
            lSlaveTemplate = new System.Windows.Forms.Label();
            label146 = new System.Windows.Forms.Label();
            btnSearchSlave = new System.Windows.Forms.Button();
            label147 = new System.Windows.Forms.Label();
            tSearchSlave = new System.Windows.Forms.TextBox();
            dgvSlaves = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column37 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column38 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tpVendors = new System.Windows.Forms.TabPage();
            groupBox16 = new System.Windows.Forms.GroupBox();
            clbVendorTypes = new System.Windows.Forms.CheckedListBox();
            tpZones = new System.Windows.Forms.TabPage();
            groupBox5 = new System.Windows.Forms.GroupBox();
            label33 = new System.Windows.Forms.Label();
            lWorldGroupImageSizeAndPos = new System.Windows.Forms.Label();
            lWorldGroupTargetID = new System.Windows.Forms.Label();
            lWorldGroupName = new System.Windows.Forms.Label();
            label43 = new System.Windows.Forms.Label();
            label35 = new System.Windows.Forms.Label();
            lWorldGroupImageMap = new System.Windows.Forms.Label();
            label37 = new System.Windows.Forms.Label();
            label40 = new System.Windows.Forms.Label();
            lWorldGroupSizeAndPos = new System.Windows.Forms.Label();
            groupBox4 = new System.Windows.Forms.GroupBox();
            btnFindDoodadsInZone = new System.Windows.Forms.Button();
            labelZoneGroupRestrictions = new System.Windows.Forms.Label();
            btnFindQuestsInZone = new System.Windows.Forms.Button();
            btnFindNPCsInZone = new System.Windows.Forms.Button();
            label15 = new System.Windows.Forms.Label();
            lZoneGroupsSoundPackID = new System.Windows.Forms.Label();
            lZoneGroupsDisplayName = new System.Windows.Forms.Label();
            label31 = new System.Windows.Forms.Label();
            btnZoneGroupsFreshWaterFish = new System.Windows.Forms.Button();
            btnZoneGroupsSaltWaterFish = new System.Windows.Forms.Button();
            lZoneGroupsName = new System.Windows.Forms.Label();
            lZoneGroupsBuffID = new System.Windows.Forms.Label();
            label38 = new System.Windows.Forms.Label();
            label01 = new System.Windows.Forms.Label();
            label36 = new System.Windows.Forms.Label();
            lZoneGroupsSizePos = new System.Windows.Forms.Label();
            lZoneGroupsPirateDesperado = new System.Windows.Forms.Label();
            label24 = new System.Windows.Forms.Label();
            label34 = new System.Windows.Forms.Label();
            lZoneGroupsImageMap = new System.Windows.Forms.Label();
            lZoneGroupsFactionChatID = new System.Windows.Forms.Label();
            label22 = new System.Windows.Forms.Label();
            label32 = new System.Windows.Forms.Label();
            lZoneGroupsSoundID = new System.Windows.Forms.Label();
            lZoneGroupsTargetID = new System.Windows.Forms.Label();
            label30 = new System.Windows.Forms.Label();
            groupBox3 = new System.Windows.Forms.GroupBox();
            lZoneInstance = new System.Windows.Forms.Label();
            btnFindTransferPathsInZone = new System.Windows.Forms.Button();
            lZoneDisplayName = new System.Windows.Forms.Label();
            label28 = new System.Windows.Forms.Label();
            label26 = new System.Windows.Forms.Label();
            lZoneFactionID = new System.Windows.Forms.Label();
            label23 = new System.Windows.Forms.Label();
            lZoneGroupID = new System.Windows.Forms.Label();
            label21 = new System.Windows.Forms.Label();
            lZoneKey = new System.Windows.Forms.Label();
            label19 = new System.Windows.Forms.Label();
            lZoneName = new System.Windows.Forms.Label();
            label25 = new System.Windows.Forms.Label();
            lZoneID = new System.Windows.Forms.Label();
            label27 = new System.Windows.Forms.Label();
            btnZonesShowAll = new System.Windows.Forms.Button();
            btnSearchZones = new System.Windows.Forms.Button();
            dgvZones = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label10 = new System.Windows.Forms.Label();
            tZonesSearch = new System.Windows.Forms.TextBox();
            tpGameSettings = new System.Windows.Forms.TabPage();
            label151 = new System.Windows.Forms.Label();
            dgvContentConfig = new System.Windows.Forms.DataGridView();
            dgvCCId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dgvCCVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            openDBDlg = new System.Windows.Forms.OpenFileDialog();
            openGamePakFileDialog = new System.Windows.Forms.OpenFileDialog();
            mainFormToolTip = new System.Windows.Forms.ToolTip(components);
            ofdCustomPaths = new System.Windows.Forms.OpenFileDialog();
            ofdJsonData = new System.Windows.Forms.OpenFileDialog();
            ilIcons = new System.Windows.Forms.ImageList(components);
            MM = new System.Windows.Forms.MenuStrip();
            MMFile = new System.Windows.Forms.ToolStripMenuItem();
            MMFileTables = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            MMFileSettings = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            MMFileExit = new System.Windows.Forms.ToolStripMenuItem();
            MMBack = new System.Windows.Forms.ToolStripMenuItem();
            MMForward = new System.Windows.Forms.ToolStripMenuItem();
            MMSelectedData = new System.Windows.Forms.ToolStripMenuItem();
            MMLocalizer = new System.Windows.Forms.ToolStripMenuItem();
            MMSplitter = new System.Windows.Forms.ToolStripMenuItem();
            MMCombat = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemBuffs = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemSkills = new System.Windows.Forms.ToolStripMenuItem();
            MMGameObjects = new System.Windows.Forms.ToolStripMenuItem();
            MMGameObjectsDoodads = new System.Windows.Forms.ToolStripMenuItem();
            MMGameObjectsNpcs = new System.Windows.Forms.ToolStripMenuItem();
            MMGameObjectsVehicles = new System.Windows.Forms.ToolStripMenuItem();
            MMVersion = new System.Windows.Forms.ToolStripMenuItem();
            MMSystems = new System.Windows.Forms.ToolStripMenuItem();
            MMAchievements = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemFactions = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemItems = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemLoot = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemMaps = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemQuests = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemSchedule = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemSpheres = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemTags = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemTrades = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemVendors = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemZones = new System.Windows.Forms.ToolStripMenuItem();
            MMSystemConfigs = new System.Windows.Forms.ToolStripMenuItem();
            TBMain = new System.Windows.Forms.ToolStrip();
            TBFile = new System.Windows.Forms.ToolStripDropDownButton();
            TBFileTables = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            TBFileSettings = new System.Windows.Forms.ToolStripMenuItem();
            TBFileSwitchProfileMenu = new System.Windows.Forms.ToolStripMenuItem();
            TBMenuFileSwitchSelect = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            TBFileExit = new System.Windows.Forms.ToolStripMenuItem();
            TBS1 = new System.Windows.Forms.ToolStripSeparator();
            TMBack = new System.Windows.Forms.ToolStripButton();
            TBForward = new System.Windows.Forms.ToolStripButton();
            TBS2 = new System.Windows.Forms.ToolStripSeparator();
            TBSelectedData = new System.Windows.Forms.ToolStripButton();
            TBLocalizer = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            TBConfigs = new System.Windows.Forms.ToolStripButton();
            TBMap = new System.Windows.Forms.ToolStripButton();
            TBSplit = new System.Windows.Forms.ToolStripButton();
            toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            TBBuffs = new System.Windows.Forms.ToolStripButton();
            TBDoodads = new System.Windows.Forms.ToolStripButton();
            TBFactions = new System.Windows.Forms.ToolStripButton();
            TBItems = new System.Windows.Forms.ToolStripButton();
            TBLoot = new System.Windows.Forms.ToolStripButton();
            TBNpc = new System.Windows.Forms.ToolStripButton();
            TBQuests = new System.Windows.Forms.ToolStripButton();
            TBSchedules = new System.Windows.Forms.ToolStripButton();
            TBSkills = new System.Windows.Forms.ToolStripButton();
            TBSpheres = new System.Windows.Forms.ToolStripButton();
            TBTags = new System.Windows.Forms.ToolStripButton();
            TBTrades = new System.Windows.Forms.ToolStripButton();
            TBSlaves = new System.Windows.Forms.ToolStripButton();
            TBVendors = new System.Windows.Forms.ToolStripButton();
            TBZones = new System.Windows.Forms.ToolStripButton();
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            openFileDialog3 = new System.Windows.Forms.OpenFileDialog();
            openFileDialog4 = new System.Windows.Forms.OpenFileDialog();
            ofdLoadUnitMovementDialog = new System.Windows.Forms.OpenFileDialog();
            openFolderDlg = new System.Windows.Forms.FolderBrowserDialog();
            label154 = new System.Windows.Forms.Label();
            tcViewer.SuspendLayout();
            tpSettings.SuspendLayout();
            tpTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSimple).BeginInit();
            tpCurrentRecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCurrentData).BeginInit();
            tpLocalizer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalized).BeginInit();
            tpMap.SuspendLayout();
            groupBox20.SuspendLayout();
            groupBox19.SuspendLayout();
            groupBox18.SuspendLayout();
            groupBox17.SuspendLayout();
            tpV1.SuspendLayout();
            tpAchievements.SuspendLayout();
            tpBuffs.SuspendLayout();
            groupBox14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tvPopup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuffs).BeginInit();
            tpDoodads.SuspendLayout();
            tcDoodads.SuspendLayout();
            tpDoodadInfo.SuspendLayout();
            groupBox9.SuspendLayout();
            groupBox8.SuspendLayout();
            tpDoodadFunctions.SuspendLayout();
            groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoodadFuncGroups).BeginInit();
            tpDoodadTools.SuspendLayout();
            tpDoodadWorkflow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoodads).BeginInit();
            tpFactions.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFactions).BeginInit();
            tpItems.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItem).BeginInit();
            tpLoot.SuspendLayout();
            groupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoot).BeginInit();
            tpNPCs.SuspendLayout();
            groupBox13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNPCs).BeginInit();
            tpQuests.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuests).BeginInit();
            tpSchedules.SuspendLayout();
            tcScheduleTypes.SuspendLayout();
            tpScheduleIRL.SuspendLayout();
            tpScheduleGame.SuspendLayout();
            tpTowerDefs.SuspendLayout();
            tpAttendance.SuspendLayout();
            tpSkills.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSkills).BeginInit();
            tcSkillInfo.SuspendLayout();
            tpSkillInfo.SuspendLayout();
            groupBox2.SuspendLayout();
            tpSkillItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSkillProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSkillReagents).BeginInit();
            tpSkillExecution.SuspendLayout();
            gbSkillPlotEventInfo.SuspendLayout();
            cmPlotBookmarks.SuspendLayout();
            tpSpheres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvSpheres).BeginInit();
            tpTags.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).BeginInit();
            tpTrade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbTradeRate).BeginInit();
            tpSlaves.SuspendLayout();
            groupBox15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSlaves).BeginInit();
            tpVendors.SuspendLayout();
            groupBox16.SuspendLayout();
            tpZones.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvZones).BeginInit();
            tpGameSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContentConfig).BeginInit();
            MM.SuspendLayout();
            TBMain.SuspendLayout();
            SuspendLayout();
            // 
            // lbTableNames
            // 
            lbTableNames.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lbTableNames.FormattingEnabled = true;
            lbTableNames.Location = new System.Drawing.Point(7, 37);
            lbTableNames.Margin = new System.Windows.Forms.Padding(4);
            lbTableNames.Name = "lbTableNames";
            lbTableNames.Size = new System.Drawing.Size(314, 499);
            lbTableNames.TabIndex = 1;
            lbTableNames.SelectedIndexChanged += LbTableNames_SelectedIndexChanged;
            // 
            // tcViewer
            // 
            tcViewer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tcViewer.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            tcViewer.Controls.Add(tpSettings);
            tcViewer.Controls.Add(tpTables);
            tcViewer.Controls.Add(tpCurrentRecord);
            tcViewer.Controls.Add(tpLocalizer);
            tcViewer.Controls.Add(tpMap);
            tcViewer.Controls.Add(tpV1);
            tcViewer.Controls.Add(tpAchievements);
            tcViewer.Controls.Add(tpBuffs);
            tcViewer.Controls.Add(tpDoodads);
            tcViewer.Controls.Add(tpFactions);
            tcViewer.Controls.Add(tpItems);
            tcViewer.Controls.Add(tpLoot);
            tcViewer.Controls.Add(tpNPCs);
            tcViewer.Controls.Add(tpQuests);
            tcViewer.Controls.Add(tpSchedules);
            tcViewer.Controls.Add(tpSkills);
            tcViewer.Controls.Add(tpSpheres);
            tcViewer.Controls.Add(tpTags);
            tcViewer.Controls.Add(tpTrade);
            tcViewer.Controls.Add(tpSlaves);
            tcViewer.Controls.Add(tpVendors);
            tcViewer.Controls.Add(tpZones);
            tcViewer.Controls.Add(tpGameSettings);
            tcViewer.ItemSize = new System.Drawing.Size(10, 10);
            tcViewer.Location = new System.Drawing.Point(0, 25);
            tcViewer.Margin = new System.Windows.Forms.Padding(4);
            tcViewer.Name = "tcViewer";
            tcViewer.SelectedIndex = 0;
            tcViewer.Size = new System.Drawing.Size(1090, 564);
            tcViewer.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            tcViewer.TabIndex = 3;
            tcViewer.SelectedIndexChanged += tcViewer_SelectedIndexChanged;
            // 
            // tpSettings
            // 
            tpSettings.Controls.Add(label153);
            tpSettings.Controls.Add(btnFindClientDataDirectory);
            tpSettings.Controls.Add(BtnAdditionalServerDb);
            tpSettings.Controls.Add(lAppVersion);
            tpSettings.Controls.Add(BtnDeleteProfile);
            tpSettings.Controls.Add(TSaveProfileName);
            tpSettings.Controls.Add(BtnSaveProfileAs);
            tpSettings.Controls.Add(BtnLoadProfile);
            tpSettings.Controls.Add(label145);
            tpSettings.Controls.Add(LbProfiles);
            tpSettings.Controls.Add(lCurrentPakFile);
            tpSettings.Controls.Add(label8);
            tpSettings.Controls.Add(btnFindGameClient);
            tpSettings.Controls.Add(btnOpenServerDB);
            tpSettings.Controls.Add(label2);
            tpSettings.Controls.Add(cbItemSearchLanguage);
            tpSettings.Location = new System.Drawing.Point(4, 14);
            tpSettings.Name = "tpSettings";
            tpSettings.Size = new System.Drawing.Size(1082, 546);
            tpSettings.TabIndex = 19;
            tpSettings.Text = "Settings";
            tpSettings.UseVisualStyleBackColor = true;
            // 
            // label153
            // 
            label153.AutoSize = true;
            label153.Location = new System.Drawing.Point(234, 44);
            label153.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label153.Name = "label153";
            label153.Size = new System.Drawing.Size(18, 15);
            label153.TabIndex = 34;
            label153.Text = "or";
            // 
            // btnFindClientDataDirectory
            // 
            btnFindClientDataDirectory.Location = new System.Drawing.Point(260, 38);
            btnFindClientDataDirectory.Margin = new System.Windows.Forms.Padding(4);
            btnFindClientDataDirectory.Name = "btnFindClientDataDirectory";
            btnFindClientDataDirectory.Size = new System.Drawing.Size(217, 26);
            btnFindClientDataDirectory.TabIndex = 33;
            btnFindClientDataDirectory.Text = "Locate Client Game Folder";
            btnFindClientDataDirectory.UseVisualStyleBackColor = true;
            btnFindClientDataDirectory.Click += btnFindClientDataDirectory_Click;
            // 
            // BtnAdditionalServerDb
            // 
            BtnAdditionalServerDb.Location = new System.Drawing.Point(233, 4);
            BtnAdditionalServerDb.Margin = new System.Windows.Forms.Padding(4);
            BtnAdditionalServerDb.Name = "BtnAdditionalServerDb";
            BtnAdditionalServerDb.Size = new System.Drawing.Size(33, 26);
            BtnAdditionalServerDb.TabIndex = 32;
            BtnAdditionalServerDb.Text = "+";
            BtnAdditionalServerDb.UseVisualStyleBackColor = true;
            BtnAdditionalServerDb.Click += BtnAdditionalServerDb_Click;
            // 
            // lAppVersion
            // 
            lAppVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lAppVersion.AutoSize = true;
            lAppVersion.Location = new System.Drawing.Point(993, 9);
            lAppVersion.Name = "lAppVersion";
            lAppVersion.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            lAppVersion.Size = new System.Drawing.Size(81, 15);
            lAppVersion.TabIndex = 31;
            lAppVersion.Text = "Version 0.0.0.0";
            lAppVersion.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // BtnDeleteProfile
            // 
            BtnDeleteProfile.Location = new System.Drawing.Point(327, 244);
            BtnDeleteProfile.Name = "BtnDeleteProfile";
            BtnDeleteProfile.Size = new System.Drawing.Size(150, 22);
            BtnDeleteProfile.TabIndex = 30;
            BtnDeleteProfile.Text = "Delete profile";
            BtnDeleteProfile.UseVisualStyleBackColor = true;
            BtnDeleteProfile.Click += BtnDeleteProfile_Click;
            // 
            // TSaveProfileName
            // 
            TSaveProfileName.Location = new System.Drawing.Point(485, 207);
            TSaveProfileName.Name = "TSaveProfileName";
            TSaveProfileName.Size = new System.Drawing.Size(209, 23);
            TSaveProfileName.TabIndex = 29;
            // 
            // BtnSaveProfileAs
            // 
            BtnSaveProfileAs.Location = new System.Drawing.Point(327, 208);
            BtnSaveProfileAs.Name = "BtnSaveProfileAs";
            BtnSaveProfileAs.Size = new System.Drawing.Size(150, 22);
            BtnSaveProfileAs.TabIndex = 28;
            BtnSaveProfileAs.Text = "Save profile as";
            BtnSaveProfileAs.UseVisualStyleBackColor = true;
            BtnSaveProfileAs.Click += BtnSaveProfileAs_Click;
            // 
            // BtnLoadProfile
            // 
            BtnLoadProfile.Location = new System.Drawing.Point(327, 181);
            BtnLoadProfile.Name = "BtnLoadProfile";
            BtnLoadProfile.Size = new System.Drawing.Size(150, 22);
            BtnLoadProfile.TabIndex = 27;
            BtnLoadProfile.Text = "Load profile";
            BtnLoadProfile.UseVisualStyleBackColor = true;
            BtnLoadProfile.Click += BtnLoadProfile_Click;
            // 
            // label145
            // 
            label145.AutoSize = true;
            label145.Location = new System.Drawing.Point(9, 163);
            label145.Name = "label145";
            label145.Size = new System.Drawing.Size(80, 15);
            label145.TabIndex = 25;
            label145.Text = "Saved profiles";
            // 
            // LbProfiles
            // 
            LbProfiles.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LbProfiles.FormattingEnabled = true;
            LbProfiles.Location = new System.Drawing.Point(9, 181);
            LbProfiles.Name = "LbProfiles";
            LbProfiles.Size = new System.Drawing.Size(312, 364);
            LbProfiles.TabIndex = 24;
            // 
            // lCurrentPakFile
            // 
            lCurrentPakFile.AutoSize = true;
            lCurrentPakFile.Location = new System.Drawing.Point(9, 68);
            lCurrentPakFile.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lCurrentPakFile.Name = "lCurrentPakFile";
            lCurrentPakFile.Size = new System.Drawing.Size(117, 15);
            lCurrentPakFile.TabIndex = 22;
            lCurrentPakFile.Text = "<no Pak file loaded>";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(485, 44);
            label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(231, 15);
            label8.TabIndex = 21;
            label8.Text = "Used for loading icons and map/zone data";
            // 
            // btnFindGameClient
            // 
            btnFindGameClient.Location = new System.Drawing.Point(9, 38);
            btnFindGameClient.Margin = new System.Windows.Forms.Padding(4);
            btnFindGameClient.Name = "btnFindGameClient";
            btnFindGameClient.Size = new System.Drawing.Size(217, 26);
            btnFindGameClient.TabIndex = 20;
            btnFindGameClient.Text = "Locate Client game_pak";
            btnFindGameClient.UseVisualStyleBackColor = true;
            btnFindGameClient.Click += BtnFindGameClient_Click;
            // 
            // btnOpenServerDB
            // 
            btnOpenServerDB.Location = new System.Drawing.Point(9, 4);
            btnOpenServerDB.Margin = new System.Windows.Forms.Padding(4);
            btnOpenServerDB.Name = "btnOpenServerDB";
            btnOpenServerDB.Size = new System.Drawing.Size(217, 26);
            btnOpenServerDB.TabIndex = 19;
            btnOpenServerDB.Text = "Open (server) DB";
            btnOpenServerDB.UseVisualStyleBackColor = true;
            btnOpenServerDB.Click += BtnOpenServerDB_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(323, 10);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(59, 15);
            label2.TabIndex = 17;
            label2.Text = "Language";
            // 
            // cbItemSearchLanguage
            // 
            cbItemSearchLanguage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cbItemSearchLanguage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cbItemSearchLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbItemSearchLanguage.FormattingEnabled = true;
            cbItemSearchLanguage.Items.AddRange(new object[] { "en_us", "ru", "ko", "zh_cn", "zh_tw", "de", "fr", "ja" });
            cbItemSearchLanguage.Location = new System.Drawing.Point(390, 7);
            cbItemSearchLanguage.Margin = new System.Windows.Forms.Padding(4);
            cbItemSearchLanguage.Name = "cbItemSearchLanguage";
            cbItemSearchLanguage.Size = new System.Drawing.Size(87, 23);
            cbItemSearchLanguage.TabIndex = 18;
            cbItemSearchLanguage.SelectedIndexChanged += CbItemSearchLanguage_SelectedIndexChanged;
            // 
            // tpTables
            // 
            tpTables.BackColor = System.Drawing.Color.Transparent;
            tpTables.Controls.Add(label149);
            tpTables.Controls.Add(CbSimpleSqlSourceDb);
            tpTables.Controls.Add(cbSimpleSQL);
            tpTables.Controls.Add(label29);
            tpTables.Controls.Add(tFilterTables);
            tpTables.Controls.Add(label41);
            tpTables.Controls.Add(btnSimpleSQL);
            tpTables.Controls.Add(dgvSimple);
            tpTables.Controls.Add(lbTableNames);
            tpTables.Location = new System.Drawing.Point(4, 14);
            tpTables.Margin = new System.Windows.Forms.Padding(4);
            tpTables.Name = "tpTables";
            tpTables.Padding = new System.Windows.Forms.Padding(4);
            tpTables.Size = new System.Drawing.Size(1082, 546);
            tpTables.TabIndex = 0;
            tpTables.Text = "Tables and Settings";
            // 
            // label149
            // 
            label149.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            label149.AutoSize = true;
            label149.Location = new System.Drawing.Point(982, 10);
            label149.Name = "label149";
            label149.Size = new System.Drawing.Size(43, 15);
            label149.TabIndex = 27;
            label149.Text = "DB File";
            // 
            // CbSimpleSqlSourceDb
            // 
            CbSimpleSqlSourceDb.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CbSimpleSqlSourceDb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CbSimpleSqlSourceDb.FormattingEnabled = true;
            CbSimpleSqlSourceDb.Location = new System.Drawing.Point(329, 6);
            CbSimpleSqlSourceDb.Name = "CbSimpleSqlSourceDb";
            CbSimpleSqlSourceDb.Size = new System.Drawing.Size(647, 23);
            CbSimpleSqlSourceDb.TabIndex = 26;
            // 
            // cbSimpleSQL
            // 
            cbSimpleSQL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbSimpleSQL.FormattingEnabled = true;
            cbSimpleSQL.Location = new System.Drawing.Point(329, 37);
            cbSimpleSQL.Name = "cbSimpleSQL";
            cbSimpleSQL.Size = new System.Drawing.Size(647, 23);
            cbSimpleSQL.TabIndex = 25;
            cbSimpleSQL.TextChanged += TSimpleSQL_TextChanged;
            cbSimpleSQL.KeyDown += TSimpleSQL_KeyDown;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new System.Drawing.Point(9, 10);
            label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label29.Name = "label29";
            label29.Size = new System.Drawing.Size(33, 15);
            label29.TabIndex = 15;
            label29.Text = "Filter";
            // 
            // tFilterTables
            // 
            tFilterTables.Location = new System.Drawing.Point(64, 7);
            tFilterTables.Margin = new System.Windows.Forms.Padding(4);
            tFilterTables.Name = "tFilterTables";
            tFilterTables.Size = new System.Drawing.Size(257, 23);
            tFilterTables.TabIndex = 14;
            tFilterTables.TextChanged += tFilterTables_TextChanged;
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.ForeColor = System.Drawing.SystemColors.ControlDark;
            label41.Location = new System.Drawing.Point(329, 62);
            label41.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label41.Name = "label41";
            label41.Size = new System.Drawing.Size(555, 15);
            label41.TabIndex = 12;
            label41.Text = "You can click a table to preview, or type a simple SQLite statement above. It is pretty slow on large tables";
            // 
            // btnSimpleSQL
            // 
            btnSimpleSQL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSimpleSQL.Location = new System.Drawing.Point(982, 35);
            btnSimpleSQL.Margin = new System.Windows.Forms.Padding(4);
            btnSimpleSQL.Name = "btnSimpleSQL";
            btnSimpleSQL.Size = new System.Drawing.Size(88, 26);
            btnSimpleSQL.TabIndex = 11;
            btnSimpleSQL.Text = "Run SQL";
            btnSimpleSQL.UseVisualStyleBackColor = true;
            btnSimpleSQL.Click += BtnSimpleSQL_Click;
            // 
            // dgvSimple
            // 
            dgvSimple.AllowUserToAddRows = false;
            dgvSimple.AllowUserToDeleteRows = false;
            dgvSimple.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSimple.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSimple.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvSimple.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            dgvSimple.Location = new System.Drawing.Point(329, 81);
            dgvSimple.Margin = new System.Windows.Forms.Padding(4);
            dgvSimple.MultiSelect = false;
            dgvSimple.Name = "dgvSimple";
            dgvSimple.RowHeadersVisible = false;
            dgvSimple.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            dgvSimple.Size = new System.Drawing.Size(741, 458);
            dgvSimple.TabIndex = 9;
            // 
            // tpCurrentRecord
            // 
            tpCurrentRecord.Controls.Add(labelCurrentDataInfo);
            tpCurrentRecord.Controls.Add(dgvCurrentData);
            tpCurrentRecord.Location = new System.Drawing.Point(4, 14);
            tpCurrentRecord.Margin = new System.Windows.Forms.Padding(4);
            tpCurrentRecord.Name = "tpCurrentRecord";
            tpCurrentRecord.Size = new System.Drawing.Size(1082, 546);
            tpCurrentRecord.TabIndex = 4;
            tpCurrentRecord.Text = "Selected Data";
            tpCurrentRecord.UseVisualStyleBackColor = true;
            // 
            // labelCurrentDataInfo
            // 
            labelCurrentDataInfo.AutoSize = true;
            labelCurrentDataInfo.Location = new System.Drawing.Point(9, 11);
            labelCurrentDataInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelCurrentDataInfo.Name = "labelCurrentDataInfo";
            labelCurrentDataInfo.Size = new System.Drawing.Size(97, 15);
            labelCurrentDataInfo.TabIndex = 4;
            labelCurrentDataInfo.Text = "Nothing selected";
            // 
            // dgvCurrentData
            // 
            dgvCurrentData.AllowUserToAddRows = false;
            dgvCurrentData.AllowUserToDeleteRows = false;
            dgvCurrentData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvCurrentData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCurrentData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvCurrentData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, Column12 });
            dgvCurrentData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            dgvCurrentData.Location = new System.Drawing.Point(9, 30);
            dgvCurrentData.Margin = new System.Windows.Forms.Padding(4);
            dgvCurrentData.MultiSelect = false;
            dgvCurrentData.Name = "dgvCurrentData";
            dgvCurrentData.RowHeadersVisible = false;
            dgvCurrentData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            dgvCurrentData.Size = new System.Drawing.Size(1060, 517);
            dgvCurrentData.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewTextBoxColumn4.FillWeight = 75F;
            dataGridViewTextBoxColumn4.HeaderText = "Field Name";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 92;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Value";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // Column12
            // 
            Column12.HeaderText = "Localized";
            Column12.Name = "Column12";
            // 
            // tpLocalizer
            // 
            tpLocalizer.Controls.Add(label93);
            tpLocalizer.Controls.Add(dgvLocalized);
            tpLocalizer.Controls.Add(tSearchLocalized);
            tpLocalizer.Location = new System.Drawing.Point(4, 14);
            tpLocalizer.Margin = new System.Windows.Forms.Padding(4);
            tpLocalizer.Name = "tpLocalizer";
            tpLocalizer.Padding = new System.Windows.Forms.Padding(4);
            tpLocalizer.Size = new System.Drawing.Size(1082, 546);
            tpLocalizer.TabIndex = 10;
            tpLocalizer.Text = "Localizer";
            tpLocalizer.UseVisualStyleBackColor = true;
            tpLocalizer.Enter += TpLocalizerEnter;
            // 
            // label93
            // 
            label93.AutoSize = true;
            label93.Location = new System.Drawing.Point(6, 15);
            label93.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label93.Name = "label93";
            label93.Size = new System.Drawing.Size(550, 15);
            label93.TabIndex = 12;
            label93.Text = "Enter (partial) text here to search inside the localized texts. Enclose in ='s for exact search. Max 50 results";
            // 
            // dgvLocalized
            // 
            dgvLocalized.AllowUserToAddRows = false;
            dgvLocalized.AllowUserToDeleteRows = false;
            dgvLocalized.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvLocalized.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvLocalized.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvLocalized.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Column48, Column49, Column51, Column50 });
            dgvLocalized.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            dgvLocalized.Location = new System.Drawing.Point(9, 64);
            dgvLocalized.Margin = new System.Windows.Forms.Padding(4);
            dgvLocalized.MultiSelect = false;
            dgvLocalized.Name = "dgvLocalized";
            dgvLocalized.RowHeadersVisible = false;
            dgvLocalized.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            dgvLocalized.Size = new System.Drawing.Size(1060, 483);
            dgvLocalized.TabIndex = 11;
            // 
            // Column48
            // 
            Column48.FillWeight = 15F;
            Column48.HeaderText = "Table";
            Column48.Name = "Column48";
            // 
            // Column49
            // 
            Column49.FillWeight = 15F;
            Column49.HeaderText = "Field";
            Column49.Name = "Column49";
            // 
            // Column51
            // 
            Column51.FillWeight = 20F;
            Column51.HeaderText = "Index (ui_texts key)";
            Column51.Name = "Column51";
            // 
            // Column50
            // 
            Column50.FillWeight = 50F;
            Column50.HeaderText = "Value";
            Column50.Name = "Column50";
            // 
            // tSearchLocalized
            // 
            tSearchLocalized.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tSearchLocalized.Location = new System.Drawing.Point(9, 34);
            tSearchLocalized.Margin = new System.Windows.Forms.Padding(4);
            tSearchLocalized.Name = "tSearchLocalized";
            tSearchLocalized.Size = new System.Drawing.Size(424, 23);
            tSearchLocalized.TabIndex = 10;
            tSearchLocalized.TextChanged += tSearchLocalized_TextChanged;
            // 
            // tpMap
            // 
            tpMap.Controls.Add(groupBox20);
            tpMap.Controls.Add(groupBox19);
            tpMap.Controls.Add(groupBox18);
            tpMap.Controls.Add(groupBox17);
            tpMap.Controls.Add(btnMap);
            tpMap.Location = new System.Drawing.Point(4, 14);
            tpMap.Margin = new System.Windows.Forms.Padding(4);
            tpMap.Name = "tpMap";
            tpMap.Padding = new System.Windows.Forms.Padding(4);
            tpMap.Size = new System.Drawing.Size(1082, 546);
            tpMap.TabIndex = 13;
            tpMap.Text = "Map";
            tpMap.UseVisualStyleBackColor = true;
            // 
            // groupBox20
            // 
            groupBox20.Controls.Add(btnFindAllQuestSpheres);
            groupBox20.Controls.Add(eQuestSignSphereSearch);
            groupBox20.Controls.Add(cbQuestSignSphereSearchShowAll);
            groupBox20.Controls.Add(label130);
            groupBox20.Controls.Add(btnShowEntityAreaShape);
            groupBox20.Controls.Add(btnFindAllHousing);
            groupBox20.Controls.Add(label129);
            groupBox20.Controls.Add(btnFindAllSubzone);
            groupBox20.Controls.Add(label131);
            groupBox20.Location = new System.Drawing.Point(12, 206);
            groupBox20.Name = "groupBox20";
            groupBox20.Size = new System.Drawing.Size(652, 157);
            groupBox20.TabIndex = 61;
            groupBox20.TabStop = false;
            groupBox20.Text = "Areas";
            // 
            // btnFindAllQuestSpheres
            // 
            btnFindAllQuestSpheres.Location = new System.Drawing.Point(7, 23);
            btnFindAllQuestSpheres.Margin = new System.Windows.Forms.Padding(4);
            btnFindAllQuestSpheres.Name = "btnFindAllQuestSpheres";
            btnFindAllQuestSpheres.Size = new System.Drawing.Size(196, 26);
            btnFindAllQuestSpheres.TabIndex = 40;
            btnFindAllQuestSpheres.Text = "Show All Quest Spheres";
            btnFindAllQuestSpheres.UseVisualStyleBackColor = true;
            btnFindAllQuestSpheres.Click += BtnFindAllQuestSpheres_Click;
            // 
            // eQuestSignSphereSearch
            // 
            eQuestSignSphereSearch.Location = new System.Drawing.Point(272, 26);
            eQuestSignSphereSearch.Margin = new System.Windows.Forms.Padding(4);
            eQuestSignSphereSearch.Name = "eQuestSignSphereSearch";
            eQuestSignSphereSearch.Size = new System.Drawing.Size(199, 23);
            eQuestSignSphereSearch.TabIndex = 45;
            // 
            // cbQuestSignSphereSearchShowAll
            // 
            cbQuestSignSphereSearchShowAll.AutoSize = true;
            cbQuestSignSphereSearchShowAll.Location = new System.Drawing.Point(479, 28);
            cbQuestSignSphereSearchShowAll.Margin = new System.Windows.Forms.Padding(4);
            cbQuestSignSphereSearchShowAll.Name = "cbQuestSignSphereSearchShowAll";
            cbQuestSignSphereSearchShowAll.Size = new System.Drawing.Size(116, 19);
            cbQuestSignSphereSearchShowAll.TabIndex = 46;
            cbQuestSignSphereSearchShowAll.Text = "Also show others";
            cbQuestSignSphereSearchShowAll.UseVisualStyleBackColor = true;
            // 
            // label130
            // 
            label130.AutoSize = true;
            label130.Location = new System.Drawing.Point(211, 29);
            label130.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label130.Name = "label130";
            label130.Size = new System.Drawing.Size(52, 15);
            label130.TabIndex = 47;
            label130.Text = "Filter by:";
            // 
            // btnShowEntityAreaShape
            // 
            btnShowEntityAreaShape.Location = new System.Drawing.Point(7, 118);
            btnShowEntityAreaShape.Margin = new System.Windows.Forms.Padding(4);
            btnShowEntityAreaShape.Name = "btnShowEntityAreaShape";
            btnShowEntityAreaShape.Size = new System.Drawing.Size(196, 26);
            btnShowEntityAreaShape.TabIndex = 50;
            btnShowEntityAreaShape.Text = "Show All Entity AreaShape";
            btnShowEntityAreaShape.UseVisualStyleBackColor = true;
            btnShowEntityAreaShape.Click += BtnShowEntityAreaShape_Click;
            // 
            // btnFindAllHousing
            // 
            btnFindAllHousing.Location = new System.Drawing.Point(7, 57);
            btnFindAllHousing.Margin = new System.Windows.Forms.Padding(4);
            btnFindAllHousing.Name = "btnFindAllHousing";
            btnFindAllHousing.Size = new System.Drawing.Size(196, 26);
            btnFindAllHousing.TabIndex = 43;
            btnFindAllHousing.Text = "Show All Housing";
            btnFindAllHousing.UseVisualStyleBackColor = true;
            btnFindAllHousing.Click += BtnFindAllHousing_Click;
            // 
            // label129
            // 
            label129.AutoSize = true;
            label129.Location = new System.Drawing.Point(211, 63);
            label129.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label129.Name = "label129";
            label129.Size = new System.Drawing.Size(117, 15);
            label129.TabIndex = 44;
            label129.Text = "Shows housing areas";
            // 
            // btnFindAllSubzone
            // 
            btnFindAllSubzone.Location = new System.Drawing.Point(7, 81);
            btnFindAllSubzone.Margin = new System.Windows.Forms.Padding(4);
            btnFindAllSubzone.Name = "btnFindAllSubzone";
            btnFindAllSubzone.Size = new System.Drawing.Size(196, 26);
            btnFindAllSubzone.TabIndex = 50;
            btnFindAllSubzone.Text = "Show All Subzone";
            btnFindAllSubzone.UseVisualStyleBackColor = true;
            btnFindAllSubzone.Click += BtnFindAllSubZone_Click;
            // 
            // label131
            // 
            label131.AutoSize = true;
            label131.Location = new System.Drawing.Point(211, 87);
            label131.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label131.Name = "label131";
            label131.Size = new System.Drawing.Size(118, 15);
            label131.TabIndex = 44;
            label131.Text = "Shows subzone areas";
            // 
            // groupBox19
            // 
            groupBox19.Controls.Add(btnFindAllTransferPaths);
            groupBox19.Controls.Add(label128);
            groupBox19.Controls.Add(btnLoadCustomPaths);
            groupBox19.Controls.Add(label148);
            groupBox19.Controls.Add(BtnLoadUntMovement);
            groupBox19.Controls.Add(tExportedObjFilter);
            groupBox19.Location = new System.Drawing.Point(9, 40);
            groupBox19.Name = "groupBox19";
            groupBox19.Size = new System.Drawing.Size(655, 95);
            groupBox19.TabIndex = 60;
            groupBox19.TabStop = false;
            groupBox19.Text = "Paths";
            // 
            // btnFindAllTransferPaths
            // 
            btnFindAllTransferPaths.Location = new System.Drawing.Point(7, 23);
            btnFindAllTransferPaths.Margin = new System.Windows.Forms.Padding(4);
            btnFindAllTransferPaths.Name = "btnFindAllTransferPaths";
            btnFindAllTransferPaths.Size = new System.Drawing.Size(173, 26);
            btnFindAllTransferPaths.TabIndex = 39;
            btnFindAllTransferPaths.Text = "Show All Transfer Paths";
            btnFindAllTransferPaths.UseVisualStyleBackColor = true;
            btnFindAllTransferPaths.Click += BtnFindAllTransferPaths_Click;
            // 
            // label128
            // 
            label128.AutoSize = true;
            label128.Location = new System.Drawing.Point(188, 29);
            label128.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label128.Name = "label128";
            label128.Size = new System.Drawing.Size(283, 15);
            label128.TabIndex = 42;
            label128.Text = "Routes of Airships, Carriage and other fixed pathings";
            // 
            // btnLoadCustomPaths
            // 
            btnLoadCustomPaths.Location = new System.Drawing.Point(7, 57);
            btnLoadCustomPaths.Margin = new System.Windows.Forms.Padding(4);
            btnLoadCustomPaths.Name = "btnLoadCustomPaths";
            btnLoadCustomPaths.Size = new System.Drawing.Size(173, 26);
            btnLoadCustomPaths.TabIndex = 48;
            btnLoadCustomPaths.Text = "Load custom entity path";
            btnLoadCustomPaths.UseVisualStyleBackColor = true;
            btnLoadCustomPaths.Click += BtnLoadCustomPaths_Click;
            // 
            // label148
            // 
            label148.AutoSize = true;
            label148.Location = new System.Drawing.Point(414, 63);
            label148.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label148.Name = "label148";
            label148.Size = new System.Drawing.Size(52, 15);
            label148.TabIndex = 54;
            label148.Text = "Filter by:";
            // 
            // BtnLoadUntMovement
            // 
            BtnLoadUntMovement.Location = new System.Drawing.Point(188, 57);
            BtnLoadUntMovement.Margin = new System.Windows.Forms.Padding(4);
            BtnLoadUntMovement.Name = "BtnLoadUntMovement";
            BtnLoadUntMovement.Size = new System.Drawing.Size(218, 26);
            BtnLoadUntMovement.TabIndex = 52;
            BtnLoadUntMovement.Text = "Load exported unit movement";
            BtnLoadUntMovement.UseVisualStyleBackColor = true;
            BtnLoadUntMovement.Click += BtnLoadUntMovement_Click;
            // 
            // tExportedObjFilter
            // 
            tExportedObjFilter.Location = new System.Drawing.Point(468, 60);
            tExportedObjFilter.Margin = new System.Windows.Forms.Padding(4);
            tExportedObjFilter.Name = "tExportedObjFilter";
            tExportedObjFilter.Size = new System.Drawing.Size(180, 23);
            tExportedObjFilter.TabIndex = 53;
            // 
            // groupBox18
            // 
            groupBox18.Controls.Add(btnLoadCustomAAEmuJson);
            groupBox18.Controls.Add(btnLoadAAEmuWater);
            groupBox18.Location = new System.Drawing.Point(12, 369);
            groupBox18.Name = "groupBox18";
            groupBox18.Size = new System.Drawing.Size(652, 64);
            groupBox18.TabIndex = 59;
            groupBox18.TabStop = false;
            groupBox18.Text = "Load AAEmu data";
            // 
            // btnLoadCustomAAEmuJson
            // 
            btnLoadCustomAAEmuJson.Location = new System.Drawing.Point(7, 23);
            btnLoadCustomAAEmuJson.Margin = new System.Windows.Forms.Padding(4);
            btnLoadCustomAAEmuJson.Name = "btnLoadCustomAAEmuJson";
            btnLoadCustomAAEmuJson.Size = new System.Drawing.Size(268, 26);
            btnLoadCustomAAEmuJson.TabIndex = 49;
            btnLoadCustomAAEmuJson.Text = "Load custom AAEmu json entity data";
            btnLoadCustomAAEmuJson.UseVisualStyleBackColor = true;
            btnLoadCustomAAEmuJson.Click += BtnLoadCustomAAEmuJson_Click;
            // 
            // btnLoadAAEmuWater
            // 
            btnLoadAAEmuWater.Location = new System.Drawing.Point(283, 23);
            btnLoadAAEmuWater.Margin = new System.Windows.Forms.Padding(4);
            btnLoadAAEmuWater.Name = "btnLoadAAEmuWater";
            btnLoadAAEmuWater.Size = new System.Drawing.Size(268, 26);
            btnLoadAAEmuWater.TabIndex = 51;
            btnLoadAAEmuWater.Text = "Load AAEmu json water data";
            btnLoadAAEmuWater.UseVisualStyleBackColor = true;
            btnLoadAAEmuWater.Click += BtnLoadAAEmuWater_Click;
            // 
            // groupBox17
            // 
            groupBox17.Controls.Add(BtnLoadDoodadsFromPak);
            groupBox17.Controls.Add(cbLoadFromInstanceSelect);
            groupBox17.Controls.Add(BtnLoadNpcSpawnersFromPak);
            groupBox17.Location = new System.Drawing.Point(9, 141);
            groupBox17.Name = "groupBox17";
            groupBox17.Size = new System.Drawing.Size(655, 57);
            groupBox17.TabIndex = 58;
            groupBox17.TabStop = false;
            groupBox17.Text = "Load from game_pak design data";
            // 
            // BtnLoadDoodadsFromPak
            // 
            BtnLoadDoodadsFromPak.Location = new System.Drawing.Point(210, 20);
            BtnLoadDoodadsFromPak.Margin = new System.Windows.Forms.Padding(4);
            BtnLoadDoodadsFromPak.Name = "BtnLoadDoodadsFromPak";
            BtnLoadDoodadsFromPak.Size = new System.Drawing.Size(137, 26);
            BtnLoadDoodadsFromPak.TabIndex = 55;
            BtnLoadDoodadsFromPak.Text = "Load Doodads";
            BtnLoadDoodadsFromPak.UseVisualStyleBackColor = true;
            BtnLoadDoodadsFromPak.Click += BtnLoadDoodadsFromPak_Click;
            // 
            // cbLoadFromInstanceSelect
            // 
            cbLoadFromInstanceSelect.DropDownHeight = 240;
            cbLoadFromInstanceSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbLoadFromInstanceSelect.DropDownWidth = 200;
            cbLoadFromInstanceSelect.Enabled = false;
            cbLoadFromInstanceSelect.FormattingEnabled = true;
            cbLoadFromInstanceSelect.IntegralHeight = false;
            cbLoadFromInstanceSelect.Location = new System.Drawing.Point(7, 23);
            cbLoadFromInstanceSelect.Margin = new System.Windows.Forms.Padding(4);
            cbLoadFromInstanceSelect.Name = "cbLoadFromInstanceSelect";
            cbLoadFromInstanceSelect.Size = new System.Drawing.Size(199, 23);
            cbLoadFromInstanceSelect.TabIndex = 57;
            // 
            // BtnLoadNpcSpawnersFromPak
            // 
            BtnLoadNpcSpawnersFromPak.Location = new System.Drawing.Point(355, 20);
            BtnLoadNpcSpawnersFromPak.Margin = new System.Windows.Forms.Padding(4);
            BtnLoadNpcSpawnersFromPak.Name = "BtnLoadNpcSpawnersFromPak";
            BtnLoadNpcSpawnersFromPak.Size = new System.Drawing.Size(148, 26);
            BtnLoadNpcSpawnersFromPak.TabIndex = 56;
            BtnLoadNpcSpawnersFromPak.Text = "Load NPC Spawners";
            BtnLoadNpcSpawnersFromPak.UseVisualStyleBackColor = true;
            BtnLoadNpcSpawnersFromPak.Click += BtnLoadNpcSpawnersFromPak_Click;
            // 
            // btnMap
            // 
            btnMap.Location = new System.Drawing.Point(16, 8);
            btnMap.Margin = new System.Windows.Forms.Padding(4);
            btnMap.Name = "btnMap";
            btnMap.Size = new System.Drawing.Size(127, 26);
            btnMap.TabIndex = 3;
            btnMap.Text = "Open Map";
            btnMap.UseVisualStyleBackColor = true;
            btnMap.Click += BtnMap_Click;
            // 
            // tpV1
            // 
            tpV1.Controls.Add(btnExportDoodadSpawnData);
            tpV1.Controls.Add(btnExportNPCSpawnData);
            tpV1.Controls.Add(btnExportDataForVieweD);
            tpV1.Controls.Add(lSpace);
            tpV1.Location = new System.Drawing.Point(4, 14);
            tpV1.Margin = new System.Windows.Forms.Padding(4);
            tpV1.Name = "tpV1";
            tpV1.Padding = new System.Windows.Forms.Padding(4);
            tpV1.Size = new System.Drawing.Size(1082, 546);
            tpV1.TabIndex = 11;
            tpV1.Text = "|";
            tpV1.UseVisualStyleBackColor = true;
            // 
            // btnExportDoodadSpawnData
            // 
            btnExportDoodadSpawnData.Location = new System.Drawing.Point(8, 79);
            btnExportDoodadSpawnData.Margin = new System.Windows.Forms.Padding(4);
            btnExportDoodadSpawnData.Name = "btnExportDoodadSpawnData";
            btnExportDoodadSpawnData.Size = new System.Drawing.Size(194, 26);
            btnExportDoodadSpawnData.TabIndex = 4;
            btnExportDoodadSpawnData.Text = "Export Doodad Spawn Data";
            btnExportDoodadSpawnData.UseVisualStyleBackColor = true;
            btnExportDoodadSpawnData.Click += BtnExportDoodadSpawnData_Click;
            // 
            // btnExportNPCSpawnData
            // 
            btnExportNPCSpawnData.Location = new System.Drawing.Point(8, 112);
            btnExportNPCSpawnData.Margin = new System.Windows.Forms.Padding(4);
            btnExportNPCSpawnData.Name = "btnExportNPCSpawnData";
            btnExportNPCSpawnData.Size = new System.Drawing.Size(194, 26);
            btnExportNPCSpawnData.TabIndex = 3;
            btnExportNPCSpawnData.Text = "Export NPC Spawn Data";
            btnExportNPCSpawnData.UseVisualStyleBackColor = true;
            btnExportNPCSpawnData.Click += BtnExportNPCSpawnData_Click;
            // 
            // btnExportDataForVieweD
            // 
            btnExportDataForVieweD.Location = new System.Drawing.Point(8, 145);
            btnExportDataForVieweD.Margin = new System.Windows.Forms.Padding(4);
            btnExportDataForVieweD.Name = "btnExportDataForVieweD";
            btnExportDataForVieweD.Size = new System.Drawing.Size(194, 26);
            btnExportDataForVieweD.TabIndex = 1;
            btnExportDataForVieweD.Text = "Export Data for VieweD";
            btnExportDataForVieweD.UseVisualStyleBackColor = true;
            btnExportDataForVieweD.Click += BtnExportDataForVieweD_Click;
            // 
            // lSpace
            // 
            lSpace.AutoSize = true;
            lSpace.Location = new System.Drawing.Point(80, 38);
            lSpace.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSpace.Name = "lSpace";
            lSpace.Size = new System.Drawing.Size(138, 15);
            lSpace.TabIndex = 0;
            lSpace.Text = "Space, the final divider ...";
            // 
            // tpAchievements
            // 
            tpAchievements.Controls.Add(LAchievementReward);
            tpAchievements.Controls.Add(LAchievementIcon);
            tpAchievements.Controls.Add(RtAchievementInfo);
            tpAchievements.Controls.Add(BtnAchievementFilter);
            tpAchievements.Controls.Add(TSearchAchievements);
            tpAchievements.Controls.Add(TvAchievements);
            tpAchievements.Location = new System.Drawing.Point(4, 14);
            tpAchievements.Name = "tpAchievements";
            tpAchievements.Padding = new System.Windows.Forms.Padding(3);
            tpAchievements.Size = new System.Drawing.Size(1082, 546);
            tpAchievements.TabIndex = 20;
            tpAchievements.Text = "Achievements";
            tpAchievements.UseVisualStyleBackColor = true;
            // 
            // LAchievementReward
            // 
            LAchievementReward.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            LAchievementReward.Location = new System.Drawing.Point(400, 100);
            LAchievementReward.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LAchievementReward.Name = "LAchievementReward";
            LAchievementReward.Size = new System.Drawing.Size(64, 60);
            LAchievementReward.TabIndex = 13;
            LAchievementReward.Text = "No Reward";
            LAchievementReward.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LAchievementIcon
            // 
            LAchievementIcon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            LAchievementIcon.Location = new System.Drawing.Point(400, 40);
            LAchievementIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LAchievementIcon.Name = "LAchievementIcon";
            LAchievementIcon.Size = new System.Drawing.Size(64, 60);
            LAchievementIcon.TabIndex = 12;
            LAchievementIcon.Text = "Icon";
            LAchievementIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RtAchievementInfo
            // 
            RtAchievementInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            RtAchievementInfo.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            RtAchievementInfo.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            RtAchievementInfo.Location = new System.Drawing.Point(472, 40);
            RtAchievementInfo.Margin = new System.Windows.Forms.Padding(4);
            RtAchievementInfo.Name = "RtAchievementInfo";
            RtAchievementInfo.Size = new System.Drawing.Size(601, 499);
            RtAchievementInfo.TabIndex = 11;
            RtAchievementInfo.Text = "";
            // 
            // BtnAchievementFilter
            // 
            BtnAchievementFilter.Location = new System.Drawing.Point(309, 13);
            BtnAchievementFilter.Name = "BtnAchievementFilter";
            BtnAchievementFilter.Size = new System.Drawing.Size(75, 22);
            BtnAchievementFilter.TabIndex = 2;
            BtnAchievementFilter.Text = "Filter";
            BtnAchievementFilter.UseVisualStyleBackColor = true;
            BtnAchievementFilter.Click += BtnAchievementFilter_Click;
            // 
            // TSearchAchievements
            // 
            TSearchAchievements.Location = new System.Drawing.Point(8, 13);
            TSearchAchievements.Name = "TSearchAchievements";
            TSearchAchievements.Size = new System.Drawing.Size(295, 23);
            TSearchAchievements.TabIndex = 1;
            TSearchAchievements.KeyDown += TSearchAchievements_KeyDown;
            // 
            // TvAchievements
            // 
            TvAchievements.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            TvAchievements.Location = new System.Drawing.Point(8, 40);
            TvAchievements.Name = "TvAchievements";
            TvAchievements.Size = new System.Drawing.Size(376, 500);
            TvAchievements.TabIndex = 0;
            TvAchievements.AfterSelect += TvAchievements_AfterSelect;
            // 
            // tpBuffs
            // 
            tpBuffs.Controls.Add(cbSearchBuffs);
            tpBuffs.Controls.Add(groupBox14);
            tpBuffs.Controls.Add(btnSearchBuffs);
            tpBuffs.Controls.Add(label115);
            tpBuffs.Controls.Add(dgvBuffs);
            tpBuffs.Location = new System.Drawing.Point(4, 14);
            tpBuffs.Margin = new System.Windows.Forms.Padding(4);
            tpBuffs.Name = "tpBuffs";
            tpBuffs.Size = new System.Drawing.Size(1082, 546);
            tpBuffs.TabIndex = 12;
            tpBuffs.Text = "Buffs";
            tpBuffs.UseVisualStyleBackColor = true;
            // 
            // cbSearchBuffs
            // 
            cbSearchBuffs.FormattingEnabled = true;
            cbSearchBuffs.Location = new System.Drawing.Point(107, 11);
            cbSearchBuffs.Name = "cbSearchBuffs";
            cbSearchBuffs.Size = new System.Drawing.Size(165, 23);
            cbSearchBuffs.TabIndex = 24;
            cbSearchBuffs.SelectedIndexChanged += TSearchBuffs_TextChanged;
            cbSearchBuffs.TextUpdate += TSearchBuffs_TextChanged;
            cbSearchBuffs.KeyDown += TSearchBuffs_KeyDown;
            // 
            // groupBox14
            // 
            groupBox14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox14.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox14.Controls.Add(splitContainer2);
            groupBox14.Controls.Add(lBuffAddGMCommand);
            groupBox14.Controls.Add(lBuffTags);
            groupBox14.Controls.Add(label117);
            groupBox14.Controls.Add(lBuffDuration);
            groupBox14.Controls.Add(label119);
            groupBox14.Controls.Add(label109);
            groupBox14.Controls.Add(rtBuffDesc);
            groupBox14.Controls.Add(buffIcon);
            groupBox14.Controls.Add(lBuffName);
            groupBox14.Controls.Add(label105);
            groupBox14.Controls.Add(lBuffId);
            groupBox14.Controls.Add(label113);
            groupBox14.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox14.Location = new System.Drawing.Point(378, 8);
            groupBox14.Margin = new System.Windows.Forms.Padding(4);
            groupBox14.Name = "groupBox14";
            groupBox14.Padding = new System.Windows.Forms.Padding(4);
            groupBox14.Size = new System.Drawing.Size(700, 538);
            groupBox14.TabIndex = 12;
            groupBox14.TabStop = false;
            groupBox14.Text = "Buff Info";
            // 
            // splitContainer2
            // 
            splitContainer2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitContainer2.Location = new System.Drawing.Point(7, 179);
            splitContainer2.Margin = new System.Windows.Forms.Padding(4);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(cbBuffsHideEmpty);
            splitContainer2.Panel1.Controls.Add(label85);
            splitContainer2.Panel1.Controls.Add(tvBuffTriggers);
            splitContainer2.Panel1MinSize = 100;
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(label97);
            splitContainer2.Panel2.Controls.Add(flpBuff);
            splitContainer2.Size = new System.Drawing.Size(686, 305);
            splitContainer2.SplitterDistance = 316;
            splitContainer2.SplitterWidth = 5;
            splitContainer2.TabIndex = 21;
            // 
            // cbBuffsHideEmpty
            // 
            cbBuffsHideEmpty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cbBuffsHideEmpty.AutoSize = true;
            cbBuffsHideEmpty.Location = new System.Drawing.Point(224, 5);
            cbBuffsHideEmpty.Margin = new System.Windows.Forms.Padding(4);
            cbBuffsHideEmpty.Name = "cbBuffsHideEmpty";
            cbBuffsHideEmpty.Size = new System.Drawing.Size(88, 19);
            cbBuffsHideEmpty.TabIndex = 22;
            cbBuffsHideEmpty.Text = "Hide Empty";
            cbBuffsHideEmpty.UseVisualStyleBackColor = true;
            cbBuffsHideEmpty.CheckedChanged += CbBuffsHideEmpty_CheckedChanged;
            // 
            // label85
            // 
            label85.AutoSize = true;
            label85.Location = new System.Drawing.Point(4, 6);
            label85.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label85.Name = "label85";
            label85.Size = new System.Drawing.Size(100, 15);
            label85.TabIndex = 6;
            label85.Text = "Stats and Triggers";
            // 
            // tvBuffTriggers
            // 
            tvBuffTriggers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvBuffTriggers.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tvBuffTriggers.ContextMenuStrip = tvPopup;
            tvBuffTriggers.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tvBuffTriggers.ImageIndex = 0;
            tvBuffTriggers.ImageList = ilMiniIcons;
            tvBuffTriggers.ItemHeight = 24;
            tvBuffTriggers.Location = new System.Drawing.Point(4, 24);
            tvBuffTriggers.Margin = new System.Windows.Forms.Padding(4);
            tvBuffTriggers.Name = "tvBuffTriggers";
            tvBuffTriggers.SelectedImageIndex = 0;
            tvBuffTriggers.Size = new System.Drawing.Size(308, 276);
            tvBuffTriggers.TabIndex = 20;
            tvBuffTriggers.DoubleClick += TvBuffTriggers_DoubleClick;
            // 
            // tvPopup
            // 
            tvPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tvPopupMenuName, toolStripSeparator5, tvPopupCopyTree, tvPopupCopyNode });
            tvPopup.Name = "tvPopup";
            tvPopup.Size = new System.Drawing.Size(181, 76);
            tvPopup.Opening += tvPopup_Opening;
            tvPopup.ItemClicked += tvPopup_ItemClicked;
            // 
            // tvPopupMenuName
            // 
            tvPopupMenuName.Name = "tvPopupMenuName";
            tvPopupMenuName.Size = new System.Drawing.Size(180, 22);
            tvPopupMenuName.Text = "toolStripMenuItem2";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(177, 6);
            // 
            // tvPopupCopyTree
            // 
            tvPopupCopyTree.Name = "tvPopupCopyTree";
            tvPopupCopyTree.Size = new System.Drawing.Size(180, 22);
            tvPopupCopyTree.Text = "toolStripMenuItem2";
            // 
            // tvPopupCopyNode
            // 
            tvPopupCopyNode.Name = "tvPopupCopyNode";
            tvPopupCopyNode.Size = new System.Drawing.Size(180, 22);
            tvPopupCopyNode.Text = "toolStripMenuItem2";
            // 
            // ilMiniIcons
            // 
            ilMiniIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            ilMiniIcons.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ilMiniIcons.ImageStream");
            ilMiniIcons.TransparentColor = System.Drawing.Color.Transparent;
            ilMiniIcons.Images.SetKeyName(0, "blank24.png");
            ilMiniIcons.Images.SetKeyName(1, "icon_question_yellow.png");
            ilMiniIcons.Images.SetKeyName(2, "icon_exclamation_yellow.png");
            ilMiniIcons.Images.SetKeyName(3, "icon_exclamation_green.png");
            ilMiniIcons.Images.SetKeyName(4, "icon_exclamation_blue.png");
            // 
            // label97
            // 
            label97.AutoSize = true;
            label97.Location = new System.Drawing.Point(4, 9);
            label97.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label97.Name = "label97";
            label97.Size = new System.Drawing.Size(73, 15);
            label97.TabIndex = 5;
            label97.Text = "Other Values";
            // 
            // flpBuff
            // 
            flpBuff.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            flpBuff.AutoScroll = true;
            flpBuff.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            flpBuff.Location = new System.Drawing.Point(4, 28);
            flpBuff.Margin = new System.Windows.Forms.Padding(4);
            flpBuff.Name = "flpBuff";
            flpBuff.Size = new System.Drawing.Size(323, 272);
            flpBuff.TabIndex = 2;
            // 
            // lBuffAddGMCommand
            // 
            lBuffAddGMCommand.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lBuffAddGMCommand.AutoSize = true;
            lBuffAddGMCommand.Location = new System.Drawing.Point(7, 516);
            lBuffAddGMCommand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lBuffAddGMCommand.Name = "lBuffAddGMCommand";
            lBuffAddGMCommand.Size = new System.Drawing.Size(83, 15);
            lBuffAddGMCommand.TabIndex = 19;
            lBuffAddGMCommand.Text = "/addbuff <id>";
            // 
            // lBuffTags
            // 
            lBuffTags.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lBuffTags.AutoSize = true;
            lBuffTags.Location = new System.Drawing.Point(63, 487);
            lBuffTags.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lBuffTags.Name = "lBuffTags";
            lBuffTags.Size = new System.Drawing.Size(22, 15);
            lBuffTags.TabIndex = 18;
            lBuffTags.Text = "???";
            // 
            // label117
            // 
            label117.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label117.AutoSize = true;
            label117.Location = new System.Drawing.Point(7, 487);
            label117.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label117.Name = "label117";
            label117.Size = new System.Drawing.Size(31, 15);
            label117.TabIndex = 17;
            label117.Text = "Tags";
            // 
            // lBuffDuration
            // 
            lBuffDuration.AutoSize = true;
            lBuffDuration.Location = new System.Drawing.Point(68, 56);
            lBuffDuration.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lBuffDuration.Name = "lBuffDuration";
            lBuffDuration.Size = new System.Drawing.Size(22, 15);
            lBuffDuration.TabIndex = 16;
            lBuffDuration.Text = "???";
            // 
            // label119
            // 
            label119.AutoSize = true;
            label119.Location = new System.Drawing.Point(7, 56);
            label119.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label119.Name = "label119";
            label119.Size = new System.Drawing.Size(53, 15);
            label119.TabIndex = 15;
            label119.Text = "Duration";
            // 
            // label109
            // 
            label109.AutoSize = true;
            label109.Location = new System.Drawing.Point(7, 80);
            label109.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label109.Name = "label109";
            label109.Size = new System.Drawing.Size(67, 15);
            label109.TabIndex = 14;
            label109.Text = "Description";
            // 
            // rtBuffDesc
            // 
            rtBuffDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtBuffDesc.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            rtBuffDesc.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            rtBuffDesc.Location = new System.Drawing.Point(10, 98);
            rtBuffDesc.Margin = new System.Windows.Forms.Padding(4);
            rtBuffDesc.Name = "rtBuffDesc";
            rtBuffDesc.Size = new System.Drawing.Size(682, 73);
            rtBuffDesc.TabIndex = 13;
            rtBuffDesc.Text = "";
            // 
            // buffIcon
            // 
            buffIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            buffIcon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            buffIcon.Location = new System.Drawing.Point(618, 19);
            buffIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            buffIcon.Name = "buffIcon";
            buffIcon.Size = new System.Drawing.Size(75, 74);
            buffIcon.TabIndex = 12;
            buffIcon.Text = "???";
            buffIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lBuffName
            // 
            lBuffName.AutoSize = true;
            lBuffName.Location = new System.Drawing.Point(68, 36);
            lBuffName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lBuffName.Name = "lBuffName";
            lBuffName.Size = new System.Drawing.Size(34, 15);
            lBuffName.TabIndex = 4;
            lBuffName.Text = "none";
            // 
            // label105
            // 
            label105.AutoSize = true;
            label105.Location = new System.Drawing.Point(7, 36);
            label105.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label105.Name = "label105";
            label105.Size = new System.Drawing.Size(39, 15);
            label105.TabIndex = 3;
            label105.Text = "Name";
            // 
            // lBuffId
            // 
            lBuffId.AutoSize = true;
            lBuffId.Location = new System.Drawing.Point(68, 19);
            lBuffId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lBuffId.Name = "lBuffId";
            lBuffId.Size = new System.Drawing.Size(13, 15);
            lBuffId.TabIndex = 1;
            lBuffId.Text = "0";
            // 
            // label113
            // 
            label113.AutoSize = true;
            label113.Location = new System.Drawing.Point(7, 19);
            label113.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label113.Name = "label113";
            label113.Size = new System.Drawing.Size(35, 15);
            label113.TabIndex = 0;
            label113.Text = "Index";
            // 
            // btnSearchBuffs
            // 
            btnSearchBuffs.Enabled = false;
            btnSearchBuffs.Location = new System.Drawing.Point(279, 8);
            btnSearchBuffs.Margin = new System.Windows.Forms.Padding(4);
            btnSearchBuffs.Name = "btnSearchBuffs";
            btnSearchBuffs.Size = new System.Drawing.Size(92, 26);
            btnSearchBuffs.TabIndex = 11;
            btnSearchBuffs.Text = "Search";
            btnSearchBuffs.UseVisualStyleBackColor = true;
            btnSearchBuffs.Click += BtnSearchBuffs_Click;
            // 
            // label115
            // 
            label115.AutoSize = true;
            label115.Location = new System.Drawing.Point(9, 14);
            label115.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label115.Name = "label115";
            label115.Size = new System.Drawing.Size(92, 15);
            label115.TabIndex = 10;
            label115.Text = "Buff Name or ID";
            // 
            // dgvBuffs
            // 
            dgvBuffs.AllowUserToAddRows = false;
            dgvBuffs.AllowUserToDeleteRows = false;
            dgvBuffs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            dgvBuffs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvBuffs.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvBuffs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuffs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn21, dataGridViewTextBoxColumn24, Column52 });
            dgvBuffs.Location = new System.Drawing.Point(9, 46);
            dgvBuffs.Margin = new System.Windows.Forms.Padding(4);
            dgvBuffs.Name = "dgvBuffs";
            dgvBuffs.ReadOnly = true;
            dgvBuffs.RowHeadersVisible = false;
            dgvBuffs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBuffs.Size = new System.Drawing.Size(362, 501);
            dgvBuffs.TabIndex = 8;
            dgvBuffs.SelectionChanged += DgvBuffs_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            dataGridViewTextBoxColumn21.HeaderText = "ID";
            dataGridViewTextBoxColumn21.MinimumWidth = 50;
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            dataGridViewTextBoxColumn21.ReadOnly = true;
            dataGridViewTextBoxColumn21.Width = 50;
            // 
            // dataGridViewTextBoxColumn24
            // 
            dataGridViewTextBoxColumn24.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn24.HeaderText = "Name";
            dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
            dataGridViewTextBoxColumn24.ReadOnly = true;
            // 
            // Column52
            // 
            Column52.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            Column52.HeaderText = "Duration";
            Column52.MinimumWidth = 75;
            Column52.Name = "Column52";
            Column52.ReadOnly = true;
            Column52.Width = 75;
            // 
            // tpDoodads
            // 
            tpDoodads.Controls.Add(cbSearchDoodads);
            tpDoodads.Controls.Add(tcDoodads);
            tpDoodads.Controls.Add(btnSearchDoodads);
            tpDoodads.Controls.Add(label46);
            tpDoodads.Controls.Add(dgvDoodads);
            tpDoodads.Location = new System.Drawing.Point(4, 14);
            tpDoodads.Margin = new System.Windows.Forms.Padding(4);
            tpDoodads.Name = "tpDoodads";
            tpDoodads.Padding = new System.Windows.Forms.Padding(4);
            tpDoodads.Size = new System.Drawing.Size(1082, 546);
            tpDoodads.TabIndex = 8;
            tpDoodads.Text = "Doodads";
            tpDoodads.UseVisualStyleBackColor = true;
            // 
            // cbSearchDoodads
            // 
            cbSearchDoodads.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbSearchDoodads.FormattingEnabled = true;
            cbSearchDoodads.Location = new System.Drawing.Point(258, 12);
            cbSearchDoodads.Name = "cbSearchDoodads";
            cbSearchDoodads.Size = new System.Drawing.Size(314, 23);
            cbSearchDoodads.TabIndex = 23;
            cbSearchDoodads.SelectedIndexChanged += TSearchDoodads_TextChanged;
            cbSearchDoodads.TextChanged += TSearchDoodads_TextChanged;
            cbSearchDoodads.KeyDown += TSearchDoodads_KeyDown;
            // 
            // tcDoodads
            // 
            tcDoodads.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            tcDoodads.Controls.Add(tpDoodadInfo);
            tcDoodads.Controls.Add(tpDoodadFunctions);
            tcDoodads.Controls.Add(tpDoodadTools);
            tcDoodads.Controls.Add(tpDoodadWorkflow);
            tcDoodads.Dock = System.Windows.Forms.DockStyle.Right;
            tcDoodads.Location = new System.Drawing.Point(679, 4);
            tcDoodads.Margin = new System.Windows.Forms.Padding(4);
            tcDoodads.Multiline = true;
            tcDoodads.Name = "tcDoodads";
            tcDoodads.SelectedIndex = 0;
            tcDoodads.Size = new System.Drawing.Size(399, 538);
            tcDoodads.TabIndex = 15;
            // 
            // tpDoodadInfo
            // 
            tpDoodadInfo.Controls.Add(groupBox9);
            tpDoodadInfo.Controls.Add(groupBox8);
            tpDoodadInfo.Location = new System.Drawing.Point(4, 4);
            tpDoodadInfo.Margin = new System.Windows.Forms.Padding(4);
            tpDoodadInfo.Name = "tpDoodadInfo";
            tpDoodadInfo.Padding = new System.Windows.Forms.Padding(4);
            tpDoodadInfo.Size = new System.Drawing.Size(391, 510);
            tpDoodadInfo.TabIndex = 1;
            tpDoodadInfo.Text = "Doodad";
            tpDoodadInfo.UseVisualStyleBackColor = true;
            // 
            // groupBox9
            // 
            groupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox9.Controls.Add(lDoodadGroupRemovedByHouse);
            groupBox9.Controls.Add(label77);
            groupBox9.Controls.Add(lDoodadGroupGuardOnFieldTime);
            groupBox9.Controls.Add(label72);
            groupBox9.Controls.Add(lDoodadGroupIsExport);
            groupBox9.Controls.Add(label56);
            groupBox9.Controls.Add(label62);
            groupBox9.Controls.Add(lDoodadGroupName);
            groupBox9.Controls.Add(label68);
            groupBox9.Controls.Add(label70);
            groupBox9.Location = new System.Drawing.Point(4, 421);
            groupBox9.Margin = new System.Windows.Forms.Padding(4);
            groupBox9.Name = "groupBox9";
            groupBox9.Padding = new System.Windows.Forms.Padding(4);
            groupBox9.Size = new System.Drawing.Size(383, 92);
            groupBox9.TabIndex = 13;
            groupBox9.TabStop = false;
            groupBox9.Text = "Doodad Group Info";
            // 
            // lDoodadGroupRemovedByHouse
            // 
            lDoodadGroupRemovedByHouse.AutoSize = true;
            lDoodadGroupRemovedByHouse.Location = new System.Drawing.Point(135, 64);
            lDoodadGroupRemovedByHouse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGroupRemovedByHouse.Name = "lDoodadGroupRemovedByHouse";
            lDoodadGroupRemovedByHouse.Size = new System.Drawing.Size(13, 15);
            lDoodadGroupRemovedByHouse.TabIndex = 42;
            lDoodadGroupRemovedByHouse.Text = "0";
            // 
            // label77
            // 
            label77.AutoSize = true;
            label77.Location = new System.Drawing.Point(7, 64);
            label77.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label77.Name = "label77";
            label77.Size = new System.Drawing.Size(110, 15);
            label77.TabIndex = 41;
            label77.Text = "Removed By House";
            // 
            // lDoodadGroupGuardOnFieldTime
            // 
            lDoodadGroupGuardOnFieldTime.AutoSize = true;
            lDoodadGroupGuardOnFieldTime.Location = new System.Drawing.Point(135, 49);
            lDoodadGroupGuardOnFieldTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGroupGuardOnFieldTime.Name = "lDoodadGroupGuardOnFieldTime";
            lDoodadGroupGuardOnFieldTime.Size = new System.Drawing.Size(13, 15);
            lDoodadGroupGuardOnFieldTime.TabIndex = 40;
            lDoodadGroupGuardOnFieldTime.Text = "0";
            // 
            // label72
            // 
            label72.AutoSize = true;
            label72.Location = new System.Drawing.Point(7, 49);
            label72.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label72.Name = "label72";
            label72.Size = new System.Drawing.Size(116, 15);
            label72.TabIndex = 39;
            label72.Text = "Guard On Field Time";
            // 
            // lDoodadGroupIsExport
            // 
            lDoodadGroupIsExport.AutoSize = true;
            lDoodadGroupIsExport.Location = new System.Drawing.Point(135, 34);
            lDoodadGroupIsExport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGroupIsExport.Name = "lDoodadGroupIsExport";
            lDoodadGroupIsExport.Size = new System.Drawing.Size(13, 15);
            lDoodadGroupIsExport.TabIndex = 38;
            lDoodadGroupIsExport.Text = "0";
            // 
            // label56
            // 
            label56.AutoSize = true;
            label56.Location = new System.Drawing.Point(7, 34);
            label56.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label56.Name = "label56";
            label56.Size = new System.Drawing.Size(51, 15);
            label56.TabIndex = 37;
            label56.Text = "Is Export";
            // 
            // label62
            // 
            label62.AutoSize = true;
            label62.Location = new System.Drawing.Point(107, 95);
            label62.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label62.Name = "label62";
            label62.Size = new System.Drawing.Size(13, 15);
            label62.TabIndex = 35;
            label62.Text = "0";
            // 
            // lDoodadGroupName
            // 
            lDoodadGroupName.AutoSize = true;
            lDoodadGroupName.Location = new System.Drawing.Point(135, 19);
            lDoodadGroupName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGroupName.Name = "lDoodadGroupName";
            lDoodadGroupName.Size = new System.Drawing.Size(50, 15);
            lDoodadGroupName.TabIndex = 36;
            lDoodadGroupName.Text = "<none>";
            // 
            // label68
            // 
            label68.AutoSize = true;
            label68.Location = new System.Drawing.Point(7, 95);
            label68.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label68.Name = "label68";
            label68.Size = new System.Drawing.Size(54, 15);
            label68.TabIndex = 34;
            label68.Text = "Target ID";
            // 
            // label70
            // 
            label70.AutoSize = true;
            label70.Location = new System.Drawing.Point(7, 19);
            label70.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label70.Name = "label70";
            label70.Size = new System.Drawing.Size(39, 15);
            label70.TabIndex = 34;
            label70.Text = "Name";
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(lDoodadSaveIndun);
            groupBox8.Controls.Add(label55);
            groupBox8.Controls.Add(lDoodadRestrictZoneID);
            groupBox8.Controls.Add(label126);
            groupBox8.Controls.Add(lDoodadNoCollision);
            groupBox8.Controls.Add(label124);
            groupBox8.Controls.Add(lDoodadDespawnOnCollision);
            groupBox8.Controls.Add(label122);
            groupBox8.Controls.Add(lDoodadGrowthTime);
            groupBox8.Controls.Add(label120);
            groupBox8.Controls.Add(lDoodadFactionID);
            groupBox8.Controls.Add(label118);
            groupBox8.Controls.Add(lDoodadChildable);
            groupBox8.Controls.Add(label116);
            groupBox8.Controls.Add(lDoodadParentable);
            groupBox8.Controls.Add(label114);
            groupBox8.Controls.Add(lDoodadLoadModelFromWorld);
            groupBox8.Controls.Add(label112);
            groupBox8.Controls.Add(lDoodadForceUpAction);
            groupBox8.Controls.Add(label110);
            groupBox8.Controls.Add(lDoodadMarkModel);
            groupBox8.Controls.Add(label108);
            groupBox8.Controls.Add(lDoodadClimateID);
            groupBox8.Controls.Add(label106);
            groupBox8.Controls.Add(lDoodadCollideVehicle);
            groupBox8.Controls.Add(label104);
            groupBox8.Controls.Add(lDoodadCollideShip);
            groupBox8.Controls.Add(label102);
            groupBox8.Controls.Add(lDoodadSimRadius);
            groupBox8.Controls.Add(label100);
            groupBox8.Controls.Add(lDoodadTargetDecalSize);
            groupBox8.Controls.Add(label98);
            groupBox8.Controls.Add(lDoodadUseTargetHighlight);
            groupBox8.Controls.Add(label96);
            groupBox8.Controls.Add(lDoodadUseTargetSilhouette);
            groupBox8.Controls.Add(label94);
            groupBox8.Controls.Add(lDoodadUseTargetDecal);
            groupBox8.Controls.Add(label92);
            groupBox8.Controls.Add(lDoodadShowMinimap);
            groupBox8.Controls.Add(label90);
            groupBox8.Controls.Add(lDoodadGroupID);
            groupBox8.Controls.Add(label88);
            groupBox8.Controls.Add(lDoodadMilestoneID);
            groupBox8.Controls.Add(label86);
            groupBox8.Controls.Add(lDoodadForceToDTopPriority);
            groupBox8.Controls.Add(label84);
            groupBox8.Controls.Add(lDoodadUseCreatorFaction);
            groupBox8.Controls.Add(label82);
            groupBox8.Controls.Add(lDoodadModelKindID);
            groupBox8.Controls.Add(label80);
            groupBox8.Controls.Add(lDoodadMaxTime);
            groupBox8.Controls.Add(label78);
            groupBox8.Controls.Add(lDoodadMinTime);
            groupBox8.Controls.Add(label75);
            groupBox8.Controls.Add(lDoodadPercent);
            groupBox8.Controls.Add(label73);
            groupBox8.Controls.Add(lDoodadMgmtSpawn);
            groupBox8.Controls.Add(label67);
            groupBox8.Controls.Add(lDoodadShowName);
            groupBox8.Controls.Add(label64);
            groupBox8.Controls.Add(lDoodadOnceOneInteraction);
            groupBox8.Controls.Add(label53);
            groupBox8.Controls.Add(lDoodadModel);
            groupBox8.Controls.Add(label71);
            groupBox8.Controls.Add(lDoodadID);
            groupBox8.Controls.Add(label69);
            groupBox8.Controls.Add(lDoodadOnceOneMan);
            groupBox8.Controls.Add(lDoodadName);
            groupBox8.Controls.Add(label58);
            groupBox8.Controls.Add(label60);
            groupBox8.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox8.Location = new System.Drawing.Point(4, 4);
            groupBox8.Margin = new System.Windows.Forms.Padding(4);
            groupBox8.Name = "groupBox8";
            groupBox8.Padding = new System.Windows.Forms.Padding(4);
            groupBox8.Size = new System.Drawing.Size(383, 412);
            groupBox8.TabIndex = 12;
            groupBox8.TabStop = false;
            groupBox8.Text = "Doodad Info";
            // 
            // lDoodadSaveIndun
            // 
            lDoodadSaveIndun.AutoSize = true;
            lDoodadSaveIndun.Location = new System.Drawing.Point(329, 275);
            lDoodadSaveIndun.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadSaveIndun.Name = "lDoodadSaveIndun";
            lDoodadSaveIndun.Size = new System.Drawing.Size(13, 15);
            lDoodadSaveIndun.TabIndex = 107;
            lDoodadSaveIndun.Text = "0";
            // 
            // label55
            // 
            label55.AutoSize = true;
            label55.Location = new System.Drawing.Point(195, 275);
            label55.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label55.Name = "label55";
            label55.Size = new System.Drawing.Size(65, 15);
            label55.TabIndex = 106;
            label55.Text = "Save Indun";
            // 
            // lDoodadRestrictZoneID
            // 
            lDoodadRestrictZoneID.AutoSize = true;
            lDoodadRestrictZoneID.Location = new System.Drawing.Point(131, 390);
            lDoodadRestrictZoneID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadRestrictZoneID.Name = "lDoodadRestrictZoneID";
            lDoodadRestrictZoneID.Size = new System.Drawing.Size(13, 15);
            lDoodadRestrictZoneID.TabIndex = 105;
            lDoodadRestrictZoneID.Text = "0";
            // 
            // label126
            // 
            label126.AutoSize = true;
            label126.Location = new System.Drawing.Point(7, 390);
            label126.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label126.Name = "label126";
            label126.Size = new System.Drawing.Size(90, 15);
            label126.TabIndex = 104;
            label126.Text = "Restrict Zone ID";
            // 
            // lDoodadNoCollision
            // 
            lDoodadNoCollision.AutoSize = true;
            lDoodadNoCollision.Location = new System.Drawing.Point(329, 375);
            lDoodadNoCollision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadNoCollision.Name = "lDoodadNoCollision";
            lDoodadNoCollision.Size = new System.Drawing.Size(13, 15);
            lDoodadNoCollision.TabIndex = 103;
            lDoodadNoCollision.Text = "0";
            // 
            // label124
            // 
            label124.AutoSize = true;
            label124.Location = new System.Drawing.Point(195, 375);
            label124.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label124.Name = "label124";
            label124.Size = new System.Drawing.Size(70, 15);
            label124.TabIndex = 102;
            label124.Text = "No collision";
            // 
            // lDoodadDespawnOnCollision
            // 
            lDoodadDespawnOnCollision.AutoSize = true;
            lDoodadDespawnOnCollision.Location = new System.Drawing.Point(131, 375);
            lDoodadDespawnOnCollision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadDespawnOnCollision.Name = "lDoodadDespawnOnCollision";
            lDoodadDespawnOnCollision.Size = new System.Drawing.Size(13, 15);
            lDoodadDespawnOnCollision.TabIndex = 101;
            lDoodadDespawnOnCollision.Text = "0";
            // 
            // label122
            // 
            label122.AutoSize = true;
            label122.Location = new System.Drawing.Point(7, 375);
            label122.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label122.Name = "label122";
            label122.Size = new System.Drawing.Size(119, 15);
            label122.TabIndex = 100;
            label122.Text = "Despawn on collision";
            // 
            // lDoodadGrowthTime
            // 
            lDoodadGrowthTime.AutoSize = true;
            lDoodadGrowthTime.Location = new System.Drawing.Point(98, 116);
            lDoodadGrowthTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGrowthTime.Name = "lDoodadGrowthTime";
            lDoodadGrowthTime.Size = new System.Drawing.Size(13, 15);
            lDoodadGrowthTime.TabIndex = 99;
            lDoodadGrowthTime.Text = "0";
            // 
            // label120
            // 
            label120.AutoSize = true;
            label120.Location = new System.Drawing.Point(7, 116);
            label120.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label120.Name = "label120";
            label120.Size = new System.Drawing.Size(76, 15);
            label120.TabIndex = 98;
            label120.Text = "Growth Time";
            // 
            // lDoodadFactionID
            // 
            lDoodadFactionID.AutoSize = true;
            lDoodadFactionID.Location = new System.Drawing.Point(131, 345);
            lDoodadFactionID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFactionID.Name = "lDoodadFactionID";
            lDoodadFactionID.Size = new System.Drawing.Size(13, 15);
            lDoodadFactionID.TabIndex = 97;
            lDoodadFactionID.Text = "0";
            // 
            // label118
            // 
            label118.AutoSize = true;
            label118.Location = new System.Drawing.Point(7, 345);
            label118.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label118.Name = "label118";
            label118.Size = new System.Drawing.Size(60, 15);
            label118.TabIndex = 96;
            label118.Text = "Faction ID";
            // 
            // lDoodadChildable
            // 
            lDoodadChildable.AutoSize = true;
            lDoodadChildable.Location = new System.Drawing.Point(329, 330);
            lDoodadChildable.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadChildable.Name = "lDoodadChildable";
            lDoodadChildable.Size = new System.Drawing.Size(13, 15);
            lDoodadChildable.TabIndex = 95;
            lDoodadChildable.Text = "0";
            // 
            // label116
            // 
            label116.AutoSize = true;
            label116.Location = new System.Drawing.Point(195, 330);
            label116.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label116.Name = "label116";
            label116.Size = new System.Drawing.Size(57, 15);
            label116.TabIndex = 94;
            label116.Text = "Childable";
            // 
            // lDoodadParentable
            // 
            lDoodadParentable.AutoSize = true;
            lDoodadParentable.Location = new System.Drawing.Point(131, 330);
            lDoodadParentable.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadParentable.Name = "lDoodadParentable";
            lDoodadParentable.Size = new System.Drawing.Size(13, 15);
            lDoodadParentable.TabIndex = 93;
            lDoodadParentable.Text = "0";
            // 
            // label114
            // 
            label114.AutoSize = true;
            label114.Location = new System.Drawing.Point(7, 330);
            label114.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label114.Name = "label114";
            label114.Size = new System.Drawing.Size(63, 15);
            label114.TabIndex = 92;
            label114.Text = "Parentable";
            // 
            // lDoodadLoadModelFromWorld
            // 
            lDoodadLoadModelFromWorld.AutoSize = true;
            lDoodadLoadModelFromWorld.Location = new System.Drawing.Point(329, 305);
            lDoodadLoadModelFromWorld.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadLoadModelFromWorld.Name = "lDoodadLoadModelFromWorld";
            lDoodadLoadModelFromWorld.Size = new System.Drawing.Size(13, 15);
            lDoodadLoadModelFromWorld.TabIndex = 91;
            lDoodadLoadModelFromWorld.Text = "0";
            // 
            // label112
            // 
            label112.AutoSize = true;
            label112.Location = new System.Drawing.Point(188, 305);
            label112.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label112.Name = "label112";
            label112.Size = new System.Drawing.Size(136, 15);
            label112.TabIndex = 90;
            label112.Text = "Load Model From World";
            // 
            // lDoodadForceUpAction
            // 
            lDoodadForceUpAction.AutoSize = true;
            lDoodadForceUpAction.Location = new System.Drawing.Point(131, 305);
            lDoodadForceUpAction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadForceUpAction.Name = "lDoodadForceUpAction";
            lDoodadForceUpAction.Size = new System.Drawing.Size(13, 15);
            lDoodadForceUpAction.TabIndex = 89;
            lDoodadForceUpAction.Text = "0";
            // 
            // label110
            // 
            label110.AutoSize = true;
            label110.Location = new System.Drawing.Point(7, 305);
            label110.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label110.Name = "label110";
            label110.Size = new System.Drawing.Size(92, 15);
            label110.TabIndex = 88;
            label110.Text = "Force Up Action";
            // 
            // lDoodadMarkModel
            // 
            lDoodadMarkModel.AutoSize = true;
            lDoodadMarkModel.Location = new System.Drawing.Point(131, 290);
            lDoodadMarkModel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadMarkModel.Name = "lDoodadMarkModel";
            lDoodadMarkModel.Size = new System.Drawing.Size(50, 15);
            lDoodadMarkModel.TabIndex = 87;
            lDoodadMarkModel.Text = "<none>";
            // 
            // label108
            // 
            label108.AutoSize = true;
            label108.Location = new System.Drawing.Point(7, 290);
            label108.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label108.Name = "label108";
            label108.Size = new System.Drawing.Size(71, 15);
            label108.TabIndex = 86;
            label108.Text = "Mark Model";
            // 
            // lDoodadClimateID
            // 
            lDoodadClimateID.AutoSize = true;
            lDoodadClimateID.Location = new System.Drawing.Point(289, 146);
            lDoodadClimateID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadClimateID.Name = "lDoodadClimateID";
            lDoodadClimateID.Size = new System.Drawing.Size(13, 15);
            lDoodadClimateID.TabIndex = 85;
            lDoodadClimateID.Text = "0";
            // 
            // label106
            // 
            label106.AutoSize = true;
            label106.Location = new System.Drawing.Point(195, 146);
            label106.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label106.Name = "label106";
            label106.Size = new System.Drawing.Size(62, 15);
            label106.TabIndex = 84;
            label106.Text = "Climate ID";
            // 
            // lDoodadCollideVehicle
            // 
            lDoodadCollideVehicle.AutoSize = true;
            lDoodadCollideVehicle.Location = new System.Drawing.Point(329, 260);
            lDoodadCollideVehicle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadCollideVehicle.Name = "lDoodadCollideVehicle";
            lDoodadCollideVehicle.Size = new System.Drawing.Size(13, 15);
            lDoodadCollideVehicle.TabIndex = 83;
            lDoodadCollideVehicle.Text = "0";
            // 
            // label104
            // 
            label104.AutoSize = true;
            label104.Location = new System.Drawing.Point(195, 260);
            label104.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label104.Name = "label104";
            label104.Size = new System.Drawing.Size(84, 15);
            label104.TabIndex = 82;
            label104.Text = "Collide Vehicle";
            // 
            // lDoodadCollideShip
            // 
            lDoodadCollideShip.AutoSize = true;
            lDoodadCollideShip.Location = new System.Drawing.Point(131, 260);
            lDoodadCollideShip.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadCollideShip.Name = "lDoodadCollideShip";
            lDoodadCollideShip.Size = new System.Drawing.Size(13, 15);
            lDoodadCollideShip.TabIndex = 81;
            lDoodadCollideShip.Text = "0";
            // 
            // label102
            // 
            label102.AutoSize = true;
            label102.Location = new System.Drawing.Point(7, 260);
            label102.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label102.Name = "label102";
            label102.Size = new System.Drawing.Size(70, 15);
            label102.TabIndex = 80;
            label102.Text = "Collide Ship";
            // 
            // lDoodadSimRadius
            // 
            lDoodadSimRadius.AutoSize = true;
            lDoodadSimRadius.Location = new System.Drawing.Point(98, 146);
            lDoodadSimRadius.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadSimRadius.Name = "lDoodadSimRadius";
            lDoodadSimRadius.Size = new System.Drawing.Size(13, 15);
            lDoodadSimRadius.TabIndex = 79;
            lDoodadSimRadius.Text = "0";
            // 
            // label100
            // 
            label100.AutoSize = true;
            label100.Location = new System.Drawing.Point(7, 146);
            label100.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label100.Name = "label100";
            label100.Size = new System.Drawing.Size(65, 15);
            label100.TabIndex = 78;
            label100.Text = "Sim Radius";
            // 
            // lDoodadTargetDecalSize
            // 
            lDoodadTargetDecalSize.AutoSize = true;
            lDoodadTargetDecalSize.Location = new System.Drawing.Point(131, 230);
            lDoodadTargetDecalSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadTargetDecalSize.Name = "lDoodadTargetDecalSize";
            lDoodadTargetDecalSize.Size = new System.Drawing.Size(13, 15);
            lDoodadTargetDecalSize.TabIndex = 77;
            lDoodadTargetDecalSize.Text = "0";
            // 
            // label98
            // 
            label98.AutoSize = true;
            label98.Location = new System.Drawing.Point(7, 230);
            label98.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label98.Name = "label98";
            label98.Size = new System.Drawing.Size(95, 15);
            label98.TabIndex = 76;
            label98.Text = "Target Decal Size";
            // 
            // lDoodadUseTargetHighlight
            // 
            lDoodadUseTargetHighlight.AutoSize = true;
            lDoodadUseTargetHighlight.Location = new System.Drawing.Point(329, 215);
            lDoodadUseTargetHighlight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadUseTargetHighlight.Name = "lDoodadUseTargetHighlight";
            lDoodadUseTargetHighlight.Size = new System.Drawing.Size(13, 15);
            lDoodadUseTargetHighlight.TabIndex = 75;
            lDoodadUseTargetHighlight.Text = "0";
            // 
            // label96
            // 
            label96.AutoSize = true;
            label96.Location = new System.Drawing.Point(195, 215);
            label96.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label96.Name = "label96";
            label96.Size = new System.Drawing.Size(115, 15);
            label96.TabIndex = 74;
            label96.Text = "Use Target Highlight";
            // 
            // lDoodadUseTargetSilhouette
            // 
            lDoodadUseTargetSilhouette.AutoSize = true;
            lDoodadUseTargetSilhouette.Location = new System.Drawing.Point(131, 215);
            lDoodadUseTargetSilhouette.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadUseTargetSilhouette.Name = "lDoodadUseTargetSilhouette";
            lDoodadUseTargetSilhouette.Size = new System.Drawing.Size(13, 15);
            lDoodadUseTargetSilhouette.TabIndex = 73;
            lDoodadUseTargetSilhouette.Text = "0";
            // 
            // label94
            // 
            label94.AutoSize = true;
            label94.Location = new System.Drawing.Point(7, 215);
            label94.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label94.Name = "label94";
            label94.Size = new System.Drawing.Size(118, 15);
            label94.TabIndex = 72;
            label94.Text = "Use Target Silhouette";
            // 
            // lDoodadUseTargetDecal
            // 
            lDoodadUseTargetDecal.AutoSize = true;
            lDoodadUseTargetDecal.Location = new System.Drawing.Point(131, 200);
            lDoodadUseTargetDecal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadUseTargetDecal.Name = "lDoodadUseTargetDecal";
            lDoodadUseTargetDecal.Size = new System.Drawing.Size(13, 15);
            lDoodadUseTargetDecal.TabIndex = 71;
            lDoodadUseTargetDecal.Text = "0";
            // 
            // label92
            // 
            label92.AutoSize = true;
            label92.Location = new System.Drawing.Point(7, 200);
            label92.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label92.Name = "label92";
            label92.Size = new System.Drawing.Size(94, 15);
            label92.TabIndex = 70;
            label92.Text = "Use Target Decal";
            // 
            // lDoodadShowMinimap
            // 
            lDoodadShowMinimap.AutoSize = true;
            lDoodadShowMinimap.Location = new System.Drawing.Point(131, 185);
            lDoodadShowMinimap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadShowMinimap.Name = "lDoodadShowMinimap";
            lDoodadShowMinimap.Size = new System.Drawing.Size(13, 15);
            lDoodadShowMinimap.TabIndex = 69;
            lDoodadShowMinimap.Text = "0";
            // 
            // label90
            // 
            label90.AutoSize = true;
            label90.Location = new System.Drawing.Point(7, 185);
            label90.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label90.Name = "label90";
            label90.Size = new System.Drawing.Size(87, 15);
            label90.TabIndex = 68;
            label90.Text = "Show Minimap";
            // 
            // lDoodadGroupID
            // 
            lDoodadGroupID.AutoSize = true;
            lDoodadGroupID.Location = new System.Drawing.Point(329, 61);
            lDoodadGroupID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadGroupID.Name = "lDoodadGroupID";
            lDoodadGroupID.Size = new System.Drawing.Size(13, 15);
            lDoodadGroupID.TabIndex = 67;
            lDoodadGroupID.Text = "0";
            // 
            // label88
            // 
            label88.AutoSize = true;
            label88.Location = new System.Drawing.Point(195, 61);
            label88.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label88.Name = "label88";
            label88.Size = new System.Drawing.Size(54, 15);
            label88.TabIndex = 66;
            label88.Text = "Group ID";
            // 
            // lDoodadMilestoneID
            // 
            lDoodadMilestoneID.AutoSize = true;
            lDoodadMilestoneID.Location = new System.Drawing.Point(329, 185);
            lDoodadMilestoneID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadMilestoneID.Name = "lDoodadMilestoneID";
            lDoodadMilestoneID.Size = new System.Drawing.Size(13, 15);
            lDoodadMilestoneID.TabIndex = 65;
            lDoodadMilestoneID.Text = "0";
            // 
            // label86
            // 
            label86.AutoSize = true;
            label86.Location = new System.Drawing.Point(195, 185);
            label86.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label86.Name = "label86";
            label86.Size = new System.Drawing.Size(73, 15);
            label86.TabIndex = 64;
            label86.Text = "Milestone ID";
            // 
            // lDoodadForceToDTopPriority
            // 
            lDoodadForceToDTopPriority.AutoSize = true;
            lDoodadForceToDTopPriority.Location = new System.Drawing.Point(329, 170);
            lDoodadForceToDTopPriority.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadForceToDTopPriority.Name = "lDoodadForceToDTopPriority";
            lDoodadForceToDTopPriority.Size = new System.Drawing.Size(13, 15);
            lDoodadForceToDTopPriority.TabIndex = 63;
            lDoodadForceToDTopPriority.Text = "0";
            // 
            // label84
            // 
            label84.AutoSize = true;
            label84.Location = new System.Drawing.Point(195, 170);
            label84.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label84.Name = "label84";
            label84.Size = new System.Drawing.Size(124, 15);
            label84.TabIndex = 62;
            label84.Text = "Force ToD Top Priority";
            // 
            // lDoodadUseCreatorFaction
            // 
            lDoodadUseCreatorFaction.AutoSize = true;
            lDoodadUseCreatorFaction.Location = new System.Drawing.Point(131, 170);
            lDoodadUseCreatorFaction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadUseCreatorFaction.Name = "lDoodadUseCreatorFaction";
            lDoodadUseCreatorFaction.Size = new System.Drawing.Size(13, 15);
            lDoodadUseCreatorFaction.TabIndex = 61;
            lDoodadUseCreatorFaction.Text = "0";
            // 
            // label82
            // 
            label82.AutoSize = true;
            label82.Location = new System.Drawing.Point(7, 170);
            label82.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label82.Name = "label82";
            label82.Size = new System.Drawing.Size(110, 15);
            label82.TabIndex = 60;
            label82.Text = "Use Creator Faction";
            // 
            // lDoodadModelKindID
            // 
            lDoodadModelKindID.AutoSize = true;
            lDoodadModelKindID.Location = new System.Drawing.Point(131, 61);
            lDoodadModelKindID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadModelKindID.Name = "lDoodadModelKindID";
            lDoodadModelKindID.Size = new System.Drawing.Size(13, 15);
            lDoodadModelKindID.TabIndex = 59;
            lDoodadModelKindID.Text = "0";
            // 
            // label80
            // 
            label80.AutoSize = true;
            label80.Location = new System.Drawing.Point(7, 61);
            label80.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label80.Name = "label80";
            label80.Size = new System.Drawing.Size(82, 15);
            label80.TabIndex = 58;
            label80.Text = "Model Kind ID";
            // 
            // lDoodadMaxTime
            // 
            lDoodadMaxTime.AutoSize = true;
            lDoodadMaxTime.Location = new System.Drawing.Point(289, 131);
            lDoodadMaxTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadMaxTime.Name = "lDoodadMaxTime";
            lDoodadMaxTime.Size = new System.Drawing.Size(13, 15);
            lDoodadMaxTime.TabIndex = 57;
            lDoodadMaxTime.Text = "0";
            // 
            // label78
            // 
            label78.AutoSize = true;
            label78.Location = new System.Drawing.Point(195, 131);
            label78.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label78.Name = "label78";
            label78.Size = new System.Drawing.Size(91, 15);
            label78.TabIndex = 56;
            label78.Text = "Maximum Time";
            // 
            // lDoodadMinTime
            // 
            lDoodadMinTime.AutoSize = true;
            lDoodadMinTime.Location = new System.Drawing.Point(98, 131);
            lDoodadMinTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadMinTime.Name = "lDoodadMinTime";
            lDoodadMinTime.Size = new System.Drawing.Size(13, 15);
            lDoodadMinTime.TabIndex = 55;
            lDoodadMinTime.Text = "0";
            // 
            // label75
            // 
            label75.AutoSize = true;
            label75.Location = new System.Drawing.Point(7, 131);
            label75.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label75.Name = "label75";
            label75.Size = new System.Drawing.Size(90, 15);
            label75.TabIndex = 54;
            label75.Text = "Minimum Time";
            // 
            // lDoodadPercent
            // 
            lDoodadPercent.AutoSize = true;
            lDoodadPercent.Location = new System.Drawing.Point(289, 116);
            lDoodadPercent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadPercent.Name = "lDoodadPercent";
            lDoodadPercent.Size = new System.Drawing.Size(13, 15);
            lDoodadPercent.TabIndex = 53;
            lDoodadPercent.Text = "0";
            // 
            // label73
            // 
            label73.AutoSize = true;
            label73.Location = new System.Drawing.Point(195, 116);
            label73.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label73.Name = "label73";
            label73.Size = new System.Drawing.Size(47, 15);
            label73.TabIndex = 52;
            label73.Text = "Percent";
            // 
            // lDoodadMgmtSpawn
            // 
            lDoodadMgmtSpawn.AutoSize = true;
            lDoodadMgmtSpawn.Location = new System.Drawing.Point(329, 91);
            lDoodadMgmtSpawn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadMgmtSpawn.Name = "lDoodadMgmtSpawn";
            lDoodadMgmtSpawn.Size = new System.Drawing.Size(13, 15);
            lDoodadMgmtSpawn.TabIndex = 51;
            lDoodadMgmtSpawn.Text = "0";
            // 
            // label67
            // 
            label67.AutoSize = true;
            label67.Location = new System.Drawing.Point(195, 91);
            label67.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label67.Name = "label67";
            label67.Size = new System.Drawing.Size(78, 15);
            label67.TabIndex = 50;
            label67.Text = "Mgmt Spawn";
            // 
            // lDoodadShowName
            // 
            lDoodadShowName.AutoSize = true;
            lDoodadShowName.Location = new System.Drawing.Point(131, 91);
            lDoodadShowName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadShowName.Name = "lDoodadShowName";
            lDoodadShowName.Size = new System.Drawing.Size(13, 15);
            lDoodadShowName.TabIndex = 49;
            lDoodadShowName.Text = "0";
            // 
            // label64
            // 
            label64.AutoSize = true;
            label64.Location = new System.Drawing.Point(7, 91);
            label64.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label64.Name = "label64";
            label64.Size = new System.Drawing.Size(71, 15);
            label64.TabIndex = 48;
            label64.Text = "Show Name";
            // 
            // lDoodadOnceOneInteraction
            // 
            lDoodadOnceOneInteraction.AutoSize = true;
            lDoodadOnceOneInteraction.Location = new System.Drawing.Point(329, 76);
            lDoodadOnceOneInteraction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadOnceOneInteraction.Name = "lDoodadOnceOneInteraction";
            lDoodadOnceOneInteraction.Size = new System.Drawing.Size(13, 15);
            lDoodadOnceOneInteraction.TabIndex = 47;
            lDoodadOnceOneInteraction.Text = "0";
            // 
            // label53
            // 
            label53.AutoSize = true;
            label53.Location = new System.Drawing.Point(195, 76);
            label53.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label53.Name = "label53";
            label53.Size = new System.Drawing.Size(120, 15);
            label53.TabIndex = 46;
            label53.Text = "Once One Interaction";
            // 
            // lDoodadModel
            // 
            lDoodadModel.AutoSize = true;
            lDoodadModel.Location = new System.Drawing.Point(63, 46);
            lDoodadModel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadModel.Name = "lDoodadModel";
            lDoodadModel.Size = new System.Drawing.Size(50, 15);
            lDoodadModel.TabIndex = 45;
            lDoodadModel.Text = "<none>";
            // 
            // label71
            // 
            label71.AutoSize = true;
            label71.Location = new System.Drawing.Point(7, 46);
            label71.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label71.Name = "label71";
            label71.Size = new System.Drawing.Size(41, 15);
            label71.TabIndex = 44;
            label71.Text = "Model";
            // 
            // lDoodadID
            // 
            lDoodadID.AutoSize = true;
            lDoodadID.Location = new System.Drawing.Point(35, 19);
            lDoodadID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadID.Name = "lDoodadID";
            lDoodadID.Size = new System.Drawing.Size(13, 15);
            lDoodadID.TabIndex = 43;
            lDoodadID.Text = "0";
            // 
            // label69
            // 
            label69.AutoSize = true;
            label69.Location = new System.Drawing.Point(7, 19);
            label69.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label69.Name = "label69";
            label69.Size = new System.Drawing.Size(18, 15);
            label69.TabIndex = 42;
            label69.Text = "ID";
            // 
            // lDoodadOnceOneMan
            // 
            lDoodadOnceOneMan.AutoSize = true;
            lDoodadOnceOneMan.Location = new System.Drawing.Point(131, 76);
            lDoodadOnceOneMan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadOnceOneMan.Name = "lDoodadOnceOneMan";
            lDoodadOnceOneMan.Size = new System.Drawing.Size(13, 15);
            lDoodadOnceOneMan.TabIndex = 35;
            lDoodadOnceOneMan.Text = "0";
            // 
            // lDoodadName
            // 
            lDoodadName.AutoSize = true;
            lDoodadName.Location = new System.Drawing.Point(153, 19);
            lDoodadName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadName.Name = "lDoodadName";
            lDoodadName.Size = new System.Drawing.Size(50, 15);
            lDoodadName.TabIndex = 36;
            lDoodadName.Text = "<none>";
            // 
            // label58
            // 
            label58.AutoSize = true;
            label58.Location = new System.Drawing.Point(7, 76);
            label58.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label58.Name = "label58";
            label58.Size = new System.Drawing.Size(87, 15);
            label58.TabIndex = 34;
            label58.Text = "Once One Man";
            // 
            // label60
            // 
            label60.AutoSize = true;
            label60.Location = new System.Drawing.Point(105, 19);
            label60.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label60.Name = "label60";
            label60.Size = new System.Drawing.Size(39, 15);
            label60.TabIndex = 34;
            label60.Text = "Name";
            // 
            // tpDoodadFunctions
            // 
            tpDoodadFunctions.Controls.Add(groupBox10);
            tpDoodadFunctions.Location = new System.Drawing.Point(4, 4);
            tpDoodadFunctions.Margin = new System.Windows.Forms.Padding(4);
            tpDoodadFunctions.Name = "tpDoodadFunctions";
            tpDoodadFunctions.Padding = new System.Windows.Forms.Padding(4);
            tpDoodadFunctions.Size = new System.Drawing.Size(391, 510);
            tpDoodadFunctions.TabIndex = 2;
            tpDoodadFunctions.Text = "Functions";
            tpDoodadFunctions.UseVisualStyleBackColor = true;
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(lDoodadPhaseFuncsActualType);
            groupBox10.Controls.Add(lDoodadPhaseFuncsActualId);
            groupBox10.Controls.Add(label136);
            groupBox10.Controls.Add(lDoodadFuncGroupIsMsgToZone);
            groupBox10.Controls.Add(label111);
            groupBox10.Controls.Add(lDoodadFuncGroupSoundID);
            groupBox10.Controls.Add(label107);
            groupBox10.Controls.Add(lDoodadFuncGroupSoundTime);
            groupBox10.Controls.Add(label103);
            groupBox10.Controls.Add(lDoodadFuncGroupModel);
            groupBox10.Controls.Add(label99);
            groupBox10.Controls.Add(lDoodadFuncGroupComment);
            groupBox10.Controls.Add(label95);
            groupBox10.Controls.Add(lDoodadFuncGroupPhaseMsg);
            groupBox10.Controls.Add(label91);
            groupBox10.Controls.Add(lDoodadFuncGroupKindID);
            groupBox10.Controls.Add(label87);
            groupBox10.Controls.Add(lDoodadFuncGroupID);
            groupBox10.Controls.Add(label79);
            groupBox10.Controls.Add(lDoodadFuncGroupName);
            groupBox10.Controls.Add(label66);
            groupBox10.Controls.Add(dgvDoodadFuncGroups);
            groupBox10.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox10.Location = new System.Drawing.Point(4, 4);
            groupBox10.Margin = new System.Windows.Forms.Padding(4);
            groupBox10.Name = "groupBox10";
            groupBox10.Padding = new System.Windows.Forms.Padding(4);
            groupBox10.Size = new System.Drawing.Size(383, 396);
            groupBox10.TabIndex = 0;
            groupBox10.TabStop = false;
            groupBox10.Text = "Doodad Function Groups";
            // 
            // lDoodadPhaseFuncsActualType
            // 
            lDoodadPhaseFuncsActualType.AutoSize = true;
            lDoodadPhaseFuncsActualType.Location = new System.Drawing.Point(181, 364);
            lDoodadPhaseFuncsActualType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadPhaseFuncsActualType.Name = "lDoodadPhaseFuncsActualType";
            lDoodadPhaseFuncsActualType.Size = new System.Drawing.Size(34, 15);
            lDoodadPhaseFuncsActualType.TabIndex = 59;
            lDoodadPhaseFuncsActualType.Text = "none";
            // 
            // lDoodadPhaseFuncsActualId
            // 
            lDoodadPhaseFuncsActualId.AutoSize = true;
            lDoodadPhaseFuncsActualId.Location = new System.Drawing.Point(110, 364);
            lDoodadPhaseFuncsActualId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadPhaseFuncsActualId.Name = "lDoodadPhaseFuncsActualId";
            lDoodadPhaseFuncsActualId.Size = new System.Drawing.Size(13, 15);
            lDoodadPhaseFuncsActualId.TabIndex = 58;
            lDoodadPhaseFuncsActualId.Text = "0";
            // 
            // label136
            // 
            label136.AutoSize = true;
            label136.Location = new System.Drawing.Point(7, 364);
            label136.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label136.Name = "label136";
            label136.Size = new System.Drawing.Size(54, 15);
            label136.TabIndex = 57;
            label136.Text = "Actual Id";
            // 
            // lDoodadFuncGroupIsMsgToZone
            // 
            lDoodadFuncGroupIsMsgToZone.AutoSize = true;
            lDoodadFuncGroupIsMsgToZone.Location = new System.Drawing.Point(110, 330);
            lDoodadFuncGroupIsMsgToZone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupIsMsgToZone.Name = "lDoodadFuncGroupIsMsgToZone";
            lDoodadFuncGroupIsMsgToZone.Size = new System.Drawing.Size(13, 15);
            lDoodadFuncGroupIsMsgToZone.TabIndex = 56;
            lDoodadFuncGroupIsMsgToZone.Text = "0";
            // 
            // label111
            // 
            label111.AutoSize = true;
            label111.Location = new System.Drawing.Point(7, 330);
            label111.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label111.Name = "label111";
            label111.Size = new System.Drawing.Size(89, 15);
            label111.TabIndex = 55;
            label111.Text = "is_msg_to_zone";
            // 
            // lDoodadFuncGroupSoundID
            // 
            lDoodadFuncGroupSoundID.AutoSize = true;
            lDoodadFuncGroupSoundID.Location = new System.Drawing.Point(110, 300);
            lDoodadFuncGroupSoundID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupSoundID.Name = "lDoodadFuncGroupSoundID";
            lDoodadFuncGroupSoundID.Size = new System.Drawing.Size(13, 15);
            lDoodadFuncGroupSoundID.TabIndex = 54;
            lDoodadFuncGroupSoundID.Text = "0";
            // 
            // label107
            // 
            label107.AutoSize = true;
            label107.Location = new System.Drawing.Point(7, 244);
            label107.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label107.Name = "label107";
            label107.Size = new System.Drawing.Size(59, 15);
            label107.TabIndex = 53;
            label107.Text = "comment";
            // 
            // lDoodadFuncGroupSoundTime
            // 
            lDoodadFuncGroupSoundTime.AutoSize = true;
            lDoodadFuncGroupSoundTime.Location = new System.Drawing.Point(110, 315);
            lDoodadFuncGroupSoundTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupSoundTime.Name = "lDoodadFuncGroupSoundTime";
            lDoodadFuncGroupSoundTime.Size = new System.Drawing.Size(13, 15);
            lDoodadFuncGroupSoundTime.TabIndex = 52;
            lDoodadFuncGroupSoundTime.Text = "0";
            // 
            // label103
            // 
            label103.AutoSize = true;
            label103.Location = new System.Drawing.Point(7, 315);
            label103.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label103.Name = "label103";
            label103.Size = new System.Drawing.Size(69, 15);
            label103.TabIndex = 51;
            label103.Text = "sound_time";
            // 
            // lDoodadFuncGroupModel
            // 
            lDoodadFuncGroupModel.AutoSize = true;
            lDoodadFuncGroupModel.Location = new System.Drawing.Point(75, 259);
            lDoodadFuncGroupModel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupModel.Name = "lDoodadFuncGroupModel";
            lDoodadFuncGroupModel.Size = new System.Drawing.Size(50, 15);
            lDoodadFuncGroupModel.TabIndex = 50;
            lDoodadFuncGroupModel.Text = "<none>";
            // 
            // label99
            // 
            label99.AutoSize = true;
            label99.Location = new System.Drawing.Point(7, 259);
            label99.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label99.Name = "label99";
            label99.Size = new System.Drawing.Size(41, 15);
            label99.TabIndex = 49;
            label99.Text = "model";
            // 
            // lDoodadFuncGroupComment
            // 
            lDoodadFuncGroupComment.AutoSize = true;
            lDoodadFuncGroupComment.Location = new System.Drawing.Point(75, 244);
            lDoodadFuncGroupComment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupComment.Name = "lDoodadFuncGroupComment";
            lDoodadFuncGroupComment.Size = new System.Drawing.Size(50, 15);
            lDoodadFuncGroupComment.TabIndex = 48;
            lDoodadFuncGroupComment.Text = "<none>";
            // 
            // label95
            // 
            label95.AutoSize = true;
            label95.Location = new System.Drawing.Point(7, 300);
            label95.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label95.Name = "label95";
            label95.Size = new System.Drawing.Size(55, 15);
            label95.TabIndex = 47;
            label95.Text = "sound_id";
            // 
            // lDoodadFuncGroupPhaseMsg
            // 
            lDoodadFuncGroupPhaseMsg.AutoSize = true;
            lDoodadFuncGroupPhaseMsg.Location = new System.Drawing.Point(75, 229);
            lDoodadFuncGroupPhaseMsg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupPhaseMsg.Name = "lDoodadFuncGroupPhaseMsg";
            lDoodadFuncGroupPhaseMsg.Size = new System.Drawing.Size(50, 15);
            lDoodadFuncGroupPhaseMsg.TabIndex = 46;
            lDoodadFuncGroupPhaseMsg.Text = "<none>";
            // 
            // label91
            // 
            label91.AutoSize = true;
            label91.Location = new System.Drawing.Point(7, 229);
            label91.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label91.Name = "label91";
            label91.Size = new System.Drawing.Size(66, 15);
            label91.TabIndex = 45;
            label91.Text = "phase_msg";
            // 
            // lDoodadFuncGroupKindID
            // 
            lDoodadFuncGroupKindID.AutoSize = true;
            lDoodadFuncGroupKindID.Location = new System.Drawing.Point(181, 274);
            lDoodadFuncGroupKindID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupKindID.Name = "lDoodadFuncGroupKindID";
            lDoodadFuncGroupKindID.Size = new System.Drawing.Size(13, 15);
            lDoodadFuncGroupKindID.TabIndex = 44;
            lDoodadFuncGroupKindID.Text = "0";
            // 
            // label87
            // 
            label87.AutoSize = true;
            label87.Location = new System.Drawing.Point(7, 274);
            label87.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label87.Name = "label87";
            label87.Size = new System.Drawing.Size(157, 15);
            label87.TabIndex = 43;
            label87.Text = "doodad_func_group_kind_id";
            // 
            // lDoodadFuncGroupID
            // 
            lDoodadFuncGroupID.AutoSize = true;
            lDoodadFuncGroupID.Location = new System.Drawing.Point(75, 199);
            lDoodadFuncGroupID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupID.Name = "lDoodadFuncGroupID";
            lDoodadFuncGroupID.Size = new System.Drawing.Size(13, 15);
            lDoodadFuncGroupID.TabIndex = 40;
            lDoodadFuncGroupID.Text = "0";
            // 
            // label79
            // 
            label79.AutoSize = true;
            label79.Location = new System.Drawing.Point(7, 199);
            label79.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label79.Name = "label79";
            label79.Size = new System.Drawing.Size(18, 15);
            label79.TabIndex = 39;
            label79.Text = "ID";
            // 
            // lDoodadFuncGroupName
            // 
            lDoodadFuncGroupName.AutoSize = true;
            lDoodadFuncGroupName.Location = new System.Drawing.Point(75, 214);
            lDoodadFuncGroupName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadFuncGroupName.Name = "lDoodadFuncGroupName";
            lDoodadFuncGroupName.Size = new System.Drawing.Size(50, 15);
            lDoodadFuncGroupName.TabIndex = 38;
            lDoodadFuncGroupName.Text = "<none>";
            // 
            // label66
            // 
            label66.AutoSize = true;
            label66.Location = new System.Drawing.Point(7, 214);
            label66.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label66.Name = "label66";
            label66.Size = new System.Drawing.Size(39, 15);
            label66.TabIndex = 37;
            label66.Text = "Name";
            // 
            // dgvDoodadFuncGroups
            // 
            dgvDoodadFuncGroups.AllowUserToAddRows = false;
            dgvDoodadFuncGroups.AllowUserToDeleteRows = false;
            dgvDoodadFuncGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvDoodadFuncGroups.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoodadFuncGroups.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvDoodadFuncGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoodadFuncGroups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Column27, Column32, Column33, Column54 });
            dgvDoodadFuncGroups.Location = new System.Drawing.Point(7, 22);
            dgvDoodadFuncGroups.Margin = new System.Windows.Forms.Padding(4);
            dgvDoodadFuncGroups.Name = "dgvDoodadFuncGroups";
            dgvDoodadFuncGroups.ReadOnly = true;
            dgvDoodadFuncGroups.RowHeadersVisible = false;
            dgvDoodadFuncGroups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDoodadFuncGroups.Size = new System.Drawing.Size(369, 165);
            dgvDoodadFuncGroups.TabIndex = 8;
            dgvDoodadFuncGroups.SelectionChanged += DgvDoodadFuncGroups_SelectionChanged;
            // 
            // Column27
            // 
            Column27.FillWeight = 25F;
            Column27.HeaderText = "ID";
            Column27.Name = "Column27";
            Column27.ReadOnly = true;
            // 
            // Column32
            // 
            Column32.FillWeight = 15F;
            Column32.HeaderText = "Kind";
            Column32.Name = "Column32";
            Column32.ReadOnly = true;
            // 
            // Column33
            // 
            Column33.FillWeight = 25F;
            Column33.HeaderText = "ActualID";
            Column33.Name = "Column33";
            Column33.ReadOnly = true;
            // 
            // Column54
            // 
            Column54.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            Column54.HeaderText = "ActualType";
            Column54.Name = "Column54";
            Column54.ReadOnly = true;
            // 
            // tpDoodadTools
            // 
            tpDoodadTools.Controls.Add(lDoodadRemoveGMCommand);
            tpDoodadTools.Controls.Add(lDoodadAddGMCommand);
            tpDoodadTools.Controls.Add(btnShowDoodadOnMap);
            tpDoodadTools.Location = new System.Drawing.Point(4, 4);
            tpDoodadTools.Margin = new System.Windows.Forms.Padding(4);
            tpDoodadTools.Name = "tpDoodadTools";
            tpDoodadTools.Padding = new System.Windows.Forms.Padding(4);
            tpDoodadTools.Size = new System.Drawing.Size(391, 510);
            tpDoodadTools.TabIndex = 3;
            tpDoodadTools.Text = "Tools";
            tpDoodadTools.UseVisualStyleBackColor = true;
            // 
            // lDoodadRemoveGMCommand
            // 
            lDoodadRemoveGMCommand.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lDoodadRemoveGMCommand.AutoSize = true;
            lDoodadRemoveGMCommand.Location = new System.Drawing.Point(8, 427);
            lDoodadRemoveGMCommand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadRemoveGMCommand.Name = "lDoodadRemoveGMCommand";
            lDoodadRemoveGMCommand.Size = new System.Drawing.Size(90, 15);
            lDoodadRemoveGMCommand.TabIndex = 30;
            lDoodadRemoveGMCommand.Text = "/doodad spawn";
            // 
            // lDoodadAddGMCommand
            // 
            lDoodadAddGMCommand.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lDoodadAddGMCommand.AutoSize = true;
            lDoodadAddGMCommand.Location = new System.Drawing.Point(8, 453);
            lDoodadAddGMCommand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lDoodadAddGMCommand.Name = "lDoodadAddGMCommand";
            lDoodadAddGMCommand.Size = new System.Drawing.Size(90, 15);
            lDoodadAddGMCommand.TabIndex = 29;
            lDoodadAddGMCommand.Text = "/doodad spawn";
            // 
            // btnShowDoodadOnMap
            // 
            btnShowDoodadOnMap.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnShowDoodadOnMap.ForeColor = System.Drawing.Color.Black;
            btnShowDoodadOnMap.Location = new System.Drawing.Point(7, 471);
            btnShowDoodadOnMap.Margin = new System.Windows.Forms.Padding(4);
            btnShowDoodadOnMap.Name = "btnShowDoodadOnMap";
            btnShowDoodadOnMap.Size = new System.Drawing.Size(376, 25);
            btnShowDoodadOnMap.TabIndex = 27;
            btnShowDoodadOnMap.Text = "Find Selected";
            btnShowDoodadOnMap.UseVisualStyleBackColor = true;
            btnShowDoodadOnMap.Click += BtnShowDoodadOnMap_Click;
            // 
            // tpDoodadWorkflow
            // 
            tpDoodadWorkflow.Controls.Add(cbDoodadWorkflowHideEmpty);
            tpDoodadWorkflow.Controls.Add(tvDoodadDetails);
            tpDoodadWorkflow.Location = new System.Drawing.Point(4, 4);
            tpDoodadWorkflow.Margin = new System.Windows.Forms.Padding(4);
            tpDoodadWorkflow.Name = "tpDoodadWorkflow";
            tpDoodadWorkflow.Padding = new System.Windows.Forms.Padding(4);
            tpDoodadWorkflow.Size = new System.Drawing.Size(391, 510);
            tpDoodadWorkflow.TabIndex = 4;
            tpDoodadWorkflow.Text = "Workflow";
            tpDoodadWorkflow.UseVisualStyleBackColor = true;
            // 
            // cbDoodadWorkflowHideEmpty
            // 
            cbDoodadWorkflowHideEmpty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cbDoodadWorkflowHideEmpty.AutoSize = true;
            cbDoodadWorkflowHideEmpty.Location = new System.Drawing.Point(7, 480);
            cbDoodadWorkflowHideEmpty.Margin = new System.Windows.Forms.Padding(4);
            cbDoodadWorkflowHideEmpty.Name = "cbDoodadWorkflowHideEmpty";
            cbDoodadWorkflowHideEmpty.Size = new System.Drawing.Size(124, 19);
            cbDoodadWorkflowHideEmpty.TabIndex = 1;
            cbDoodadWorkflowHideEmpty.Text = "Hide empty values";
            cbDoodadWorkflowHideEmpty.UseVisualStyleBackColor = true;
            cbDoodadWorkflowHideEmpty.CheckedChanged += CbDoodadWorkflowHideEmpty_CheckedChanged;
            // 
            // tvDoodadDetails
            // 
            tvDoodadDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvDoodadDetails.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tvDoodadDetails.ContextMenuStrip = tvPopup;
            tvDoodadDetails.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tvDoodadDetails.LineColor = System.Drawing.Color.LightGray;
            tvDoodadDetails.Location = new System.Drawing.Point(7, 7);
            tvDoodadDetails.Margin = new System.Windows.Forms.Padding(4);
            tvDoodadDetails.Name = "tvDoodadDetails";
            tvDoodadDetails.Size = new System.Drawing.Size(375, 466);
            tvDoodadDetails.TabIndex = 0;
            tvDoodadDetails.DoubleClick += TvDoodadDetails_DoubleClick;
            // 
            // btnSearchDoodads
            // 
            btnSearchDoodads.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearchDoodads.Enabled = false;
            btnSearchDoodads.Location = new System.Drawing.Point(579, 9);
            btnSearchDoodads.Margin = new System.Windows.Forms.Padding(4);
            btnSearchDoodads.Name = "btnSearchDoodads";
            btnSearchDoodads.Size = new System.Drawing.Size(92, 26);
            btnSearchDoodads.TabIndex = 14;
            btnSearchDoodads.Text = "Search";
            btnSearchDoodads.UseVisualStyleBackColor = true;
            btnSearchDoodads.Click += BtnSearchDoodads_Click;
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Location = new System.Drawing.Point(9, 15);
            label46.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label46.Name = "label46";
            label46.Size = new System.Drawing.Size(243, 15);
            label46.TabIndex = 13;
            label46.Text = "Search Doodad ID, Group ID, Name or Model";
            // 
            // dgvDoodads
            // 
            dgvDoodads.AllowUserToAddRows = false;
            dgvDoodads.AllowUserToDeleteRows = false;
            dgvDoodads.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvDoodads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDoodads.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvDoodads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoodads.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, Column23, Column28, Column25, Column26, Column31, Column22, Column53 });
            dgvDoodads.Location = new System.Drawing.Point(9, 47);
            dgvDoodads.Margin = new System.Windows.Forms.Padding(4);
            dgvDoodads.Name = "dgvDoodads";
            dgvDoodads.ReadOnly = true;
            dgvDoodads.RowHeadersVisible = false;
            dgvDoodads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDoodads.Size = new System.Drawing.Size(662, 500);
            dgvDoodads.TabIndex = 11;
            dgvDoodads.SelectionChanged += DgvDoodads_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.HeaderText = "ID";
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.ReadOnly = true;
            dataGridViewTextBoxColumn18.Width = 43;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.HeaderText = "Name";
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.ReadOnly = true;
            dataGridViewTextBoxColumn19.Width = 64;
            // 
            // Column23
            // 
            Column23.HeaderText = "Managed";
            Column23.Name = "Column23";
            Column23.ReadOnly = true;
            Column23.Width = 82;
            // 
            // Column28
            // 
            Column28.HeaderText = "Group";
            Column28.Name = "Column28";
            Column28.ReadOnly = true;
            Column28.Width = 65;
            // 
            // Column25
            // 
            Column25.HeaderText = "Percent";
            Column25.Name = "Column25";
            Column25.ReadOnly = true;
            Column25.Width = 72;
            // 
            // Column26
            // 
            Column26.HeaderText = "Faction";
            Column26.Name = "Column26";
            Column26.ReadOnly = true;
            Column26.Width = 71;
            // 
            // Column31
            // 
            Column31.HeaderText = "Model Type";
            Column31.Name = "Column31";
            Column31.ReadOnly = true;
            Column31.Width = 94;
            // 
            // Column22
            // 
            Column22.HeaderText = "Model";
            Column22.Name = "Column22";
            Column22.ReadOnly = true;
            Column22.Width = 66;
            // 
            // Column53
            // 
            Column53.HeaderText = "Spawns";
            Column53.Name = "Column53";
            Column53.ReadOnly = true;
            Column53.Width = 72;
            // 
            // tpFactions
            // 
            tpFactions.Controls.Add(groupBox7);
            tpFactions.Controls.Add(groupBox6);
            tpFactions.Controls.Add(btnFactionsAll);
            tpFactions.Controls.Add(btnSearchFaction);
            tpFactions.Controls.Add(label42);
            tpFactions.Controls.Add(tSearchFaction);
            tpFactions.Controls.Add(dgvFactions);
            tpFactions.Location = new System.Drawing.Point(4, 14);
            tpFactions.Margin = new System.Windows.Forms.Padding(4);
            tpFactions.Name = "tpFactions";
            tpFactions.Padding = new System.Windows.Forms.Padding(4);
            tpFactions.Size = new System.Drawing.Size(1082, 546);
            tpFactions.TabIndex = 7;
            tpFactions.Text = "Factions";
            tpFactions.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            groupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox7.BackColor = System.Drawing.Color.Transparent;
            groupBox7.Controls.Add(lFactionHostilePirate);
            groupBox7.Controls.Add(label49);
            groupBox7.Controls.Add(lFactionHostileHaranya);
            groupBox7.Controls.Add(label47);
            groupBox7.Controls.Add(lFactionHostileNuia);
            groupBox7.Controls.Add(label76);
            groupBox7.ForeColor = System.Drawing.SystemColors.ControlText;
            groupBox7.Location = new System.Drawing.Point(854, 279);
            groupBox7.Margin = new System.Windows.Forms.Padding(4);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new System.Windows.Forms.Padding(4);
            groupBox7.Size = new System.Drawing.Size(216, 101);
            groupBox7.TabIndex = 33;
            groupBox7.TabStop = false;
            groupBox7.Text = "Hostile";
            // 
            // lFactionHostilePirate
            // 
            lFactionHostilePirate.AutoSize = true;
            lFactionHostilePirate.Location = new System.Drawing.Point(124, 71);
            lFactionHostilePirate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionHostilePirate.Name = "lFactionHostilePirate";
            lFactionHostilePirate.Size = new System.Drawing.Size(13, 15);
            lFactionHostilePirate.TabIndex = 5;
            lFactionHostilePirate.Text = "0";
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Location = new System.Drawing.Point(7, 71);
            label49.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label49.Name = "label49";
            label49.Size = new System.Drawing.Size(54, 15);
            label49.TabIndex = 4;
            label49.Text = "vs. Pirate";
            // 
            // lFactionHostileHaranya
            // 
            lFactionHostileHaranya.AutoSize = true;
            lFactionHostileHaranya.Location = new System.Drawing.Point(124, 44);
            lFactionHostileHaranya.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionHostileHaranya.Name = "lFactionHostileHaranya";
            lFactionHostileHaranya.Size = new System.Drawing.Size(13, 15);
            lFactionHostileHaranya.TabIndex = 3;
            lFactionHostileHaranya.Text = "0";
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Location = new System.Drawing.Point(7, 44);
            label47.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label47.Name = "label47";
            label47.Size = new System.Drawing.Size(68, 15);
            label47.TabIndex = 2;
            label47.Text = "vs. Haranya";
            // 
            // lFactionHostileNuia
            // 
            lFactionHostileNuia.AutoSize = true;
            lFactionHostileNuia.Location = new System.Drawing.Point(124, 19);
            lFactionHostileNuia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionHostileNuia.Name = "lFactionHostileNuia";
            lFactionHostileNuia.Size = new System.Drawing.Size(13, 15);
            lFactionHostileNuia.TabIndex = 1;
            lFactionHostileNuia.Text = "0";
            // 
            // label76
            // 
            label76.AutoSize = true;
            label76.Location = new System.Drawing.Point(7, 19);
            label76.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label76.Name = "label76";
            label76.Size = new System.Drawing.Size(49, 15);
            label76.TabIndex = 0;
            label76.Text = "vs. Nuia";
            // 
            // groupBox6
            // 
            groupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox6.BackColor = System.Drawing.Color.Transparent;
            groupBox6.Controls.Add(lFactionMotherID);
            groupBox6.Controls.Add(label65);
            groupBox6.Controls.Add(lFactionDiplomacyLinkID);
            groupBox6.Controls.Add(label63);
            groupBox6.Controls.Add(lFactionIsDiplomacyTarget);
            groupBox6.Controls.Add(label61);
            groupBox6.Controls.Add(lFactionGuardLink);
            groupBox6.Controls.Add(label57);
            groupBox6.Controls.Add(lFactionAggroLink);
            groupBox6.Controls.Add(label54);
            groupBox6.Controls.Add(LFactionPoliticalSystemID);
            groupBox6.Controls.Add(label52);
            groupBox6.Controls.Add(lFactionOwnerTypeID);
            groupBox6.Controls.Add(label50);
            groupBox6.Controls.Add(label44);
            groupBox6.Controls.Add(lFactionOwnerName);
            groupBox6.Controls.Add(lFactionOwnerID);
            groupBox6.Controls.Add(label48);
            groupBox6.Controls.Add(label45);
            groupBox6.Controls.Add(lFactionName);
            groupBox6.Controls.Add(lFactionID);
            groupBox6.Controls.Add(label59);
            groupBox6.ForeColor = System.Drawing.SystemColors.ControlText;
            groupBox6.Location = new System.Drawing.Point(854, 11);
            groupBox6.Margin = new System.Windows.Forms.Padding(4);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new System.Windows.Forms.Padding(4);
            groupBox6.Size = new System.Drawing.Size(216, 261);
            groupBox6.TabIndex = 16;
            groupBox6.TabStop = false;
            groupBox6.Text = "Faction Info";
            // 
            // lFactionMotherID
            // 
            lFactionMotherID.AutoSize = true;
            lFactionMotherID.Location = new System.Drawing.Point(124, 145);
            lFactionMotherID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionMotherID.Name = "lFactionMotherID";
            lFactionMotherID.Size = new System.Drawing.Size(13, 15);
            lFactionMotherID.TabIndex = 32;
            lFactionMotherID.Text = "0";
            // 
            // label65
            // 
            label65.AutoSize = true;
            label65.Location = new System.Drawing.Point(7, 145);
            label65.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label65.Name = "label65";
            label65.Size = new System.Drawing.Size(60, 15);
            label65.TabIndex = 31;
            label65.Text = "Mother ID";
            // 
            // lFactionDiplomacyLinkID
            // 
            lFactionDiplomacyLinkID.AutoSize = true;
            lFactionDiplomacyLinkID.Location = new System.Drawing.Point(124, 232);
            lFactionDiplomacyLinkID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionDiplomacyLinkID.Name = "lFactionDiplomacyLinkID";
            lFactionDiplomacyLinkID.Size = new System.Drawing.Size(13, 15);
            lFactionDiplomacyLinkID.TabIndex = 30;
            lFactionDiplomacyLinkID.Text = "0";
            // 
            // label63
            // 
            label63.AutoSize = true;
            label63.Location = new System.Drawing.Point(7, 232);
            label63.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label63.Name = "label63";
            label63.Size = new System.Drawing.Size(108, 15);
            label63.TabIndex = 29;
            label63.Text = "Displomacy Link ID";
            // 
            // lFactionIsDiplomacyTarget
            // 
            lFactionIsDiplomacyTarget.AutoSize = true;
            lFactionIsDiplomacyTarget.Location = new System.Drawing.Point(124, 217);
            lFactionIsDiplomacyTarget.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionIsDiplomacyTarget.Name = "lFactionIsDiplomacyTarget";
            lFactionIsDiplomacyTarget.Size = new System.Drawing.Size(33, 15);
            lFactionIsDiplomacyTarget.TabIndex = 28;
            lFactionIsDiplomacyTarget.Text = "False";
            // 
            // label61
            // 
            label61.AutoSize = true;
            label61.Location = new System.Drawing.Point(7, 217);
            label61.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label61.Name = "label61";
            label61.Size = new System.Drawing.Size(111, 15);
            label61.TabIndex = 27;
            label61.Text = "Is Diplomacy Target";
            // 
            // lFactionGuardLink
            // 
            lFactionGuardLink.AutoSize = true;
            lFactionGuardLink.Location = new System.Drawing.Point(124, 188);
            lFactionGuardLink.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionGuardLink.Name = "lFactionGuardLink";
            lFactionGuardLink.Size = new System.Drawing.Size(33, 15);
            lFactionGuardLink.TabIndex = 26;
            lFactionGuardLink.Text = "False";
            // 
            // label57
            // 
            label57.AutoSize = true;
            label57.Location = new System.Drawing.Point(7, 188);
            label57.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label57.Name = "label57";
            label57.Size = new System.Drawing.Size(64, 15);
            label57.TabIndex = 25;
            label57.Text = "Guard Link";
            // 
            // lFactionAggroLink
            // 
            lFactionAggroLink.AutoSize = true;
            lFactionAggroLink.Location = new System.Drawing.Point(124, 173);
            lFactionAggroLink.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionAggroLink.Name = "lFactionAggroLink";
            lFactionAggroLink.Size = new System.Drawing.Size(33, 15);
            lFactionAggroLink.TabIndex = 24;
            lFactionAggroLink.Text = "False";
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Location = new System.Drawing.Point(7, 173);
            label54.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label54.Name = "label54";
            label54.Size = new System.Drawing.Size(65, 15);
            label54.TabIndex = 23;
            label54.Text = "Aggro Link";
            // 
            // LFactionPoliticalSystemID
            // 
            LFactionPoliticalSystemID.AutoSize = true;
            LFactionPoliticalSystemID.Location = new System.Drawing.Point(124, 120);
            LFactionPoliticalSystemID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LFactionPoliticalSystemID.Name = "LFactionPoliticalSystemID";
            LFactionPoliticalSystemID.Size = new System.Drawing.Size(13, 15);
            LFactionPoliticalSystemID.TabIndex = 22;
            LFactionPoliticalSystemID.Text = "0";
            // 
            // label52
            // 
            label52.AutoSize = true;
            label52.Location = new System.Drawing.Point(7, 120);
            label52.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label52.Name = "label52";
            label52.Size = new System.Drawing.Size(104, 15);
            label52.TabIndex = 21;
            label52.Text = "Political System ID";
            // 
            // lFactionOwnerTypeID
            // 
            lFactionOwnerTypeID.AutoSize = true;
            lFactionOwnerTypeID.Location = new System.Drawing.Point(124, 77);
            lFactionOwnerTypeID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionOwnerTypeID.Name = "lFactionOwnerTypeID";
            lFactionOwnerTypeID.Size = new System.Drawing.Size(13, 15);
            lFactionOwnerTypeID.TabIndex = 20;
            lFactionOwnerTypeID.Text = "0";
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Location = new System.Drawing.Point(7, 77);
            label50.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label50.Name = "label50";
            label50.Size = new System.Drawing.Size(84, 15);
            label50.TabIndex = 19;
            label50.Text = "Owner Type ID";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Location = new System.Drawing.Point(7, 62);
            label44.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label44.Name = "label44";
            label44.Size = new System.Drawing.Size(77, 15);
            label44.TabIndex = 18;
            label44.Text = "Owner Name";
            // 
            // lFactionOwnerName
            // 
            lFactionOwnerName.AutoSize = true;
            lFactionOwnerName.Location = new System.Drawing.Point(124, 62);
            lFactionOwnerName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionOwnerName.Name = "lFactionOwnerName";
            lFactionOwnerName.Size = new System.Drawing.Size(50, 15);
            lFactionOwnerName.TabIndex = 17;
            lFactionOwnerName.Text = "<none>";
            // 
            // lFactionOwnerID
            // 
            lFactionOwnerID.AutoSize = true;
            lFactionOwnerID.Location = new System.Drawing.Point(124, 92);
            lFactionOwnerID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionOwnerID.Name = "lFactionOwnerID";
            lFactionOwnerID.Size = new System.Drawing.Size(13, 15);
            lFactionOwnerID.TabIndex = 16;
            lFactionOwnerID.Text = "0";
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Location = new System.Drawing.Point(7, 92);
            label48.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label48.Name = "label48";
            label48.Size = new System.Drawing.Size(56, 15);
            label48.TabIndex = 15;
            label48.Text = "Owner ID";
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Location = new System.Drawing.Point(7, 34);
            label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label45.Name = "label45";
            label45.Size = new System.Drawing.Size(39, 15);
            label45.TabIndex = 14;
            label45.Text = "Name";
            // 
            // lFactionName
            // 
            lFactionName.AutoSize = true;
            lFactionName.Location = new System.Drawing.Point(124, 34);
            lFactionName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionName.Name = "lFactionName";
            lFactionName.Size = new System.Drawing.Size(50, 15);
            lFactionName.TabIndex = 3;
            lFactionName.Text = "<none>";
            // 
            // lFactionID
            // 
            lFactionID.AutoSize = true;
            lFactionID.Location = new System.Drawing.Point(124, 19);
            lFactionID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lFactionID.Name = "lFactionID";
            lFactionID.Size = new System.Drawing.Size(13, 15);
            lFactionID.TabIndex = 1;
            lFactionID.Text = "0";
            // 
            // label59
            // 
            label59.AutoSize = true;
            label59.Location = new System.Drawing.Point(7, 19);
            label59.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label59.Name = "label59";
            label59.Size = new System.Drawing.Size(35, 15);
            label59.TabIndex = 0;
            label59.Text = "Index";
            // 
            // btnFactionsAll
            // 
            btnFactionsAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnFactionsAll.Location = new System.Drawing.Point(754, 9);
            btnFactionsAll.Margin = new System.Windows.Forms.Padding(4);
            btnFactionsAll.Name = "btnFactionsAll";
            btnFactionsAll.Size = new System.Drawing.Size(92, 26);
            btnFactionsAll.TabIndex = 15;
            btnFactionsAll.Text = "Show All";
            btnFactionsAll.UseVisualStyleBackColor = true;
            btnFactionsAll.Click += BtnFactionsAll_Click;
            // 
            // btnSearchFaction
            // 
            btnSearchFaction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearchFaction.Enabled = false;
            btnSearchFaction.Location = new System.Drawing.Point(655, 9);
            btnSearchFaction.Margin = new System.Windows.Forms.Padding(4);
            btnSearchFaction.Name = "btnSearchFaction";
            btnSearchFaction.Size = new System.Drawing.Size(92, 26);
            btnSearchFaction.TabIndex = 14;
            btnSearchFaction.Text = "Search";
            btnSearchFaction.UseVisualStyleBackColor = true;
            btnSearchFaction.Click += BtnSearchFaction_Click;
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Location = new System.Drawing.Point(9, 15);
            label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label42.Name = "label42";
            label42.Size = new System.Drawing.Size(227, 15);
            label42.TabIndex = 13;
            label42.Text = "Search Faction ID, Name (includes owner)";
            // 
            // tSearchFaction
            // 
            tSearchFaction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tSearchFaction.Location = new System.Drawing.Point(258, 11);
            tSearchFaction.Margin = new System.Windows.Forms.Padding(4);
            tSearchFaction.Name = "tSearchFaction";
            tSearchFaction.Size = new System.Drawing.Size(389, 23);
            tSearchFaction.TabIndex = 12;
            tSearchFaction.TextChanged += TSearchFaction_TextChanged;
            tSearchFaction.KeyDown += TSearchFaction_KeyDown;
            // 
            // dgvFactions
            // 
            dgvFactions.AllowUserToAddRows = false;
            dgvFactions.AllowUserToDeleteRows = false;
            dgvFactions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvFactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvFactions.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvFactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, Column30, Column24, Column29 });
            dgvFactions.Location = new System.Drawing.Point(9, 47);
            dgvFactions.Margin = new System.Windows.Forms.Padding(4);
            dgvFactions.Name = "dgvFactions";
            dgvFactions.ReadOnly = true;
            dgvFactions.RowHeadersVisible = false;
            dgvFactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvFactions.Size = new System.Drawing.Size(837, 500);
            dgvFactions.TabIndex = 11;
            dgvFactions.SelectionChanged += DgvFactions_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.HeaderText = "ID";
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.ReadOnly = true;
            dataGridViewTextBoxColumn15.Width = 43;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.HeaderText = "Name";
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.ReadOnly = true;
            dataGridViewTextBoxColumn16.Width = 64;
            // 
            // Column30
            // 
            Column30.HeaderText = "Mother";
            Column30.Name = "Column30";
            Column30.ReadOnly = true;
            Column30.Width = 71;
            // 
            // Column24
            // 
            Column24.HeaderText = "Owner";
            Column24.Name = "Column24";
            Column24.ReadOnly = true;
            Column24.Width = 67;
            // 
            // Column29
            // 
            Column29.HeaderText = "Diplomacy";
            Column29.Name = "Column29";
            Column29.ReadOnly = true;
            Column29.Width = 89;
            // 
            // tpItems
            // 
            tpItems.Controls.Add(cbItemSearch);
            tpItems.Controls.Add(label139);
            tpItems.Controls.Add(cbItemSearchType);
            tpItems.Controls.Add(cbItemSearchRange);
            tpItems.Controls.Add(label135);
            tpItems.Controls.Add(label83);
            tpItems.Controls.Add(cbItemSearchItemCategoryTypeList);
            tpItems.Controls.Add(label51);
            tpItems.Controls.Add(cbItemSearchItemArmorSlotTypeList);
            tpItems.Controls.Add(btnFindItemSkill);
            tpItems.Controls.Add(groupBox1);
            tpItems.Controls.Add(btnItemSearch);
            tpItems.Controls.Add(dgvItem);
            tpItems.Controls.Add(btnFindItemInLoot);
            tpItems.Controls.Add(label1);
            tpItems.Location = new System.Drawing.Point(4, 14);
            tpItems.Margin = new System.Windows.Forms.Padding(4);
            tpItems.Name = "tpItems";
            tpItems.Padding = new System.Windows.Forms.Padding(4);
            tpItems.Size = new System.Drawing.Size(1082, 546);
            tpItems.TabIndex = 1;
            tpItems.Text = "Items";
            tpItems.UseVisualStyleBackColor = true;
            // 
            // cbItemSearch
            // 
            cbItemSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbItemSearch.FormattingEnabled = true;
            cbItemSearch.Location = new System.Drawing.Point(224, 8);
            cbItemSearch.Name = "cbItemSearch";
            cbItemSearch.Size = new System.Drawing.Size(391, 23);
            cbItemSearch.TabIndex = 22;
            cbItemSearch.SelectedIndexChanged += TItemSearch_TextChanged;
            cbItemSearch.TextChanged += TItemSearch_TextChanged;
            cbItemSearch.KeyDown += TItemSearch_KeyDown;
            // 
            // label139
            // 
            label139.AutoSize = true;
            label139.Location = new System.Drawing.Point(9, 38);
            label139.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label139.Name = "label139";
            label139.Size = new System.Drawing.Size(32, 15);
            label139.TabIndex = 21;
            label139.Text = "Type";
            // 
            // cbItemSearchType
            // 
            cbItemSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbItemSearchType.FormattingEnabled = true;
            cbItemSearchType.Items.AddRange(new object[] { "Any", "Head (1)", "Neck (2)", "Chest (3)", "Waist (4)", "Legs (5)", "Hands (6)", "Feet (7)", "Arms (8)", "Back (9)", "Ear (10)", "Finger (11)", "Undershirt (12)", "Underpants (13)", "Mainhand (14)", "Offhand (15)", "TwoHanded (16)", "OneHanded (17)", "Ranged (18)", "Ammunition (19)", "Shield (20)", "Instrument (21)", "Bag (22)", "Face (23)", "Hair (24)", "Glasses (25)", "Reserved (26)", "Tail (27)", "Body (28)", "Beard (29)", "Backpack (30)", "Cosplay (31)" });
            cbItemSearchType.Location = new System.Drawing.Point(52, 35);
            cbItemSearchType.Margin = new System.Windows.Forms.Padding(4);
            cbItemSearchType.Name = "cbItemSearchType";
            cbItemSearchType.Size = new System.Drawing.Size(166, 23);
            cbItemSearchType.TabIndex = 20;
            cbItemSearchType.SelectedIndexChanged += CbItemSearchFilterChanged;
            // 
            // cbItemSearchRange
            // 
            cbItemSearchRange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cbItemSearchRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbItemSearchRange.FormattingEnabled = true;
            cbItemSearchRange.Items.AddRange(new object[] { "All", "Region Specific", "Extra" });
            cbItemSearchRange.Location = new System.Drawing.Point(554, 35);
            cbItemSearchRange.Margin = new System.Windows.Forms.Padding(4);
            cbItemSearchRange.Name = "cbItemSearchRange";
            cbItemSearchRange.Size = new System.Drawing.Size(159, 23);
            cbItemSearchRange.TabIndex = 19;
            cbItemSearchRange.SelectedIndexChanged += CbItemSearchFilterChanged;
            // 
            // label135
            // 
            label135.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            label135.AutoSize = true;
            label135.Location = new System.Drawing.Point(502, 38);
            label135.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label135.Name = "label135";
            label135.Size = new System.Drawing.Size(40, 15);
            label135.TabIndex = 18;
            label135.Text = "Range";
            // 
            // label83
            // 
            label83.AutoSize = true;
            label83.Location = new System.Drawing.Point(9, 66);
            label83.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label83.Name = "label83";
            label83.Size = new System.Drawing.Size(55, 15);
            label83.TabIndex = 17;
            label83.Text = "Category";
            // 
            // cbItemSearchItemCategoryTypeList
            // 
            cbItemSearchItemCategoryTypeList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbItemSearchItemCategoryTypeList.FormattingEnabled = true;
            cbItemSearchItemCategoryTypeList.Items.AddRange(new object[] { "---" });
            cbItemSearchItemCategoryTypeList.Location = new System.Drawing.Point(80, 62);
            cbItemSearchItemCategoryTypeList.Margin = new System.Windows.Forms.Padding(4);
            cbItemSearchItemCategoryTypeList.Name = "cbItemSearchItemCategoryTypeList";
            cbItemSearchItemCategoryTypeList.Size = new System.Drawing.Size(138, 23);
            cbItemSearchItemCategoryTypeList.TabIndex = 16;
            cbItemSearchItemCategoryTypeList.SelectedIndexChanged += CbItemSearchFilterChanged;
            // 
            // label51
            // 
            label51.AutoSize = true;
            label51.Location = new System.Drawing.Point(226, 38);
            label51.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label51.Name = "label51";
            label51.Size = new System.Drawing.Size(54, 15);
            label51.TabIndex = 15;
            label51.Text = "Gear Slot";
            // 
            // cbItemSearchItemArmorSlotTypeList
            // 
            cbItemSearchItemArmorSlotTypeList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbItemSearchItemArmorSlotTypeList.FormattingEnabled = true;
            cbItemSearchItemArmorSlotTypeList.Items.AddRange(new object[] { "Any", "Head (1)", "Neck (2)", "Chest (3)", "Waist (4)", "Legs (5)", "Hands (6)", "Feet (7)", "Arms (8)", "Back (9)", "Ear (10)", "Finger (11)", "Undershirt (12)", "Underpants (13)", "Mainhand (14)", "Offhand (15)", "TwoHanded (16)", "OneHanded (17)", "Ranged (18)", "Ammunition (19)", "Shield (20)", "Instrument (21)", "Bag (22)", "Face (23)", "Hair (24)", "Glasses (25)", "Reserved (26)", "Tail (27)", "Body (28)", "Beard (29)", "Backpack (30)", "Cosplay (31)" });
            cbItemSearchItemArmorSlotTypeList.Location = new System.Drawing.Point(293, 35);
            cbItemSearchItemArmorSlotTypeList.Margin = new System.Windows.Forms.Padding(4);
            cbItemSearchItemArmorSlotTypeList.Name = "cbItemSearchItemArmorSlotTypeList";
            cbItemSearchItemArmorSlotTypeList.Size = new System.Drawing.Size(153, 23);
            cbItemSearchItemArmorSlotTypeList.TabIndex = 14;
            cbItemSearchItemArmorSlotTypeList.SelectedIndexChanged += CbItemSearchFilterChanged;
            // 
            // btnFindItemSkill
            // 
            btnFindItemSkill.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnFindItemSkill.BackColor = System.Drawing.SystemColors.Control;
            btnFindItemSkill.ForeColor = System.Drawing.SystemColors.ControlText;
            btnFindItemSkill.Location = new System.Drawing.Point(113, 517);
            btnFindItemSkill.Margin = new System.Windows.Forms.Padding(4);
            btnFindItemSkill.Name = "btnFindItemSkill";
            btnFindItemSkill.Size = new System.Drawing.Size(130, 26);
            btnFindItemSkill.TabIndex = 12;
            btnFindItemSkill.Text = "Find related Skills";
            btnFindItemSkill.UseVisualStyleBackColor = false;
            btnFindItemSkill.Click += BtnFindItemSkill_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBox1.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox1.Controls.Add(lItemImplId);
            groupBox1.Controls.Add(label140);
            groupBox1.Controls.Add(lItemTags);
            groupBox1.Controls.Add(label127);
            groupBox1.Controls.Add(lItemAddGMCommand);
            groupBox1.Controls.Add(itemIcon);
            groupBox1.Controls.Add(rtItemDesc);
            groupBox1.Controls.Add(lItemLevel);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lItemCategory);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(lItemName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lItemID);
            groupBox1.Controls.Add(label3);
            groupBox1.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox1.Location = new System.Drawing.Point(721, 10);
            groupBox1.Margin = new System.Windows.Forms.Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(4);
            groupBox1.Size = new System.Drawing.Size(352, 532);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Item Info";
            // 
            // lItemImplId
            // 
            lItemImplId.AutoSize = true;
            lItemImplId.Location = new System.Drawing.Point(68, 34);
            lItemImplId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemImplId.Name = "lItemImplId";
            lItemImplId.Size = new System.Drawing.Size(13, 15);
            lItemImplId.TabIndex = 27;
            lItemImplId.Text = "0";
            // 
            // label140
            // 
            label140.AutoSize = true;
            label140.Location = new System.Drawing.Point(7, 34);
            label140.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label140.Name = "label140";
            label140.Size = new System.Drawing.Size(32, 15);
            label140.TabIndex = 26;
            label140.Text = "Type";
            // 
            // lItemTags
            // 
            lItemTags.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lItemTags.AutoSize = true;
            lItemTags.Location = new System.Drawing.Point(7, 455);
            lItemTags.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemTags.Name = "lItemTags";
            lItemTags.Size = new System.Drawing.Size(22, 15);
            lItemTags.TabIndex = 25;
            lItemTags.Text = "???";
            // 
            // label127
            // 
            label127.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label127.AutoSize = true;
            label127.Location = new System.Drawing.Point(7, 440);
            label127.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label127.Name = "label127";
            label127.Size = new System.Drawing.Size(31, 15);
            label127.TabIndex = 24;
            label127.Text = "Tags";
            // 
            // lItemAddGMCommand
            // 
            lItemAddGMCommand.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lItemAddGMCommand.AutoSize = true;
            lItemAddGMCommand.Location = new System.Drawing.Point(7, 509);
            lItemAddGMCommand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemAddGMCommand.Name = "lItemAddGMCommand";
            lItemAddGMCommand.Size = new System.Drawing.Size(56, 15);
            lItemAddGMCommand.TabIndex = 12;
            lItemAddGMCommand.Text = "/additem";
            // 
            // itemIcon
            // 
            itemIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            itemIcon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            itemIcon.Location = new System.Drawing.Point(271, 16);
            itemIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            itemIcon.Name = "itemIcon";
            itemIcon.Size = new System.Drawing.Size(75, 74);
            itemIcon.TabIndex = 11;
            itemIcon.Text = "???";
            itemIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rtItemDesc
            // 
            rtItemDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtItemDesc.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            rtItemDesc.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            rtItemDesc.Location = new System.Drawing.Point(10, 113);
            rtItemDesc.Margin = new System.Windows.Forms.Padding(4);
            rtItemDesc.Name = "rtItemDesc";
            rtItemDesc.Size = new System.Drawing.Size(334, 323);
            rtItemDesc.TabIndex = 10;
            rtItemDesc.Text = "";
            // 
            // lItemLevel
            // 
            lItemLevel.AutoSize = true;
            lItemLevel.Location = new System.Drawing.Point(68, 90);
            lItemLevel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemLevel.Name = "lItemLevel";
            lItemLevel.Size = new System.Drawing.Size(34, 15);
            lItemLevel.TabIndex = 8;
            lItemLevel.Text = "none";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(7, 90);
            label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(34, 15);
            label6.TabIndex = 7;
            label6.Text = "Level";
            // 
            // lItemCategory
            // 
            lItemCategory.AutoSize = true;
            lItemCategory.Location = new System.Drawing.Point(68, 75);
            lItemCategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemCategory.Name = "lItemCategory";
            lItemCategory.Size = new System.Drawing.Size(13, 15);
            lItemCategory.TabIndex = 5;
            lItemCategory.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(7, 75);
            label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(55, 15);
            label5.TabIndex = 4;
            label5.Text = "Category";
            // 
            // lItemName
            // 
            lItemName.AutoSize = true;
            lItemName.Location = new System.Drawing.Point(68, 55);
            lItemName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemName.Name = "lItemName";
            lItemName.Size = new System.Drawing.Size(50, 15);
            lItemName.TabIndex = 3;
            lItemName.Text = "<none>";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(7, 55);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(39, 15);
            label4.TabIndex = 2;
            label4.Text = "Name";
            // 
            // lItemID
            // 
            lItemID.AutoSize = true;
            lItemID.Location = new System.Drawing.Point(68, 19);
            lItemID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lItemID.Name = "lItemID";
            lItemID.Size = new System.Drawing.Size(13, 15);
            lItemID.TabIndex = 1;
            lItemID.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(7, 19);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(35, 15);
            label3.TabIndex = 0;
            label3.Text = "Index";
            // 
            // btnItemSearch
            // 
            btnItemSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnItemSearch.Enabled = false;
            btnItemSearch.Location = new System.Drawing.Point(622, 5);
            btnItemSearch.Margin = new System.Windows.Forms.Padding(4);
            btnItemSearch.Name = "btnItemSearch";
            btnItemSearch.Size = new System.Drawing.Size(92, 26);
            btnItemSearch.TabIndex = 3;
            btnItemSearch.Text = "Search";
            btnItemSearch.UseVisualStyleBackColor = true;
            btnItemSearch.Click += BtnItemSearch_Click;
            // 
            // dgvItem
            // 
            dgvItem.AllowUserToAddRows = false;
            dgvItem.AllowUserToDeleteRows = false;
            dgvItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvItem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvItem.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Item_ID, Item_Name_EN_US });
            dgvItem.Location = new System.Drawing.Point(13, 124);
            dgvItem.Margin = new System.Windows.Forms.Padding(4);
            dgvItem.Name = "dgvItem";
            dgvItem.ReadOnly = true;
            dgvItem.RowHeadersVisible = false;
            dgvItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvItem.Size = new System.Drawing.Size(701, 385);
            dgvItem.TabIndex = 2;
            dgvItem.SelectionChanged += DgvItemSearch_SelectionChanged;
            // 
            // Item_ID
            // 
            Item_ID.HeaderText = "ID";
            Item_ID.Name = "Item_ID";
            Item_ID.ReadOnly = true;
            Item_ID.Width = 43;
            // 
            // Item_Name_EN_US
            // 
            Item_Name_EN_US.FillWeight = 200F;
            Item_Name_EN_US.HeaderText = "Name";
            Item_Name_EN_US.Name = "Item_Name_EN_US";
            Item_Name_EN_US.ReadOnly = true;
            Item_Name_EN_US.Width = 64;
            // 
            // btnFindItemInLoot
            // 
            btnFindItemInLoot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnFindItemInLoot.BackColor = System.Drawing.SystemColors.Control;
            btnFindItemInLoot.ForeColor = System.Drawing.SystemColors.ControlText;
            btnFindItemInLoot.Location = new System.Drawing.Point(13, 517);
            btnFindItemInLoot.Margin = new System.Windows.Forms.Padding(4);
            btnFindItemInLoot.Name = "btnFindItemInLoot";
            btnFindItemInLoot.Size = new System.Drawing.Size(93, 26);
            btnFindItemInLoot.TabIndex = 9;
            btnFindItemInLoot.Text = "Find in Loot";
            btnFindItemInLoot.UseVisualStyleBackColor = false;
            btnFindItemInLoot.Click += BtnFindItemInLoot_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(9, 10);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(210, 15);
            label1.TabIndex = 1;
            label1.Text = "Search in Item ID, Name or description";
            // 
            // tpLoot
            // 
            tpLoot.Controls.Add(label141);
            tpLoot.Controls.Add(groupBox11);
            tpLoot.Controls.Add(btnLootSearch);
            tpLoot.Controls.Add(label7);
            tpLoot.Controls.Add(tLootSearch);
            tpLoot.Controls.Add(dgvLoot);
            tpLoot.Location = new System.Drawing.Point(4, 14);
            tpLoot.Margin = new System.Windows.Forms.Padding(4);
            tpLoot.Name = "tpLoot";
            tpLoot.Padding = new System.Windows.Forms.Padding(4);
            tpLoot.Size = new System.Drawing.Size(1082, 546);
            tpLoot.TabIndex = 2;
            tpLoot.Text = "Loot";
            tpLoot.UseVisualStyleBackColor = true;
            // 
            // label141
            // 
            label141.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label141.AutoSize = true;
            label141.Location = new System.Drawing.Point(9, 458);
            label141.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label141.Name = "label141";
            label141.Size = new System.Drawing.Size(422, 15);
            label141.TabIndex = 8;
            label141.Text = "* Drop-rates displayed are experimental and may not represent intended values";
            // 
            // groupBox11
            // 
            groupBox11.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox11.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox11.Controls.Add(btnFindLootNpc);
            groupBox11.Controls.Add(LLootPackGroupNumber);
            groupBox11.Controls.Add(label74);
            groupBox11.Controls.Add(LLootGroupPackID);
            groupBox11.Controls.Add(label101);
            groupBox11.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox11.Location = new System.Drawing.Point(9, 476);
            groupBox11.Margin = new System.Windows.Forms.Padding(4);
            groupBox11.Name = "groupBox11";
            groupBox11.Padding = new System.Windows.Forms.Padding(4);
            groupBox11.Size = new System.Drawing.Size(1062, 71);
            groupBox11.TabIndex = 7;
            groupBox11.TabStop = false;
            groupBox11.Text = "Loot Pack Info";
            // 
            // btnFindLootNpc
            // 
            btnFindLootNpc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnFindLootNpc.Enabled = false;
            btnFindLootNpc.ForeColor = System.Drawing.Color.Black;
            btnFindLootNpc.Location = new System.Drawing.Point(845, 13);
            btnFindLootNpc.Margin = new System.Windows.Forms.Padding(4);
            btnFindLootNpc.Name = "btnFindLootNpc";
            btnFindLootNpc.Size = new System.Drawing.Size(210, 26);
            btnFindLootNpc.TabIndex = 28;
            btnFindLootNpc.Text = "What NPC Drops This ?";
            btnFindLootNpc.UseVisualStyleBackColor = true;
            btnFindLootNpc.Click += BtnFindLootNpc_Click;
            // 
            // LLootPackGroupNumber
            // 
            LLootPackGroupNumber.AutoSize = true;
            LLootPackGroupNumber.Location = new System.Drawing.Point(68, 36);
            LLootPackGroupNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LLootPackGroupNumber.Name = "LLootPackGroupNumber";
            LLootPackGroupNumber.Size = new System.Drawing.Size(13, 15);
            LLootPackGroupNumber.TabIndex = 3;
            LLootPackGroupNumber.Text = "0";
            // 
            // label74
            // 
            label74.AutoSize = true;
            label74.Location = new System.Drawing.Point(7, 36);
            label74.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label74.Name = "label74";
            label74.Size = new System.Drawing.Size(40, 15);
            label74.TabIndex = 2;
            label74.Text = "Group";
            // 
            // LLootGroupPackID
            // 
            LLootGroupPackID.AutoSize = true;
            LLootGroupPackID.Location = new System.Drawing.Point(68, 19);
            LLootGroupPackID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LLootGroupPackID.Name = "LLootGroupPackID";
            LLootGroupPackID.Size = new System.Drawing.Size(13, 15);
            LLootGroupPackID.TabIndex = 1;
            LLootGroupPackID.Text = "0";
            // 
            // label101
            // 
            label101.AutoSize = true;
            label101.Location = new System.Drawing.Point(7, 19);
            label101.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label101.Name = "label101";
            label101.Size = new System.Drawing.Size(35, 15);
            label101.TabIndex = 0;
            label101.Text = "Index";
            // 
            // btnLootSearch
            // 
            btnLootSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLootSearch.Enabled = false;
            btnLootSearch.Location = new System.Drawing.Point(979, 10);
            btnLootSearch.Margin = new System.Windows.Forms.Padding(4);
            btnLootSearch.Name = "btnLootSearch";
            btnLootSearch.Size = new System.Drawing.Size(92, 26);
            btnLootSearch.TabIndex = 6;
            btnLootSearch.Text = "Search";
            btnLootSearch.UseVisualStyleBackColor = true;
            btnLootSearch.Click += BtnLootSearch_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(9, 16);
            label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(111, 15);
            label7.TabIndex = 5;
            label7.Text = "Search Loot Pack ID";
            // 
            // tLootSearch
            // 
            tLootSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tLootSearch.Location = new System.Drawing.Point(141, 13);
            tLootSearch.Margin = new System.Windows.Forms.Padding(4);
            tLootSearch.Name = "tLootSearch";
            tLootSearch.Size = new System.Drawing.Size(830, 23);
            tLootSearch.TabIndex = 4;
            tLootSearch.TextChanged += TLootSearch_TextChanged;
            tLootSearch.KeyDown += TLootSearch_KeyDown;
            // 
            // dgvLoot
            // 
            dgvLoot.AllowUserToAddRows = false;
            dgvLoot.AllowUserToDeleteRows = false;
            dgvLoot.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvLoot.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvLoot.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvLoot.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoot.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, Column2, Column1, Column9, Column3, Column4, Column6, Column7, Column8, LootGroupRate });
            dgvLoot.Location = new System.Drawing.Point(9, 49);
            dgvLoot.Margin = new System.Windows.Forms.Padding(4);
            dgvLoot.Name = "dgvLoot";
            dgvLoot.ReadOnly = true;
            dgvLoot.RowHeadersVisible = false;
            dgvLoot.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvLoot.Size = new System.Drawing.Size(1062, 406);
            dgvLoot.TabIndex = 3;
            dgvLoot.SelectionChanged += DgvLoot_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 43;
            // 
            // Column2
            // 
            Column2.HeaderText = "Loot Pack ID";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 80;
            // 
            // Column1
            // 
            Column1.HeaderText = "Item ID";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 65;
            // 
            // Column9
            // 
            Column9.HeaderText = "Name";
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            Column9.Width = 64;
            // 
            // Column3
            // 
            Column3.HeaderText = "Drop Rate";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 78;
            // 
            // Column4
            // 
            Column4.HeaderText = "Amount";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 76;
            // 
            // Column6
            // 
            Column6.HeaderText = "Grade ID";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 71;
            // 
            // Column7
            // 
            Column7.HeaderText = "Always Drop";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 90;
            // 
            // Column8
            // 
            Column8.HeaderText = "Group";
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            Column8.Width = 65;
            // 
            // LootGroupRate
            // 
            LootGroupRate.HeaderText = "(Loot Group Drop Rate)";
            LootGroupRate.Name = "LootGroupRate";
            LootGroupRate.ReadOnly = true;
            LootGroupRate.Width = 117;
            // 
            // tpNPCs
            // 
            tpNPCs.Controls.Add(cbSearchNPC);
            tpNPCs.Controls.Add(groupBox13);
            tpNPCs.Controls.Add(btnSearchNPC);
            tpNPCs.Controls.Add(label39);
            tpNPCs.Controls.Add(dgvNPCs);
            tpNPCs.Location = new System.Drawing.Point(4, 14);
            tpNPCs.Margin = new System.Windows.Forms.Padding(4);
            tpNPCs.Name = "tpNPCs";
            tpNPCs.Padding = new System.Windows.Forms.Padding(4);
            tpNPCs.Size = new System.Drawing.Size(1082, 546);
            tpNPCs.TabIndex = 6;
            tpNPCs.Text = "NPCs";
            tpNPCs.UseVisualStyleBackColor = true;
            // 
            // cbSearchNPC
            // 
            cbSearchNPC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbSearchNPC.FormattingEnabled = true;
            cbSearchNPC.Location = new System.Drawing.Point(200, 11);
            cbSearchNPC.Name = "cbSearchNPC";
            cbSearchNPC.Size = new System.Drawing.Size(317, 23);
            cbSearchNPC.TabIndex = 14;
            cbSearchNPC.SelectedIndexChanged += TSearchNPC_TextChanged;
            cbSearchNPC.TextChanged += TSearchNPC_TextChanged;
            cbSearchNPC.KeyDown += TSearchNPC_KeyDown;
            // 
            // groupBox13
            // 
            groupBox13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBox13.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox13.Controls.Add(cbNpcCollapseLoot);
            groupBox13.Controls.Add(tvNPCInfo);
            groupBox13.Controls.Add(btnShowNpcLoot);
            groupBox13.Controls.Add(btnShowNPCsOnMap);
            groupBox13.Controls.Add(lNPCTags);
            groupBox13.Controls.Add(label125);
            groupBox13.Controls.Add(lGMNPCSpawn);
            groupBox13.Controls.Add(lNPCTemplate);
            groupBox13.Controls.Add(label81);
            groupBox13.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox13.Location = new System.Drawing.Point(624, 11);
            groupBox13.Margin = new System.Windows.Forms.Padding(4);
            groupBox13.Name = "groupBox13";
            groupBox13.Padding = new System.Windows.Forms.Padding(4);
            groupBox13.Size = new System.Drawing.Size(446, 532);
            groupBox13.TabIndex = 13;
            groupBox13.TabStop = false;
            groupBox13.Text = "NPC Info";
            // 
            // cbNpcCollapseLoot
            // 
            cbNpcCollapseLoot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cbNpcCollapseLoot.AutoSize = true;
            cbNpcCollapseLoot.Checked = true;
            cbNpcCollapseLoot.CheckState = System.Windows.Forms.CheckState.Checked;
            cbNpcCollapseLoot.Location = new System.Drawing.Point(10, 441);
            cbNpcCollapseLoot.Name = "cbNpcCollapseLoot";
            cbNpcCollapseLoot.Size = new System.Drawing.Size(184, 19);
            cbNpcCollapseLoot.TabIndex = 32;
            cbNpcCollapseLoot.Text = "Collapse Loot node by default";
            cbNpcCollapseLoot.UseVisualStyleBackColor = true;
            // 
            // tvNPCInfo
            // 
            tvNPCInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvNPCInfo.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tvNPCInfo.ContextMenuStrip = tvPopup;
            tvNPCInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            tvNPCInfo.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tvNPCInfo.ImageIndex = 0;
            tvNPCInfo.ImageList = ilMiniIcons;
            tvNPCInfo.ItemHeight = 24;
            tvNPCInfo.Location = new System.Drawing.Point(8, 38);
            tvNPCInfo.Margin = new System.Windows.Forms.Padding(4);
            tvNPCInfo.Name = "tvNPCInfo";
            treeNode1.Name = "SkillNode";
            treeNode1.Text = "NPC";
            tvNPCInfo.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode1 });
            tvNPCInfo.SelectedImageIndex = 0;
            tvNPCInfo.Size = new System.Drawing.Size(430, 329);
            tvNPCInfo.TabIndex = 31;
            tvNPCInfo.DoubleClick += TvNpcInfo_DoubleClick;
            // 
            // btnShowNpcLoot
            // 
            btnShowNpcLoot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnShowNpcLoot.Enabled = false;
            btnShowNpcLoot.ForeColor = System.Drawing.Color.Black;
            btnShowNpcLoot.Location = new System.Drawing.Point(10, 467);
            btnShowNpcLoot.Margin = new System.Windows.Forms.Padding(4);
            btnShowNpcLoot.Name = "btnShowNpcLoot";
            btnShowNpcLoot.Size = new System.Drawing.Size(428, 25);
            btnShowNpcLoot.TabIndex = 27;
            btnShowNpcLoot.Text = "Find Loot";
            btnShowNpcLoot.UseVisualStyleBackColor = true;
            btnShowNpcLoot.Click += BtnShowNpcLoot_Click;
            // 
            // btnShowNPCsOnMap
            // 
            btnShowNPCsOnMap.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnShowNPCsOnMap.ForeColor = System.Drawing.Color.Black;
            btnShowNPCsOnMap.Location = new System.Drawing.Point(10, 499);
            btnShowNPCsOnMap.Margin = new System.Windows.Forms.Padding(4);
            btnShowNPCsOnMap.Name = "btnShowNPCsOnMap";
            btnShowNPCsOnMap.Size = new System.Drawing.Size(428, 25);
            btnShowNPCsOnMap.TabIndex = 26;
            btnShowNPCsOnMap.Text = "Find Selected";
            btnShowNPCsOnMap.UseVisualStyleBackColor = true;
            btnShowNPCsOnMap.Click += BtnShowNPCsOnMap_Click;
            // 
            // lNPCTags
            // 
            lNPCTags.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lNPCTags.AutoSize = true;
            lNPCTags.Location = new System.Drawing.Point(7, 398);
            lNPCTags.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lNPCTags.Name = "lNPCTags";
            lNPCTags.Size = new System.Drawing.Size(22, 15);
            lNPCTags.TabIndex = 25;
            lNPCTags.Text = "???";
            // 
            // label125
            // 
            label125.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label125.AutoSize = true;
            label125.Location = new System.Drawing.Point(7, 370);
            label125.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label125.Name = "label125";
            label125.Size = new System.Drawing.Size(31, 15);
            label125.TabIndex = 24;
            label125.Text = "Tags";
            // 
            // lGMNPCSpawn
            // 
            lGMNPCSpawn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lGMNPCSpawn.AutoSize = true;
            lGMNPCSpawn.Location = new System.Drawing.Point(7, 424);
            lGMNPCSpawn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lGMNPCSpawn.Name = "lGMNPCSpawn";
            lGMNPCSpawn.Size = new System.Drawing.Size(46, 15);
            lGMNPCSpawn.TabIndex = 13;
            lGMNPCSpawn.Text = "/spawn";
            // 
            // lNPCTemplate
            // 
            lNPCTemplate.AutoSize = true;
            lNPCTemplate.Location = new System.Drawing.Point(68, 19);
            lNPCTemplate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lNPCTemplate.Name = "lNPCTemplate";
            lNPCTemplate.Size = new System.Drawing.Size(13, 15);
            lNPCTemplate.TabIndex = 1;
            lNPCTemplate.Text = "0";
            // 
            // label81
            // 
            label81.AutoSize = true;
            label81.Location = new System.Drawing.Point(7, 19);
            label81.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label81.Name = "label81";
            label81.Size = new System.Drawing.Size(56, 15);
            label81.TabIndex = 0;
            label81.Text = "Template";
            // 
            // btnSearchNPC
            // 
            btnSearchNPC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearchNPC.Enabled = false;
            btnSearchNPC.Location = new System.Drawing.Point(524, 9);
            btnSearchNPC.Margin = new System.Windows.Forms.Padding(4);
            btnSearchNPC.Name = "btnSearchNPC";
            btnSearchNPC.Size = new System.Drawing.Size(92, 26);
            btnSearchNPC.TabIndex = 10;
            btnSearchNPC.Text = "Search";
            btnSearchNPC.UseVisualStyleBackColor = true;
            btnSearchNPC.Click += BtnSearchNPC_Click;
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Location = new System.Drawing.Point(9, 15);
            label39.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label39.Name = "label39";
            label39.Size = new System.Drawing.Size(186, 15);
            label39.TabIndex = 9;
            label39.Text = "Search NPC ID, Name or Model ID";
            // 
            // dgvNPCs
            // 
            dgvNPCs.AllowUserToAddRows = false;
            dgvNPCs.AllowUserToDeleteRows = false;
            dgvNPCs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvNPCs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvNPCs.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvNPCs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNPCs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn17, Column18, Column17, Column16, Column21, Column34 });
            dgvNPCs.Location = new System.Drawing.Point(9, 47);
            dgvNPCs.Margin = new System.Windows.Forms.Padding(4);
            dgvNPCs.Name = "dgvNPCs";
            dgvNPCs.ReadOnly = true;
            dgvNPCs.RowHeadersVisible = false;
            dgvNPCs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvNPCs.Size = new System.Drawing.Size(607, 496);
            dgvNPCs.TabIndex = 7;
            dgvNPCs.SelectionChanged += DgvNpcs_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.HeaderText = "ID";
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.ReadOnly = true;
            dataGridViewTextBoxColumn14.Width = 43;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.HeaderText = "Name";
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.ReadOnly = true;
            dataGridViewTextBoxColumn17.Width = 64;
            // 
            // Column18
            // 
            Column18.HeaderText = "Level";
            Column18.Name = "Column18";
            Column18.ReadOnly = true;
            Column18.Width = 59;
            // 
            // Column17
            // 
            Column17.HeaderText = "Kind ID";
            Column17.Name = "Column17";
            Column17.ReadOnly = true;
            Column17.Width = 70;
            // 
            // Column16
            // 
            Column16.HeaderText = "Grade ID";
            Column16.Name = "Column16";
            Column16.ReadOnly = true;
            Column16.Width = 77;
            // 
            // Column21
            // 
            Column21.HeaderText = "Faction ID";
            Column21.Name = "Column21";
            Column21.ReadOnly = true;
            Column21.Width = 85;
            // 
            // Column34
            // 
            Column34.HeaderText = "Spawns";
            Column34.Name = "Column34";
            Column34.ReadOnly = true;
            Column34.Width = 72;
            // 
            // tpQuests
            // 
            tpQuests.Controls.Add(panel1);
            tpQuests.Controls.Add(splitContainer1);
            tpQuests.Location = new System.Drawing.Point(4, 14);
            tpQuests.Margin = new System.Windows.Forms.Padding(4);
            tpQuests.Name = "tpQuests";
            tpQuests.Padding = new System.Windows.Forms.Padding(4);
            tpQuests.Size = new System.Drawing.Size(1082, 546);
            tpQuests.TabIndex = 9;
            tpQuests.Text = "Quests";
            tpQuests.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(cbQuestSearch);
            panel1.Controls.Add(label89);
            panel1.Controls.Add(btnQuestsSearch);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(4, 4);
            panel1.Margin = new System.Windows.Forms.Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1074, 37);
            panel1.TabIndex = 14;
            // 
            // cbQuestSearch
            // 
            cbQuestSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbQuestSearch.FormattingEnabled = true;
            cbQuestSearch.Location = new System.Drawing.Point(151, 8);
            cbQuestSearch.Name = "cbQuestSearch";
            cbQuestSearch.Size = new System.Drawing.Size(818, 23);
            cbQuestSearch.TabIndex = 15;
            cbQuestSearch.SelectedIndexChanged += TQuestSearch_TextChanged;
            cbQuestSearch.TextChanged += TQuestSearch_TextChanged;
            cbQuestSearch.KeyDown += TQuestSearch_KeyDown;
            // 
            // label89
            // 
            label89.AutoSize = true;
            label89.Location = new System.Drawing.Point(6, 10);
            label89.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label89.Name = "label89";
            label89.Size = new System.Drawing.Size(139, 15);
            label89.TabIndex = 10;
            label89.Text = "Search Quest ID or Name";
            // 
            // btnQuestsSearch
            // 
            btnQuestsSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnQuestsSearch.Enabled = false;
            btnQuestsSearch.Location = new System.Drawing.Point(976, 5);
            btnQuestsSearch.Margin = new System.Windows.Forms.Padding(4);
            btnQuestsSearch.Name = "btnQuestsSearch";
            btnQuestsSearch.Size = new System.Drawing.Size(92, 26);
            btnQuestsSearch.TabIndex = 11;
            btnQuestsSearch.Text = "Search";
            btnQuestsSearch.UseVisualStyleBackColor = true;
            btnQuestsSearch.Click += BtnQuestsSearch_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer1.Location = new System.Drawing.Point(4, 41);
            splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox12);
            splitContainer1.Panel1.Controls.Add(dgvQuests);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lQuestAddGMCommand);
            splitContainer1.Panel2.Controls.Add(btnQuestFindRelatedOnMap);
            splitContainer1.Panel2.Controls.Add(cbQuestWorkflowHideEmpty);
            splitContainer1.Panel2.Controls.Add(tvQuestWorkflow);
            splitContainer1.Size = new System.Drawing.Size(1073, 511);
            splitContainer1.SplitterDistance = 330;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 13;
            // 
            // groupBox12
            // 
            groupBox12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox12.Controls.Add(rtQuestText);
            groupBox12.Location = new System.Drawing.Point(4, 216);
            groupBox12.Margin = new System.Windows.Forms.Padding(4);
            groupBox12.Name = "groupBox12";
            groupBox12.Padding = new System.Windows.Forms.Padding(4);
            groupBox12.Size = new System.Drawing.Size(323, 292);
            groupBox12.TabIndex = 9;
            groupBox12.TabStop = false;
            groupBox12.Text = "Quest Text";
            // 
            // rtQuestText
            // 
            rtQuestText.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            rtQuestText.Dock = System.Windows.Forms.DockStyle.Fill;
            rtQuestText.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            rtQuestText.Location = new System.Drawing.Point(4, 20);
            rtQuestText.Margin = new System.Windows.Forms.Padding(4);
            rtQuestText.Name = "rtQuestText";
            rtQuestText.Size = new System.Drawing.Size(315, 268);
            rtQuestText.TabIndex = 11;
            rtQuestText.Text = "";
            // 
            // dgvQuests
            // 
            dgvQuests.AllowUserToAddRows = false;
            dgvQuests.AllowUserToDeleteRows = false;
            dgvQuests.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvQuests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvQuests.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvQuests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvQuests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn20, Column35, Column19, Column20, Column36 });
            dgvQuests.Location = new System.Drawing.Point(4, 6);
            dgvQuests.Margin = new System.Windows.Forms.Padding(4);
            dgvQuests.Name = "dgvQuests";
            dgvQuests.ReadOnly = true;
            dgvQuests.RowHeadersVisible = false;
            dgvQuests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvQuests.Size = new System.Drawing.Size(323, 203);
            dgvQuests.TabIndex = 8;
            dgvQuests.SelectionChanged += DgvQuests_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.HeaderText = "ID";
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.ReadOnly = true;
            dataGridViewTextBoxColumn20.Width = 43;
            // 
            // Column35
            // 
            Column35.HeaderText = "Name";
            Column35.Name = "Column35";
            Column35.ReadOnly = true;
            Column35.Width = 64;
            // 
            // Column19
            // 
            Column19.HeaderText = "Level";
            Column19.Name = "Column19";
            Column19.ReadOnly = true;
            Column19.Width = 59;
            // 
            // Column20
            // 
            Column20.HeaderText = "ZoneId";
            Column20.Name = "Column20";
            Column20.ReadOnly = true;
            Column20.Width = 69;
            // 
            // Column36
            // 
            Column36.HeaderText = "Category";
            Column36.Name = "Column36";
            Column36.ReadOnly = true;
            Column36.Width = 80;
            // 
            // lQuestAddGMCommand
            // 
            lQuestAddGMCommand.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lQuestAddGMCommand.AutoSize = true;
            lQuestAddGMCommand.Location = new System.Drawing.Point(155, 484);
            lQuestAddGMCommand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lQuestAddGMCommand.Name = "lQuestAddGMCommand";
            lQuestAddGMCommand.Size = new System.Drawing.Size(41, 15);
            lQuestAddGMCommand.TabIndex = 28;
            lQuestAddGMCommand.Text = "/quest";
            // 
            // btnQuestFindRelatedOnMap
            // 
            btnQuestFindRelatedOnMap.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnQuestFindRelatedOnMap.ForeColor = System.Drawing.Color.Black;
            btnQuestFindRelatedOnMap.Location = new System.Drawing.Point(467, 479);
            btnQuestFindRelatedOnMap.Margin = new System.Windows.Forms.Padding(4);
            btnQuestFindRelatedOnMap.Name = "btnQuestFindRelatedOnMap";
            btnQuestFindRelatedOnMap.Size = new System.Drawing.Size(231, 25);
            btnQuestFindRelatedOnMap.TabIndex = 27;
            btnQuestFindRelatedOnMap.Text = "Show related map points";
            btnQuestFindRelatedOnMap.UseVisualStyleBackColor = true;
            btnQuestFindRelatedOnMap.Click += BtnQuestFindRelatedOnMap_Click;
            // 
            // cbQuestWorkflowHideEmpty
            // 
            cbQuestWorkflowHideEmpty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            cbQuestWorkflowHideEmpty.AutoSize = true;
            cbQuestWorkflowHideEmpty.Checked = true;
            cbQuestWorkflowHideEmpty.CheckState = System.Windows.Forms.CheckState.Checked;
            cbQuestWorkflowHideEmpty.Location = new System.Drawing.Point(4, 483);
            cbQuestWorkflowHideEmpty.Margin = new System.Windows.Forms.Padding(4);
            cbQuestWorkflowHideEmpty.Name = "cbQuestWorkflowHideEmpty";
            cbQuestWorkflowHideEmpty.Size = new System.Drawing.Size(124, 19);
            cbQuestWorkflowHideEmpty.TabIndex = 1;
            cbQuestWorkflowHideEmpty.Text = "Hide empty values";
            cbQuestWorkflowHideEmpty.UseVisualStyleBackColor = true;
            cbQuestWorkflowHideEmpty.CheckedChanged += CbQuestWorkflowHideEmpty_CheckedChanged;
            // 
            // tvQuestWorkflow
            // 
            tvQuestWorkflow.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvQuestWorkflow.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tvQuestWorkflow.ContextMenuStrip = tvPopup;
            tvQuestWorkflow.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tvQuestWorkflow.Location = new System.Drawing.Point(4, 6);
            tvQuestWorkflow.Margin = new System.Windows.Forms.Padding(4);
            tvQuestWorkflow.Name = "tvQuestWorkflow";
            tvQuestWorkflow.Size = new System.Drawing.Size(694, 465);
            tvQuestWorkflow.TabIndex = 0;
            tvQuestWorkflow.DoubleClick += TvQuestWorkflow_DoubleClick;
            // 
            // tpSchedules
            // 
            tpSchedules.Controls.Add(tcScheduleTypes);
            tpSchedules.Controls.Add(tvSchedule);
            tpSchedules.Location = new System.Drawing.Point(4, 14);
            tpSchedules.Name = "tpSchedules";
            tpSchedules.Padding = new System.Windows.Forms.Padding(3);
            tpSchedules.Size = new System.Drawing.Size(1082, 546);
            tpSchedules.TabIndex = 17;
            tpSchedules.Text = "Schedules";
            tpSchedules.UseVisualStyleBackColor = true;
            // 
            // tcScheduleTypes
            // 
            tcScheduleTypes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            tcScheduleTypes.Controls.Add(tpScheduleIRL);
            tcScheduleTypes.Controls.Add(tpScheduleGame);
            tcScheduleTypes.Controls.Add(tpTowerDefs);
            tcScheduleTypes.Controls.Add(tpAttendance);
            tcScheduleTypes.Location = new System.Drawing.Point(8, 6);
            tcScheduleTypes.Name = "tcScheduleTypes";
            tcScheduleTypes.SelectedIndex = 0;
            tcScheduleTypes.Size = new System.Drawing.Size(351, 545);
            tcScheduleTypes.TabIndex = 3;
            // 
            // tpScheduleIRL
            // 
            tpScheduleIRL.Controls.Add(lbSchedulesIRL);
            tpScheduleIRL.Location = new System.Drawing.Point(4, 24);
            tpScheduleIRL.Name = "tpScheduleIRL";
            tpScheduleIRL.Padding = new System.Windows.Forms.Padding(3);
            tpScheduleIRL.Size = new System.Drawing.Size(343, 517);
            tpScheduleIRL.TabIndex = 0;
            tpScheduleIRL.Text = "Seasonal";
            tpScheduleIRL.UseVisualStyleBackColor = true;
            // 
            // lbSchedulesIRL
            // 
            lbSchedulesIRL.Dock = System.Windows.Forms.DockStyle.Fill;
            lbSchedulesIRL.FormattingEnabled = true;
            lbSchedulesIRL.Location = new System.Drawing.Point(3, 3);
            lbSchedulesIRL.Name = "lbSchedulesIRL";
            lbSchedulesIRL.Size = new System.Drawing.Size(337, 511);
            lbSchedulesIRL.TabIndex = 0;
            lbSchedulesIRL.SelectedIndexChanged += LbSchedules_SelectedIndexChanged;
            // 
            // tpScheduleGame
            // 
            tpScheduleGame.Controls.Add(lbSchedulesGame);
            tpScheduleGame.Location = new System.Drawing.Point(4, 24);
            tpScheduleGame.Name = "tpScheduleGame";
            tpScheduleGame.Padding = new System.Windows.Forms.Padding(3);
            tpScheduleGame.Size = new System.Drawing.Size(343, 517);
            tpScheduleGame.TabIndex = 1;
            tpScheduleGame.Text = "Game";
            tpScheduleGame.UseVisualStyleBackColor = true;
            // 
            // lbSchedulesGame
            // 
            lbSchedulesGame.Dock = System.Windows.Forms.DockStyle.Fill;
            lbSchedulesGame.FormattingEnabled = true;
            lbSchedulesGame.Location = new System.Drawing.Point(3, 3);
            lbSchedulesGame.Name = "lbSchedulesGame";
            lbSchedulesGame.Size = new System.Drawing.Size(337, 511);
            lbSchedulesGame.TabIndex = 1;
            lbSchedulesGame.SelectedIndexChanged += LbSchedulesGame_SelectedIndexChanged;
            // 
            // tpTowerDefs
            // 
            tpTowerDefs.Controls.Add(lbTowerDefs);
            tpTowerDefs.Location = new System.Drawing.Point(4, 24);
            tpTowerDefs.Name = "tpTowerDefs";
            tpTowerDefs.Padding = new System.Windows.Forms.Padding(3);
            tpTowerDefs.Size = new System.Drawing.Size(343, 517);
            tpTowerDefs.TabIndex = 2;
            tpTowerDefs.Text = "Rifts";
            tpTowerDefs.UseVisualStyleBackColor = true;
            // 
            // lbTowerDefs
            // 
            lbTowerDefs.Dock = System.Windows.Forms.DockStyle.Fill;
            lbTowerDefs.FormattingEnabled = true;
            lbTowerDefs.Location = new System.Drawing.Point(3, 3);
            lbTowerDefs.Name = "lbTowerDefs";
            lbTowerDefs.Size = new System.Drawing.Size(337, 511);
            lbTowerDefs.TabIndex = 2;
            lbTowerDefs.SelectedIndexChanged += LbTowerDefs_SelectedIndexChanged;
            // 
            // tpAttendance
            // 
            tpAttendance.Controls.Add(cbAttendanceFilter);
            tpAttendance.Controls.Add(lbAttendance);
            tpAttendance.Location = new System.Drawing.Point(4, 24);
            tpAttendance.Name = "tpAttendance";
            tpAttendance.Padding = new System.Windows.Forms.Padding(3);
            tpAttendance.Size = new System.Drawing.Size(343, 517);
            tpAttendance.TabIndex = 3;
            tpAttendance.Text = "Attendance";
            tpAttendance.UseVisualStyleBackColor = true;
            // 
            // cbAttendanceFilter
            // 
            cbAttendanceFilter.Dock = System.Windows.Forms.DockStyle.Top;
            cbAttendanceFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbAttendanceFilter.FormattingEnabled = true;
            cbAttendanceFilter.Location = new System.Drawing.Point(3, 3);
            cbAttendanceFilter.Name = "cbAttendanceFilter";
            cbAttendanceFilter.Size = new System.Drawing.Size(337, 23);
            cbAttendanceFilter.TabIndex = 1;
            cbAttendanceFilter.SelectedIndexChanged += cbAttendanceFilter_SelectedIndexChanged;
            // 
            // lbAttendance
            // 
            lbAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lbAttendance.FormattingEnabled = true;
            lbAttendance.Location = new System.Drawing.Point(6, 34);
            lbAttendance.Name = "lbAttendance";
            lbAttendance.Size = new System.Drawing.Size(331, 484);
            lbAttendance.TabIndex = 0;
            lbAttendance.SelectedIndexChanged += lbAttendance_SelectedIndexChanged;
            // 
            // tvSchedule
            // 
            tvSchedule.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvSchedule.BackColor = System.Drawing.SystemColors.AppWorkspace;
            tvSchedule.ContextMenuStrip = tvPopup;
            tvSchedule.ImageIndex = 0;
            tvSchedule.ImageList = ilMiniIcons;
            tvSchedule.Location = new System.Drawing.Point(365, 32);
            tvSchedule.Name = "tvSchedule";
            tvSchedule.SelectedImageIndex = 0;
            tvSchedule.Size = new System.Drawing.Size(709, 515);
            tvSchedule.TabIndex = 2;
            tvSchedule.DoubleClick += TvSchedule_DoubleClick;
            // 
            // tpSkills
            // 
            tpSkills.Controls.Add(splitContainer3);
            tpSkills.Location = new System.Drawing.Point(4, 14);
            tpSkills.Margin = new System.Windows.Forms.Padding(4);
            tpSkills.Name = "tpSkills";
            tpSkills.Padding = new System.Windows.Forms.Padding(4);
            tpSkills.Size = new System.Drawing.Size(1082, 546);
            tpSkills.TabIndex = 3;
            tpSkills.Text = "Skills";
            tpSkills.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer3.Location = new System.Drawing.Point(4, 4);
            splitContainer3.Margin = new System.Windows.Forms.Padding(4);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(cbSkillSearch);
            splitContainer3.Panel1.Controls.Add(label9);
            splitContainer3.Panel1.Controls.Add(btnSkillSearch);
            splitContainer3.Panel1.Controls.Add(dgvSkills);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(tcSkillInfo);
            splitContainer3.Size = new System.Drawing.Size(1074, 538);
            splitContainer3.SplitterDistance = 470;
            splitContainer3.SplitterWidth = 5;
            splitContainer3.TabIndex = 10;
            // 
            // cbSkillSearch
            // 
            cbSkillSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cbSkillSearch.FormattingEnabled = true;
            cbSkillSearch.Location = new System.Drawing.Point(134, 6);
            cbSkillSearch.Name = "cbSkillSearch";
            cbSkillSearch.Size = new System.Drawing.Size(233, 23);
            cbSkillSearch.TabIndex = 23;
            cbSkillSearch.SelectedIndexChanged += TSkillSearch_TextChanged;
            cbSkillSearch.TextChanged += TSkillSearch_TextChanged;
            cbSkillSearch.KeyDown += TSkillSearch_KeyDown;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(4, 8);
            label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(124, 15);
            label9.TabIndex = 5;
            label9.Text = "Skill ID, Name or desc.";
            // 
            // btnSkillSearch
            // 
            btnSkillSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSkillSearch.Enabled = false;
            btnSkillSearch.Location = new System.Drawing.Point(374, 3);
            btnSkillSearch.Margin = new System.Windows.Forms.Padding(4);
            btnSkillSearch.Name = "btnSkillSearch";
            btnSkillSearch.Size = new System.Drawing.Size(92, 26);
            btnSkillSearch.TabIndex = 7;
            btnSkillSearch.Text = "Search";
            btnSkillSearch.UseVisualStyleBackColor = true;
            btnSkillSearch.Click += BtnSkillSearch_Click;
            // 
            // dgvSkills
            // 
            dgvSkills.AllowUserToAddRows = false;
            dgvSkills.AllowUserToDeleteRows = false;
            dgvSkills.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSkills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSkills.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvSkills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkills.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, Column10 });
            dgvSkills.Location = new System.Drawing.Point(0, 35);
            dgvSkills.Margin = new System.Windows.Forms.Padding(4);
            dgvSkills.Name = "dgvSkills";
            dgvSkills.ReadOnly = true;
            dgvSkills.RowHeadersVisible = false;
            dgvSkills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSkills.Size = new System.Drawing.Size(467, 497);
            dgvSkills.TabIndex = 6;
            dgvSkills.SelectionChanged += DgvSkills_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "ID";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 43;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.FillWeight = 200F;
            dataGridViewTextBoxColumn3.HeaderText = "Name";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 64;
            // 
            // Column10
            // 
            Column10.HeaderText = "Description";
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            Column10.Width = 92;
            // 
            // tcSkillInfo
            // 
            tcSkillInfo.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            tcSkillInfo.Controls.Add(tpSkillInfo);
            tcSkillInfo.Controls.Add(tpSkillItems);
            tcSkillInfo.Controls.Add(tpSkillExecution);
            tcSkillInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            tcSkillInfo.Location = new System.Drawing.Point(0, 0);
            tcSkillInfo.Margin = new System.Windows.Forms.Padding(4);
            tcSkillInfo.Multiline = true;
            tcSkillInfo.Name = "tcSkillInfo";
            tcSkillInfo.SelectedIndex = 0;
            tcSkillInfo.Size = new System.Drawing.Size(599, 538);
            tcSkillInfo.TabIndex = 9;
            // 
            // tpSkillInfo
            // 
            tpSkillInfo.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tpSkillInfo.Controls.Add(groupBox2);
            tpSkillInfo.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tpSkillInfo.Location = new System.Drawing.Point(4, 4);
            tpSkillInfo.Margin = new System.Windows.Forms.Padding(4);
            tpSkillInfo.Name = "tpSkillInfo";
            tpSkillInfo.Padding = new System.Windows.Forms.Padding(4);
            tpSkillInfo.Size = new System.Drawing.Size(591, 510);
            tpSkillInfo.TabIndex = 0;
            tpSkillInfo.Text = "Skill";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox2.Controls.Add(lSkillTags);
            groupBox2.Controls.Add(label123);
            groupBox2.Controls.Add(rtSkillDescription);
            groupBox2.Controls.Add(lSkillGCD);
            groupBox2.Controls.Add(label20);
            groupBox2.Controls.Add(lSkillCooldown);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(lSkillLabor);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(lSkillMana);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(lSkillCost);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(skillIcon);
            groupBox2.Controls.Add(lSkillName);
            groupBox2.Controls.Add(label16);
            groupBox2.Controls.Add(lSkillID);
            groupBox2.Controls.Add(label18);
            groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox2.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox2.Location = new System.Drawing.Point(4, 4);
            groupBox2.Margin = new System.Windows.Forms.Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new System.Windows.Forms.Padding(4);
            groupBox2.Size = new System.Drawing.Size(583, 502);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Skill Info";
            // 
            // lSkillTags
            // 
            lSkillTags.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lSkillTags.AutoSize = true;
            lSkillTags.Location = new System.Drawing.Point(7, 480);
            lSkillTags.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillTags.Name = "lSkillTags";
            lSkillTags.Size = new System.Drawing.Size(22, 15);
            lSkillTags.TabIndex = 23;
            lSkillTags.Text = "???";
            // 
            // label123
            // 
            label123.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label123.AutoSize = true;
            label123.Location = new System.Drawing.Point(7, 465);
            label123.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label123.Name = "label123";
            label123.Size = new System.Drawing.Size(31, 15);
            label123.TabIndex = 22;
            label123.Text = "Tags";
            // 
            // rtSkillDescription
            // 
            rtSkillDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtSkillDescription.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            rtSkillDescription.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            rtSkillDescription.Location = new System.Drawing.Point(10, 139);
            rtSkillDescription.Margin = new System.Windows.Forms.Padding(4);
            rtSkillDescription.Name = "rtSkillDescription";
            rtSkillDescription.Size = new System.Drawing.Size(565, 322);
            rtSkillDescription.TabIndex = 10;
            rtSkillDescription.Text = "";
            // 
            // lSkillGCD
            // 
            lSkillGCD.AutoSize = true;
            lSkillGCD.Location = new System.Drawing.Point(113, 120);
            lSkillGCD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillGCD.Name = "lSkillGCD";
            lSkillGCD.Size = new System.Drawing.Size(13, 15);
            lSkillGCD.TabIndex = 21;
            lSkillGCD.Text = "0";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new System.Drawing.Point(7, 120);
            label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new System.Drawing.Size(99, 15);
            label20.TabIndex = 20;
            label20.Text = "Global Cooldown";
            // 
            // lSkillCooldown
            // 
            lSkillCooldown.AutoSize = true;
            lSkillCooldown.Location = new System.Drawing.Point(113, 105);
            lSkillCooldown.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillCooldown.Name = "lSkillCooldown";
            lSkillCooldown.Size = new System.Drawing.Size(13, 15);
            lSkillCooldown.TabIndex = 19;
            lSkillCooldown.Text = "0";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new System.Drawing.Point(7, 105);
            label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new System.Drawing.Size(62, 15);
            label17.TabIndex = 18;
            label17.Text = "Cooldown";
            // 
            // lSkillLabor
            // 
            lSkillLabor.AutoSize = true;
            lSkillLabor.Location = new System.Drawing.Point(113, 90);
            lSkillLabor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillLabor.Name = "lSkillLabor";
            lSkillLabor.Size = new System.Drawing.Size(13, 15);
            lSkillLabor.TabIndex = 17;
            lSkillLabor.Text = "0";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(7, 90);
            label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(37, 15);
            label14.TabIndex = 16;
            label14.Text = "Labor";
            // 
            // lSkillMana
            // 
            lSkillMana.AutoSize = true;
            lSkillMana.Location = new System.Drawing.Point(113, 75);
            lSkillMana.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillMana.Name = "lSkillMana";
            lSkillMana.Size = new System.Drawing.Size(13, 15);
            lSkillMana.TabIndex = 15;
            lSkillMana.Text = "0";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new System.Drawing.Point(7, 75);
            label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(37, 15);
            label12.TabIndex = 14;
            label12.Text = "Mana";
            // 
            // lSkillCost
            // 
            lSkillCost.AutoSize = true;
            lSkillCost.Location = new System.Drawing.Point(113, 59);
            lSkillCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillCost.Name = "lSkillCost";
            lSkillCost.Size = new System.Drawing.Size(13, 15);
            lSkillCost.TabIndex = 13;
            lSkillCost.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new System.Drawing.Point(7, 59);
            label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(31, 15);
            label11.TabIndex = 12;
            label11.Text = "Cost";
            // 
            // skillIcon
            // 
            skillIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            skillIcon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            skillIcon.Location = new System.Drawing.Point(501, 59);
            skillIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            skillIcon.Name = "skillIcon";
            skillIcon.Size = new System.Drawing.Size(75, 74);
            skillIcon.TabIndex = 11;
            skillIcon.Text = "???";
            skillIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lSkillName
            // 
            lSkillName.AutoSize = true;
            lSkillName.Location = new System.Drawing.Point(68, 34);
            lSkillName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillName.Name = "lSkillName";
            lSkillName.Size = new System.Drawing.Size(50, 15);
            lSkillName.TabIndex = 3;
            lSkillName.Text = "<none>";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new System.Drawing.Point(7, 34);
            label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new System.Drawing.Size(39, 15);
            label16.TabIndex = 2;
            label16.Text = "Name";
            // 
            // lSkillID
            // 
            lSkillID.AutoSize = true;
            lSkillID.Location = new System.Drawing.Point(68, 19);
            lSkillID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSkillID.Name = "lSkillID";
            lSkillID.Size = new System.Drawing.Size(13, 15);
            lSkillID.TabIndex = 1;
            lSkillID.Text = "0";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new System.Drawing.Point(7, 19);
            label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new System.Drawing.Size(35, 15);
            label18.TabIndex = 0;
            label18.Text = "Index";
            // 
            // tpSkillItems
            // 
            tpSkillItems.Controls.Add(dgvSkillProducts);
            tpSkillItems.Controls.Add(dgvSkillReagents);
            tpSkillItems.Controls.Add(label13);
            tpSkillItems.Controls.Add(labelSkillReagents);
            tpSkillItems.Location = new System.Drawing.Point(4, 4);
            tpSkillItems.Margin = new System.Windows.Forms.Padding(4);
            tpSkillItems.Name = "tpSkillItems";
            tpSkillItems.Padding = new System.Windows.Forms.Padding(4);
            tpSkillItems.Size = new System.Drawing.Size(591, 510);
            tpSkillItems.TabIndex = 1;
            tpSkillItems.Text = "Items?";
            tpSkillItems.UseVisualStyleBackColor = true;
            // 
            // dgvSkillProducts
            // 
            dgvSkillProducts.AllowUserToAddRows = false;
            dgvSkillProducts.AllowUserToDeleteRows = false;
            dgvSkillProducts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSkillProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSkillProducts.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvSkillProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkillProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11 });
            dgvSkillProducts.Location = new System.Drawing.Point(9, 344);
            dgvSkillProducts.Margin = new System.Windows.Forms.Padding(4);
            dgvSkillProducts.Name = "dgvSkillProducts";
            dgvSkillProducts.ReadOnly = true;
            dgvSkillProducts.RowHeadersVisible = false;
            dgvSkillProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSkillProducts.Size = new System.Drawing.Size(573, 155);
            dgvSkillProducts.TabIndex = 8;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Item ID";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            dataGridViewTextBoxColumn9.Width = 70;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.FillWeight = 200F;
            dataGridViewTextBoxColumn10.HeaderText = "Name";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            dataGridViewTextBoxColumn10.Width = 64;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.HeaderText = "Amount";
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            dataGridViewTextBoxColumn11.Width = 76;
            // 
            // dgvSkillReagents
            // 
            dgvSkillReagents.AllowUserToAddRows = false;
            dgvSkillReagents.AllowUserToDeleteRows = false;
            dgvSkillReagents.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSkillReagents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSkillReagents.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvSkillReagents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkillReagents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvSkillReagents.Location = new System.Drawing.Point(10, 30);
            dgvSkillReagents.Margin = new System.Windows.Forms.Padding(4);
            dgvSkillReagents.Name = "dgvSkillReagents";
            dgvSkillReagents.ReadOnly = true;
            dgvSkillReagents.RowHeadersVisible = false;
            dgvSkillReagents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSkillReagents.Size = new System.Drawing.Size(573, 290);
            dgvSkillReagents.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Item ID";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Width = 70;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.FillWeight = 200F;
            dataGridViewTextBoxColumn7.HeaderText = "Name";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            dataGridViewTextBoxColumn7.Width = 64;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Amount";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.Width = 76;
            // 
            // label13
            // 
            label13.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Location = new System.Drawing.Point(7, 325);
            label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(119, 15);
            label13.TabIndex = 1;
            label13.Text = "Produced by this skill";
            // 
            // labelSkillReagents
            // 
            labelSkillReagents.AutoSize = true;
            labelSkillReagents.Location = new System.Drawing.Point(7, 8);
            labelSkillReagents.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelSkillReagents.Name = "labelSkillReagents";
            labelSkillReagents.Size = new System.Drawing.Size(166, 15);
            labelSkillReagents.TabIndex = 0;
            labelSkillReagents.Text = "Required items to use this skill";
            // 
            // tpSkillExecution
            // 
            tpSkillExecution.Controls.Add(label150);
            tpSkillExecution.Controls.Add(btnSkillTreeCollapse);
            tpSkillExecution.Controls.Add(btnCopySkillExecutionTree);
            tpSkillExecution.Controls.Add(gbSkillPlotEventInfo);
            tpSkillExecution.Controls.Add(tvSkill);
            tpSkillExecution.Location = new System.Drawing.Point(4, 4);
            tpSkillExecution.Margin = new System.Windows.Forms.Padding(4);
            tpSkillExecution.Name = "tpSkillExecution";
            tpSkillExecution.Padding = new System.Windows.Forms.Padding(4);
            tpSkillExecution.Size = new System.Drawing.Size(591, 510);
            tpSkillExecution.TabIndex = 2;
            tpSkillExecution.Text = "Execution";
            tpSkillExecution.UseVisualStyleBackColor = true;
            // 
            // label150
            // 
            label150.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            label150.AutoSize = true;
            label150.Location = new System.Drawing.Point(58, 335);
            label150.Name = "label150";
            label150.Size = new System.Drawing.Size(287, 15);
            label150.TabIndex = 4;
            label150.Text = "Dbl-Click event to follow, Right-click event for callers";
            // 
            // btnSkillTreeCollapse
            // 
            btnSkillTreeCollapse.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSkillTreeCollapse.Location = new System.Drawing.Point(7, 329);
            btnSkillTreeCollapse.Margin = new System.Windows.Forms.Padding(4);
            btnSkillTreeCollapse.Name = "btnSkillTreeCollapse";
            btnSkillTreeCollapse.Size = new System.Drawing.Size(44, 26);
            btnSkillTreeCollapse.TabIndex = 3;
            btnSkillTreeCollapse.Text = "[+]";
            btnSkillTreeCollapse.UseVisualStyleBackColor = true;
            btnSkillTreeCollapse.Click += BtnSkillTreeCollapse_Click;
            // 
            // btnCopySkillExecutionTree
            // 
            btnCopySkillExecutionTree.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnCopySkillExecutionTree.Location = new System.Drawing.Point(496, 329);
            btnCopySkillExecutionTree.Margin = new System.Windows.Forms.Padding(4);
            btnCopySkillExecutionTree.Name = "btnCopySkillExecutionTree";
            btnCopySkillExecutionTree.Size = new System.Drawing.Size(88, 26);
            btnCopySkillExecutionTree.TabIndex = 2;
            btnCopySkillExecutionTree.Text = "Copy Tree";
            btnCopySkillExecutionTree.UseVisualStyleBackColor = true;
            btnCopySkillExecutionTree.Click += BtnCopySkillExecutionTree_Click;
            // 
            // gbSkillPlotEventInfo
            // 
            gbSkillPlotEventInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            gbSkillPlotEventInfo.Controls.Add(lPlotEventTargetUpdate);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventSourceUpdate);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventAoE);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventTickets);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP9);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP8);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP7);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP6);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP5);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP4);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP3);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP2);
            gbSkillPlotEventInfo.Controls.Add(lPlotEventP1);
            gbSkillPlotEventInfo.Location = new System.Drawing.Point(7, 362);
            gbSkillPlotEventInfo.Margin = new System.Windows.Forms.Padding(4);
            gbSkillPlotEventInfo.Name = "gbSkillPlotEventInfo";
            gbSkillPlotEventInfo.Padding = new System.Windows.Forms.Padding(4);
            gbSkillPlotEventInfo.Size = new System.Drawing.Size(576, 136);
            gbSkillPlotEventInfo.TabIndex = 1;
            gbSkillPlotEventInfo.TabStop = false;
            gbSkillPlotEventInfo.Text = "Parameters";
            // 
            // lPlotEventTargetUpdate
            // 
            lPlotEventTargetUpdate.AutoSize = true;
            lPlotEventTargetUpdate.Location = new System.Drawing.Point(7, 34);
            lPlotEventTargetUpdate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventTargetUpdate.Name = "lPlotEventTargetUpdate";
            lPlotEventTargetUpdate.Size = new System.Drawing.Size(84, 15);
            lPlotEventTargetUpdate.TabIndex = 12;
            lPlotEventTargetUpdate.Text = "Target Update:";
            // 
            // lPlotEventSourceUpdate
            // 
            lPlotEventSourceUpdate.AutoSize = true;
            lPlotEventSourceUpdate.Location = new System.Drawing.Point(7, 19);
            lPlotEventSourceUpdate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventSourceUpdate.Name = "lPlotEventSourceUpdate";
            lPlotEventSourceUpdate.Size = new System.Drawing.Size(87, 15);
            lPlotEventSourceUpdate.TabIndex = 11;
            lPlotEventSourceUpdate.Text = "Source Update:";
            // 
            // lPlotEventAoE
            // 
            lPlotEventAoE.AutoSize = true;
            lPlotEventAoE.Location = new System.Drawing.Point(145, 112);
            lPlotEventAoE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventAoE.Name = "lPlotEventAoE";
            lPlotEventAoE.Size = new System.Drawing.Size(31, 15);
            lPlotEventAoE.TabIndex = 10;
            lPlotEventAoE.Text = "AoE:";
            // 
            // lPlotEventTickets
            // 
            lPlotEventTickets.AutoSize = true;
            lPlotEventTickets.Location = new System.Drawing.Point(7, 112);
            lPlotEventTickets.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventTickets.Name = "lPlotEventTickets";
            lPlotEventTickets.Size = new System.Drawing.Size(47, 15);
            lPlotEventTickets.TabIndex = 9;
            lPlotEventTickets.Text = "Tickets:";
            // 
            // lPlotEventP9
            // 
            lPlotEventP9.AutoSize = true;
            lPlotEventP9.Location = new System.Drawing.Point(272, 83);
            lPlotEventP9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP9.Name = "lPlotEventP9";
            lPlotEventP9.Size = new System.Drawing.Size(16, 15);
            lPlotEventP9.TabIndex = 8;
            lPlotEventP9.Text = "9:";
            // 
            // lPlotEventP8
            // 
            lPlotEventP8.AutoSize = true;
            lPlotEventP8.Location = new System.Drawing.Point(272, 68);
            lPlotEventP8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP8.Name = "lPlotEventP8";
            lPlotEventP8.Size = new System.Drawing.Size(16, 15);
            lPlotEventP8.TabIndex = 7;
            lPlotEventP8.Text = "8:";
            // 
            // lPlotEventP7
            // 
            lPlotEventP7.AutoSize = true;
            lPlotEventP7.Location = new System.Drawing.Point(272, 53);
            lPlotEventP7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP7.Name = "lPlotEventP7";
            lPlotEventP7.Size = new System.Drawing.Size(16, 15);
            lPlotEventP7.TabIndex = 6;
            lPlotEventP7.Text = "7:";
            // 
            // lPlotEventP6
            // 
            lPlotEventP6.AutoSize = true;
            lPlotEventP6.Location = new System.Drawing.Point(145, 83);
            lPlotEventP6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP6.Name = "lPlotEventP6";
            lPlotEventP6.Size = new System.Drawing.Size(16, 15);
            lPlotEventP6.TabIndex = 5;
            lPlotEventP6.Text = "6:";
            // 
            // lPlotEventP5
            // 
            lPlotEventP5.AutoSize = true;
            lPlotEventP5.Location = new System.Drawing.Point(145, 68);
            lPlotEventP5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP5.Name = "lPlotEventP5";
            lPlotEventP5.Size = new System.Drawing.Size(16, 15);
            lPlotEventP5.TabIndex = 4;
            lPlotEventP5.Text = "5:";
            // 
            // lPlotEventP4
            // 
            lPlotEventP4.AutoSize = true;
            lPlotEventP4.Location = new System.Drawing.Point(145, 53);
            lPlotEventP4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP4.Name = "lPlotEventP4";
            lPlotEventP4.Size = new System.Drawing.Size(16, 15);
            lPlotEventP4.TabIndex = 3;
            lPlotEventP4.Text = "4:";
            // 
            // lPlotEventP3
            // 
            lPlotEventP3.AutoSize = true;
            lPlotEventP3.Location = new System.Drawing.Point(7, 83);
            lPlotEventP3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP3.Name = "lPlotEventP3";
            lPlotEventP3.Size = new System.Drawing.Size(16, 15);
            lPlotEventP3.TabIndex = 2;
            lPlotEventP3.Text = "3:";
            // 
            // lPlotEventP2
            // 
            lPlotEventP2.AutoSize = true;
            lPlotEventP2.Location = new System.Drawing.Point(7, 68);
            lPlotEventP2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP2.Name = "lPlotEventP2";
            lPlotEventP2.Size = new System.Drawing.Size(16, 15);
            lPlotEventP2.TabIndex = 1;
            lPlotEventP2.Text = "2:";
            // 
            // lPlotEventP1
            // 
            lPlotEventP1.AutoSize = true;
            lPlotEventP1.Location = new System.Drawing.Point(7, 53);
            lPlotEventP1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lPlotEventP1.Name = "lPlotEventP1";
            lPlotEventP1.Size = new System.Drawing.Size(16, 15);
            lPlotEventP1.TabIndex = 0;
            lPlotEventP1.Text = "1:";
            // 
            // tvSkill
            // 
            tvSkill.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvSkill.BackColor = System.Drawing.SystemColors.AppWorkspace;
            tvSkill.ContextMenuStrip = cmPlotBookmarks;
            tvSkill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            tvSkill.ImageIndex = 0;
            tvSkill.ImageList = ilMiniIcons;
            tvSkill.ItemHeight = 24;
            tvSkill.Location = new System.Drawing.Point(7, 7);
            tvSkill.Margin = new System.Windows.Forms.Padding(4);
            tvSkill.Name = "tvSkill";
            treeNode2.Name = "SkillNode";
            treeNode2.Text = "Skill";
            tvSkill.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode2 });
            tvSkill.SelectedImageIndex = 0;
            tvSkill.Size = new System.Drawing.Size(575, 306);
            tvSkill.TabIndex = 0;
            tvSkill.AfterSelect += TvSkill_AfterSelect;
            tvSkill.DoubleClick += TvSkill_DoubleClick;
            // 
            // cmPlotBookmarks
            // 
            cmPlotBookmarks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsmiPlotBookmarkHeader, tssPlotBookmark1 });
            cmPlotBookmarks.Name = "cmPlotBookmarks";
            cmPlotBookmarks.Size = new System.Drawing.Size(101, 32);
            cmPlotBookmarks.Opening += cmPlotBookmarks_Opening;
            cmPlotBookmarks.ItemClicked += cmPlotBookmarks_ItemClicked;
            // 
            // tsmiPlotBookmarkHeader
            // 
            tsmiPlotBookmarkHeader.Name = "tsmiPlotBookmarkHeader";
            tsmiPlotBookmarkHeader.Size = new System.Drawing.Size(100, 22);
            tsmiPlotBookmarkHeader.Text = "Goto";
            // 
            // tssPlotBookmark1
            // 
            tssPlotBookmark1.Name = "tssPlotBookmark1";
            tssPlotBookmark1.Size = new System.Drawing.Size(97, 6);
            // 
            // tpSpheres
            // 
            tpSpheres.Controls.Add(TvSpheres);
            tpSpheres.Controls.Add(CbSearchSpheres);
            tpSpheres.Controls.Add(BtnSearchSpheres);
            tpSpheres.Controls.Add(label144);
            tpSpheres.Controls.Add(DgvSpheres);
            tpSpheres.Location = new System.Drawing.Point(4, 14);
            tpSpheres.Name = "tpSpheres";
            tpSpheres.Size = new System.Drawing.Size(1082, 546);
            tpSpheres.TabIndex = 18;
            tpSpheres.Text = "Spheres";
            tpSpheres.UseVisualStyleBackColor = true;
            // 
            // TvSpheres
            // 
            TvSpheres.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TvSpheres.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            TvSpheres.ContextMenuStrip = tvPopup;
            TvSpheres.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            TvSpheres.Location = new System.Drawing.Point(460, 51);
            TvSpheres.Margin = new System.Windows.Forms.Padding(4);
            TvSpheres.Name = "TvSpheres";
            TvSpheres.Size = new System.Drawing.Size(613, 496);
            TvSpheres.TabIndex = 18;
            TvSpheres.DoubleClick += TvSpheres_DoubleClick;
            // 
            // CbSearchSpheres
            // 
            CbSearchSpheres.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CbSearchSpheres.FormattingEnabled = true;
            CbSearchSpheres.Location = new System.Drawing.Point(209, 10);
            CbSearchSpheres.Name = "CbSearchSpheres";
            CbSearchSpheres.Size = new System.Drawing.Size(243, 23);
            CbSearchSpheres.TabIndex = 17;
            CbSearchSpheres.SelectedIndexChanged += CbSearchSpheres_TextChanged;
            CbSearchSpheres.TextChanged += CbSearchSpheres_TextChanged;
            CbSearchSpheres.KeyDown += CbSearchSpheres_KeyDown;
            // 
            // BtnSearchSpheres
            // 
            BtnSearchSpheres.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            BtnSearchSpheres.Enabled = false;
            BtnSearchSpheres.Location = new System.Drawing.Point(460, 8);
            BtnSearchSpheres.Margin = new System.Windows.Forms.Padding(4);
            BtnSearchSpheres.Name = "BtnSearchSpheres";
            BtnSearchSpheres.Size = new System.Drawing.Size(92, 26);
            BtnSearchSpheres.TabIndex = 16;
            BtnSearchSpheres.Text = "Search";
            BtnSearchSpheres.UseVisualStyleBackColor = true;
            BtnSearchSpheres.Click += BtnSearchSpheres_Click;
            // 
            // label144
            // 
            label144.AutoSize = true;
            label144.Location = new System.Drawing.Point(9, 14);
            label144.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label144.Name = "label144";
            label144.Size = new System.Drawing.Size(194, 15);
            label144.TabIndex = 15;
            label144.Text = "Search Sphere ID, Name or Detail ID";
            // 
            // DgvSpheres
            // 
            DgvSpheres.AllowUserToAddRows = false;
            DgvSpheres.AllowUserToDeleteRows = false;
            DgvSpheres.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            DgvSpheres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            DgvSpheres.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            DgvSpheres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSpheres.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn28, dataGridViewTextBoxColumn29, Column40, Column39, Column41 });
            DgvSpheres.Location = new System.Drawing.Point(9, 51);
            DgvSpheres.Margin = new System.Windows.Forms.Padding(4);
            DgvSpheres.Name = "DgvSpheres";
            DgvSpheres.ReadOnly = true;
            DgvSpheres.RowHeadersVisible = false;
            DgvSpheres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            DgvSpheres.Size = new System.Drawing.Size(443, 496);
            DgvSpheres.TabIndex = 9;
            DgvSpheres.SelectionChanged += DgvSpheres_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn28
            // 
            dataGridViewTextBoxColumn28.HeaderText = "ID";
            dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
            dataGridViewTextBoxColumn28.ReadOnly = true;
            dataGridViewTextBoxColumn28.Width = 43;
            // 
            // dataGridViewTextBoxColumn29
            // 
            dataGridViewTextBoxColumn29.HeaderText = "Name";
            dataGridViewTextBoxColumn29.Name = "dataGridViewTextBoxColumn29";
            dataGridViewTextBoxColumn29.ReadOnly = true;
            dataGridViewTextBoxColumn29.Width = 64;
            // 
            // Column40
            // 
            Column40.HeaderText = "Detail Type";
            Column40.Name = "Column40";
            Column40.ReadOnly = true;
            Column40.Width = 90;
            // 
            // Column39
            // 
            Column39.HeaderText = "Detail Id";
            Column39.Name = "Column39";
            Column39.ReadOnly = true;
            Column39.Width = 75;
            // 
            // Column41
            // 
            Column41.HeaderText = "Enter/Leave";
            Column41.Name = "Column41";
            Column41.ReadOnly = true;
            Column41.Width = 94;
            // 
            // tpTags
            // 
            tpTags.Controls.Add(label138);
            tpTags.Controls.Add(tvTagInfo);
            tpTags.Controls.Add(btnSearchTags);
            tpTags.Controls.Add(dgvTags);
            tpTags.Controls.Add(label137);
            tpTags.Controls.Add(tSearchTags);
            tpTags.Location = new System.Drawing.Point(4, 14);
            tpTags.Margin = new System.Windows.Forms.Padding(4);
            tpTags.Name = "tpTags";
            tpTags.Padding = new System.Windows.Forms.Padding(4);
            tpTags.Size = new System.Drawing.Size(1082, 546);
            tpTags.TabIndex = 15;
            tpTags.Text = "Tags";
            tpTags.UseVisualStyleBackColor = true;
            // 
            // label138
            // 
            label138.AutoSize = true;
            label138.Location = new System.Drawing.Point(492, 23);
            label138.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label138.Name = "label138";
            label138.Size = new System.Drawing.Size(46, 15);
            label138.TabIndex = 13;
            label138.Text = "Used in";
            // 
            // tvTagInfo
            // 
            tvTagInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvTagInfo.BackColor = System.Drawing.SystemColors.AppWorkspace;
            tvTagInfo.ContextMenuStrip = tvPopup;
            tvTagInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            tvTagInfo.ImageIndex = 0;
            tvTagInfo.ImageList = ilMiniIcons;
            tvTagInfo.ItemHeight = 24;
            tvTagInfo.Location = new System.Drawing.Point(461, 41);
            tvTagInfo.Margin = new System.Windows.Forms.Padding(4);
            tvTagInfo.Name = "tvTagInfo";
            tvTagInfo.SelectedImageIndex = 0;
            tvTagInfo.Size = new System.Drawing.Size(610, 506);
            tvTagInfo.TabIndex = 12;
            tvTagInfo.DoubleClick += TvTagInfo_DoubleClick;
            // 
            // btnSearchTags
            // 
            btnSearchTags.Enabled = false;
            btnSearchTags.Location = new System.Drawing.Point(362, 8);
            btnSearchTags.Margin = new System.Windows.Forms.Padding(4);
            btnSearchTags.Name = "btnSearchTags";
            btnSearchTags.Size = new System.Drawing.Size(92, 26);
            btnSearchTags.TabIndex = 11;
            btnSearchTags.Text = "Search";
            btnSearchTags.UseVisualStyleBackColor = true;
            btnSearchTags.Click += BtnSearchTags_Click;
            // 
            // dgvTags
            // 
            dgvTags.AllowUserToAddRows = false;
            dgvTags.AllowUserToDeleteRows = false;
            dgvTags.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            dgvTags.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTags.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvTags.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTags.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn22, dataGridViewTextBoxColumn23 });
            dgvTags.Location = new System.Drawing.Point(13, 41);
            dgvTags.Margin = new System.Windows.Forms.Padding(4);
            dgvTags.Name = "dgvTags";
            dgvTags.ReadOnly = true;
            dgvTags.RowHeadersVisible = false;
            dgvTags.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTags.Size = new System.Drawing.Size(441, 505);
            dgvTags.TabIndex = 10;
            dgvTags.SelectionChanged += DgvTags_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.FillWeight = 20F;
            dataGridViewTextBoxColumn22.HeaderText = "ID";
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            dataGridViewTextBoxColumn22.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn23
            // 
            dataGridViewTextBoxColumn23.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn23.HeaderText = "Name";
            dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            dataGridViewTextBoxColumn23.ReadOnly = true;
            // 
            // label137
            // 
            label137.AutoSize = true;
            label137.Location = new System.Drawing.Point(9, 14);
            label137.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label137.Name = "label137";
            label137.Size = new System.Drawing.Size(105, 15);
            label137.TabIndex = 9;
            label137.Text = "Search ID or Name";
            // 
            // tSearchTags
            // 
            tSearchTags.Location = new System.Drawing.Point(131, 10);
            tSearchTags.Margin = new System.Windows.Forms.Padding(4);
            tSearchTags.Name = "tSearchTags";
            tSearchTags.Size = new System.Drawing.Size(223, 23);
            tSearchTags.TabIndex = 8;
            tSearchTags.TextChanged += TSearchTags_TextChanged;
            tSearchTags.KeyDown += TSearchTags_KeyDown;
            // 
            // tpTrade
            // 
            tpTrade.Controls.Add(label154);
            tpTrade.Controls.Add(lbSpecialtyNpcs);
            tpTrade.Controls.Add(lTradeRate);
            tpTrade.Controls.Add(tbTradeRate);
            tpTrade.Controls.Add(label152);
            tpTrade.Controls.Add(lTradeMultiplier);
            tpTrade.Controls.Add(label142);
            tpTrade.Controls.Add(lTradeRoute);
            tpTrade.Controls.Add(label133);
            tpTrade.Controls.Add(label134);
            tpTrade.Controls.Add(lTradeRatio);
            tpTrade.Controls.Add(lTradeProfit);
            tpTrade.Controls.Add(label132);
            tpTrade.Controls.Add(label121);
            tpTrade.Controls.Add(lbTradeDestination);
            tpTrade.Controls.Add(lbTradeSource);
            tpTrade.Location = new System.Drawing.Point(4, 14);
            tpTrade.Margin = new System.Windows.Forms.Padding(4);
            tpTrade.Name = "tpTrade";
            tpTrade.Padding = new System.Windows.Forms.Padding(4);
            tpTrade.Size = new System.Drawing.Size(1082, 546);
            tpTrade.TabIndex = 14;
            tpTrade.Text = "Trades";
            tpTrade.UseVisualStyleBackColor = true;
            // 
            // lbSpecialtyNpcs
            // 
            lbSpecialtyNpcs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lbSpecialtyNpcs.FormattingEnabled = true;
            lbSpecialtyNpcs.Location = new System.Drawing.Point(513, 231);
            lbSpecialtyNpcs.Name = "lbSpecialtyNpcs";
            lbSpecialtyNpcs.Size = new System.Drawing.Size(297, 304);
            lbSpecialtyNpcs.TabIndex = 14;
            // 
            // lTradeRate
            // 
            lTradeRate.AutoSize = true;
            lTradeRate.Location = new System.Drawing.Point(817, 92);
            lTradeRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lTradeRate.Name = "lTradeRate";
            lTradeRate.Size = new System.Drawing.Size(38, 15);
            lTradeRate.TabIndex = 13;
            lTradeRate.Text = "130 %";
            // 
            // tbTradeRate
            // 
            tbTradeRate.Location = new System.Drawing.Point(512, 92);
            tbTradeRate.Maximum = 130;
            tbTradeRate.Minimum = 70;
            tbTradeRate.Name = "tbTradeRate";
            tbTradeRate.Size = new System.Drawing.Size(298, 45);
            tbTradeRate.TabIndex = 12;
            tbTradeRate.TickFrequency = 5;
            tbTradeRate.Value = 130;
            tbTradeRate.ValueChanged += tbTradeRate_ValueChanged;
            // 
            // label152
            // 
            label152.AutoSize = true;
            label152.Location = new System.Drawing.Point(513, 168);
            label152.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label152.Name = "label152";
            label152.Size = new System.Drawing.Size(109, 15);
            label152.TabIndex = 11;
            label152.Text = "Item refund price +";
            // 
            // lTradeMultiplier
            // 
            lTradeMultiplier.AutoSize = true;
            lTradeMultiplier.Location = new System.Drawing.Point(630, 168);
            lTradeMultiplier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lTradeMultiplier.Name = "lTradeMultiplier";
            lTradeMultiplier.Size = new System.Drawing.Size(13, 15);
            lTradeMultiplier.TabIndex = 10;
            lTradeMultiplier.Text = "0";
            // 
            // label142
            // 
            label142.AutoSize = true;
            label142.Location = new System.Drawing.Point(513, 140);
            label142.Name = "label142";
            label142.Size = new System.Drawing.Size(297, 15);
            label142.TabIndex = 9;
            label142.Text = "Note: This is only the raw rates for the sales by distance";
            // 
            // lTradeRoute
            // 
            lTradeRoute.AutoSize = true;
            lTradeRoute.Location = new System.Drawing.Point(513, 17);
            lTradeRoute.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lTradeRoute.Name = "lTradeRoute";
            lTradeRoute.Size = new System.Drawing.Size(12, 15);
            lTradeRoute.TabIndex = 8;
            lTradeRoute.Text = "-";
            // 
            // label133
            // 
            label133.AutoSize = true;
            label133.Location = new System.Drawing.Point(513, 64);
            label133.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label133.Name = "label133";
            label133.Size = new System.Drawing.Size(37, 15);
            label133.TabIndex = 7;
            label133.Text = "Ratio:";
            // 
            // label134
            // 
            label134.AutoSize = true;
            label134.Location = new System.Drawing.Point(513, 36);
            label134.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label134.Name = "label134";
            label134.Size = new System.Drawing.Size(39, 15);
            label134.TabIndex = 6;
            label134.Text = "Profit:";
            // 
            // lTradeRatio
            // 
            lTradeRatio.AutoSize = true;
            lTradeRatio.Location = new System.Drawing.Point(560, 64);
            lTradeRatio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lTradeRatio.Name = "lTradeRatio";
            lTradeRatio.Size = new System.Drawing.Size(13, 15);
            lTradeRatio.TabIndex = 5;
            lTradeRatio.Text = "0";
            // 
            // lTradeProfit
            // 
            lTradeProfit.AutoSize = true;
            lTradeProfit.Location = new System.Drawing.Point(560, 36);
            lTradeProfit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lTradeProfit.Name = "lTradeProfit";
            lTradeProfit.Size = new System.Drawing.Size(13, 15);
            lTradeProfit.TabIndex = 4;
            lTradeProfit.Text = "0";
            // 
            // label132
            // 
            label132.AutoSize = true;
            label132.Location = new System.Drawing.Point(258, 17);
            label132.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label132.Name = "label132";
            label132.Size = new System.Drawing.Size(67, 15);
            label132.TabIndex = 3;
            label132.Text = "Destination";
            // 
            // label121
            // 
            label121.AutoSize = true;
            label121.Location = new System.Drawing.Point(9, 17);
            label121.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label121.Name = "label121";
            label121.Size = new System.Drawing.Size(71, 15);
            label121.TabIndex = 2;
            label121.Text = "Source Pack";
            // 
            // lbTradeDestination
            // 
            lbTradeDestination.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lbTradeDestination.FormattingEnabled = true;
            lbTradeDestination.Location = new System.Drawing.Point(261, 36);
            lbTradeDestination.Margin = new System.Windows.Forms.Padding(4);
            lbTradeDestination.Name = "lbTradeDestination";
            lbTradeDestination.Size = new System.Drawing.Size(244, 499);
            lbTradeDestination.TabIndex = 1;
            lbTradeDestination.SelectedIndexChanged += LbTradeDestination_SelectedIndexChanged;
            // 
            // lbTradeSource
            // 
            lbTradeSource.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lbTradeSource.FormattingEnabled = true;
            lbTradeSource.Location = new System.Drawing.Point(9, 36);
            lbTradeSource.Margin = new System.Windows.Forms.Padding(4);
            lbTradeSource.Name = "lbTradeSource";
            lbTradeSource.Size = new System.Drawing.Size(244, 499);
            lbTradeSource.TabIndex = 0;
            lbTradeSource.SelectedIndexChanged += LbTradeSource_SelectedIndexChanged;
            // 
            // tpSlaves
            // 
            tpSlaves.Controls.Add(groupBox15);
            tpSlaves.Controls.Add(btnSearchSlave);
            tpSlaves.Controls.Add(label147);
            tpSlaves.Controls.Add(tSearchSlave);
            tpSlaves.Controls.Add(dgvSlaves);
            tpSlaves.Location = new System.Drawing.Point(4, 14);
            tpSlaves.Name = "tpSlaves";
            tpSlaves.Padding = new System.Windows.Forms.Padding(3);
            tpSlaves.Size = new System.Drawing.Size(1082, 546);
            tpSlaves.TabIndex = 16;
            tpSlaves.Text = "Vehicles";
            tpSlaves.UseVisualStyleBackColor = true;
            // 
            // groupBox15
            // 
            groupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBox15.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            groupBox15.Controls.Add(tvSlaveInfo);
            groupBox15.Controls.Add(lSlaveName);
            groupBox15.Controls.Add(label143);
            groupBox15.Controls.Add(lSlaveTemplate);
            groupBox15.Controls.Add(label146);
            groupBox15.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            groupBox15.Location = new System.Drawing.Point(688, 12);
            groupBox15.Margin = new System.Windows.Forms.Padding(4);
            groupBox15.Name = "groupBox15";
            groupBox15.Padding = new System.Windows.Forms.Padding(4);
            groupBox15.Size = new System.Drawing.Size(384, 528);
            groupBox15.TabIndex = 18;
            groupBox15.TabStop = false;
            groupBox15.Text = "Vehicle Info";
            // 
            // tvSlaveInfo
            // 
            tvSlaveInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvSlaveInfo.BackColor = System.Drawing.Color.FromArgb(70, 60, 40);
            tvSlaveInfo.ContextMenuStrip = tvPopup;
            tvSlaveInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            tvSlaveInfo.ForeColor = System.Drawing.Color.FromArgb(208, 192, 171);
            tvSlaveInfo.ImageIndex = 0;
            tvSlaveInfo.ImageList = ilMiniIcons;
            tvSlaveInfo.ItemHeight = 24;
            tvSlaveInfo.Location = new System.Drawing.Point(8, 54);
            tvSlaveInfo.Margin = new System.Windows.Forms.Padding(4);
            tvSlaveInfo.Name = "tvSlaveInfo";
            treeNode3.Name = "SkillNode";
            treeNode3.Text = "Slave";
            tvSlaveInfo.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode3 });
            tvSlaveInfo.SelectedImageIndex = 0;
            tvSlaveInfo.Size = new System.Drawing.Size(368, 466);
            tvSlaveInfo.TabIndex = 32;
            tvSlaveInfo.DoubleClick += TvSlaveInfo_DoubleClick;
            // 
            // lSlaveName
            // 
            lSlaveName.AutoSize = true;
            lSlaveName.Location = new System.Drawing.Point(69, 36);
            lSlaveName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSlaveName.Name = "lSlaveName";
            lSlaveName.Size = new System.Drawing.Size(22, 15);
            lSlaveName.TabIndex = 3;
            lSlaveName.Text = "???";
            // 
            // label143
            // 
            label143.AutoSize = true;
            label143.Location = new System.Drawing.Point(8, 36);
            label143.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label143.Name = "label143";
            label143.Size = new System.Drawing.Size(39, 15);
            label143.TabIndex = 2;
            label143.Text = "Name";
            // 
            // lSlaveTemplate
            // 
            lSlaveTemplate.AutoSize = true;
            lSlaveTemplate.Location = new System.Drawing.Point(69, 20);
            lSlaveTemplate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lSlaveTemplate.Name = "lSlaveTemplate";
            lSlaveTemplate.Size = new System.Drawing.Size(13, 15);
            lSlaveTemplate.TabIndex = 1;
            lSlaveTemplate.Text = "0";
            // 
            // label146
            // 
            label146.AutoSize = true;
            label146.Location = new System.Drawing.Point(8, 20);
            label146.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label146.Name = "label146";
            label146.Size = new System.Drawing.Size(56, 15);
            label146.TabIndex = 0;
            label146.Text = "Template";
            // 
            // btnSearchSlave
            // 
            btnSearchSlave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearchSlave.Enabled = false;
            btnSearchSlave.Location = new System.Drawing.Point(588, 10);
            btnSearchSlave.Margin = new System.Windows.Forms.Padding(4);
            btnSearchSlave.Name = "btnSearchSlave";
            btnSearchSlave.Size = new System.Drawing.Size(92, 26);
            btnSearchSlave.TabIndex = 17;
            btnSearchSlave.Text = "Search";
            btnSearchSlave.UseVisualStyleBackColor = true;
            btnSearchSlave.Click += BtnSearchSlave_Click;
            // 
            // label147
            // 
            label147.AutoSize = true;
            label147.Location = new System.Drawing.Point(11, 16);
            label147.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label147.Name = "label147";
            label147.Size = new System.Drawing.Size(189, 15);
            label147.TabIndex = 16;
            label147.Text = "Search Slave ID, Name or Model ID";
            // 
            // tSearchSlave
            // 
            tSearchSlave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tSearchSlave.Location = new System.Drawing.Point(219, 12);
            tSearchSlave.Margin = new System.Windows.Forms.Padding(4);
            tSearchSlave.Name = "tSearchSlave";
            tSearchSlave.Size = new System.Drawing.Size(361, 23);
            tSearchSlave.TabIndex = 15;
            tSearchSlave.TextChanged += TSearchSlave_TextChanged;
            tSearchSlave.KeyDown += TSearchSlave_KeyDown;
            // 
            // dgvSlaves
            // 
            dgvSlaves.AllowUserToAddRows = false;
            dgvSlaves.AllowUserToDeleteRows = false;
            dgvSlaves.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvSlaves.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSlaves.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvSlaves.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSlaves.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn25, dataGridViewTextBoxColumn26, dataGridViewTextBoxColumn27, Column37, Column5, Column38 });
            dgvSlaves.Location = new System.Drawing.Point(11, 48);
            dgvSlaves.Margin = new System.Windows.Forms.Padding(4);
            dgvSlaves.Name = "dgvSlaves";
            dgvSlaves.ReadOnly = true;
            dgvSlaves.RowHeadersVisible = false;
            dgvSlaves.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSlaves.Size = new System.Drawing.Size(669, 492);
            dgvSlaves.TabIndex = 14;
            dgvSlaves.SelectionChanged += DgvSlaves_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn25
            // 
            dataGridViewTextBoxColumn25.FillWeight = 10F;
            dataGridViewTextBoxColumn25.HeaderText = "ID";
            dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
            dataGridViewTextBoxColumn25.ReadOnly = true;
            dataGridViewTextBoxColumn25.Width = 43;
            // 
            // dataGridViewTextBoxColumn26
            // 
            dataGridViewTextBoxColumn26.HeaderText = "Name";
            dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
            dataGridViewTextBoxColumn26.ReadOnly = true;
            dataGridViewTextBoxColumn26.Width = 64;
            // 
            // dataGridViewTextBoxColumn27
            // 
            dataGridViewTextBoxColumn27.FillWeight = 10F;
            dataGridViewTextBoxColumn27.HeaderText = "Model";
            dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
            dataGridViewTextBoxColumn27.ReadOnly = true;
            dataGridViewTextBoxColumn27.Width = 66;
            // 
            // Column37
            // 
            Column37.HeaderText = "Level";
            Column37.Name = "Column37";
            Column37.ReadOnly = true;
            Column37.Width = 59;
            // 
            // Column5
            // 
            Column5.FillWeight = 10F;
            Column5.HeaderText = "Faction";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 71;
            // 
            // Column38
            // 
            Column38.FillWeight = 15F;
            Column38.HeaderText = "Model Details";
            Column38.Name = "Column38";
            Column38.ReadOnly = true;
            Column38.Width = 104;
            // 
            // tpVendors
            // 
            tpVendors.Controls.Add(groupBox16);
            tpVendors.Location = new System.Drawing.Point(4, 14);
            tpVendors.Name = "tpVendors";
            tpVendors.Size = new System.Drawing.Size(1082, 546);
            tpVendors.TabIndex = 21;
            tpVendors.Text = "Vendors";
            tpVendors.UseVisualStyleBackColor = true;
            // 
            // groupBox16
            // 
            groupBox16.Controls.Add(clbVendorTypes);
            groupBox16.Location = new System.Drawing.Point(8, 3);
            groupBox16.Name = "groupBox16";
            groupBox16.Size = new System.Drawing.Size(176, 145);
            groupBox16.TabIndex = 0;
            groupBox16.TabStop = false;
            groupBox16.Text = "Vendor Types";
            // 
            // clbVendorTypes
            // 
            clbVendorTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            clbVendorTypes.FormattingEnabled = true;
            clbVendorTypes.Location = new System.Drawing.Point(3, 19);
            clbVendorTypes.Name = "clbVendorTypes";
            clbVendorTypes.Size = new System.Drawing.Size(170, 123);
            clbVendorTypes.TabIndex = 0;
            // 
            // tpZones
            // 
            tpZones.Controls.Add(groupBox5);
            tpZones.Controls.Add(groupBox4);
            tpZones.Controls.Add(groupBox3);
            tpZones.Controls.Add(btnZonesShowAll);
            tpZones.Controls.Add(btnSearchZones);
            tpZones.Controls.Add(dgvZones);
            tpZones.Controls.Add(label10);
            tpZones.Controls.Add(tZonesSearch);
            tpZones.Location = new System.Drawing.Point(4, 14);
            tpZones.Margin = new System.Windows.Forms.Padding(4);
            tpZones.Name = "tpZones";
            tpZones.Padding = new System.Windows.Forms.Padding(4);
            tpZones.Size = new System.Drawing.Size(1082, 546);
            tpZones.TabIndex = 5;
            tpZones.Text = "Zones";
            tpZones.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox5.Controls.Add(label33);
            groupBox5.Controls.Add(lWorldGroupImageSizeAndPos);
            groupBox5.Controls.Add(lWorldGroupTargetID);
            groupBox5.Controls.Add(lWorldGroupName);
            groupBox5.Controls.Add(label43);
            groupBox5.Controls.Add(label35);
            groupBox5.Controls.Add(lWorldGroupImageMap);
            groupBox5.Controls.Add(label37);
            groupBox5.Controls.Add(label40);
            groupBox5.Controls.Add(lWorldGroupSizeAndPos);
            groupBox5.Location = new System.Drawing.Point(719, 415);
            groupBox5.Margin = new System.Windows.Forms.Padding(4);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new System.Windows.Forms.Padding(4);
            groupBox5.Size = new System.Drawing.Size(351, 118);
            groupBox5.TabIndex = 11;
            groupBox5.TabStop = false;
            groupBox5.Text = "World Group Info";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new System.Drawing.Point(7, 56);
            label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label33.Name = "label33";
            label33.Size = new System.Drawing.Size(40, 15);
            label33.TabIndex = 40;
            label33.Text = "Image";
            // 
            // lWorldGroupImageSizeAndPos
            // 
            lWorldGroupImageSizeAndPos.AutoSize = true;
            lWorldGroupImageSizeAndPos.Location = new System.Drawing.Point(107, 56);
            lWorldGroupImageSizeAndPos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lWorldGroupImageSizeAndPos.Name = "lWorldGroupImageSizeAndPos";
            lWorldGroupImageSizeAndPos.Size = new System.Drawing.Size(50, 15);
            lWorldGroupImageSizeAndPos.TabIndex = 41;
            lWorldGroupImageSizeAndPos.Text = "<none>";
            // 
            // lWorldGroupTargetID
            // 
            lWorldGroupTargetID.AutoSize = true;
            lWorldGroupTargetID.Location = new System.Drawing.Point(107, 95);
            lWorldGroupTargetID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lWorldGroupTargetID.Name = "lWorldGroupTargetID";
            lWorldGroupTargetID.Size = new System.Drawing.Size(13, 15);
            lWorldGroupTargetID.TabIndex = 35;
            lWorldGroupTargetID.Text = "0";
            // 
            // lWorldGroupName
            // 
            lWorldGroupName.AutoSize = true;
            lWorldGroupName.Location = new System.Drawing.Point(107, 19);
            lWorldGroupName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lWorldGroupName.Name = "lWorldGroupName";
            lWorldGroupName.Size = new System.Drawing.Size(50, 15);
            lWorldGroupName.TabIndex = 36;
            lWorldGroupName.Text = "<none>";
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Location = new System.Drawing.Point(7, 95);
            label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label43.Name = "label43";
            label43.Size = new System.Drawing.Size(54, 15);
            label43.TabIndex = 34;
            label43.Text = "Target ID";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new System.Drawing.Point(7, 19);
            label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label35.Name = "label35";
            label35.Size = new System.Drawing.Size(39, 15);
            label35.TabIndex = 34;
            label35.Text = "Name";
            // 
            // lWorldGroupImageMap
            // 
            lWorldGroupImageMap.AutoSize = true;
            lWorldGroupImageMap.Location = new System.Drawing.Point(107, 80);
            lWorldGroupImageMap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lWorldGroupImageMap.Name = "lWorldGroupImageMap";
            lWorldGroupImageMap.Size = new System.Drawing.Size(13, 15);
            lWorldGroupImageMap.TabIndex = 39;
            lWorldGroupImageMap.Text = "0";
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new System.Drawing.Point(7, 41);
            label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label37.Name = "label37";
            label37.Size = new System.Drawing.Size(86, 15);
            label37.TabIndex = 35;
            label37.Text = "Size && Position";
            // 
            // label40
            // 
            label40.AutoSize = true;
            label40.Location = new System.Drawing.Point(7, 80);
            label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label40.Name = "label40";
            label40.Size = new System.Drawing.Size(67, 15);
            label40.TabIndex = 38;
            label40.Text = "Image Map";
            // 
            // lWorldGroupSizeAndPos
            // 
            lWorldGroupSizeAndPos.AutoSize = true;
            lWorldGroupSizeAndPos.Location = new System.Drawing.Point(107, 41);
            lWorldGroupSizeAndPos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lWorldGroupSizeAndPos.Name = "lWorldGroupSizeAndPos";
            lWorldGroupSizeAndPos.Size = new System.Drawing.Size(50, 15);
            lWorldGroupSizeAndPos.TabIndex = 37;
            lWorldGroupSizeAndPos.Text = "<none>";
            // 
            // groupBox4
            // 
            groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox4.Controls.Add(btnFindDoodadsInZone);
            groupBox4.Controls.Add(labelZoneGroupRestrictions);
            groupBox4.Controls.Add(btnFindQuestsInZone);
            groupBox4.Controls.Add(btnFindNPCsInZone);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(lZoneGroupsSoundPackID);
            groupBox4.Controls.Add(lZoneGroupsDisplayName);
            groupBox4.Controls.Add(label31);
            groupBox4.Controls.Add(btnZoneGroupsFreshWaterFish);
            groupBox4.Controls.Add(btnZoneGroupsSaltWaterFish);
            groupBox4.Controls.Add(lZoneGroupsName);
            groupBox4.Controls.Add(lZoneGroupsBuffID);
            groupBox4.Controls.Add(label38);
            groupBox4.Controls.Add(label01);
            groupBox4.Controls.Add(label36);
            groupBox4.Controls.Add(lZoneGroupsSizePos);
            groupBox4.Controls.Add(lZoneGroupsPirateDesperado);
            groupBox4.Controls.Add(label24);
            groupBox4.Controls.Add(label34);
            groupBox4.Controls.Add(lZoneGroupsImageMap);
            groupBox4.Controls.Add(lZoneGroupsFactionChatID);
            groupBox4.Controls.Add(label22);
            groupBox4.Controls.Add(label32);
            groupBox4.Controls.Add(lZoneGroupsSoundID);
            groupBox4.Controls.Add(lZoneGroupsTargetID);
            groupBox4.Controls.Add(label30);
            groupBox4.Location = new System.Drawing.Point(718, 164);
            groupBox4.Margin = new System.Windows.Forms.Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new System.Windows.Forms.Padding(4);
            groupBox4.Size = new System.Drawing.Size(351, 245);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "Zone Groups Info";
            // 
            // btnFindDoodadsInZone
            // 
            btnFindDoodadsInZone.Enabled = false;
            btnFindDoodadsInZone.Location = new System.Drawing.Point(219, 205);
            btnFindDoodadsInZone.Margin = new System.Windows.Forms.Padding(4);
            btnFindDoodadsInZone.Name = "btnFindDoodadsInZone";
            btnFindDoodadsInZone.Size = new System.Drawing.Size(99, 26);
            btnFindDoodadsInZone.TabIndex = 37;
            btnFindDoodadsInZone.Text = "Find Doodads";
            btnFindDoodadsInZone.UseVisualStyleBackColor = true;
            btnFindDoodadsInZone.Click += BtnFindDoodadsInZone_Click;
            // 
            // labelZoneGroupRestrictions
            // 
            labelZoneGroupRestrictions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            labelZoneGroupRestrictions.Location = new System.Drawing.Point(196, 139);
            labelZoneGroupRestrictions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelZoneGroupRestrictions.Name = "labelZoneGroupRestrictions";
            labelZoneGroupRestrictions.Size = new System.Drawing.Size(145, 15);
            labelZoneGroupRestrictions.TabIndex = 36;
            labelZoneGroupRestrictions.Tag = "0";
            labelZoneGroupRestrictions.Text = "(Show Restrictions)";
            labelZoneGroupRestrictions.TextAlign = System.Drawing.ContentAlignment.TopRight;
            mainFormToolTip.SetToolTip(labelZoneGroupRestrictions, "Nothing to see here");
            labelZoneGroupRestrictions.Click += LabelZoneGroupRestrictions_Click;
            // 
            // btnFindQuestsInZone
            // 
            btnFindQuestsInZone.Enabled = false;
            btnFindQuestsInZone.Location = new System.Drawing.Point(113, 205);
            btnFindQuestsInZone.Margin = new System.Windows.Forms.Padding(4);
            btnFindQuestsInZone.Name = "btnFindQuestsInZone";
            btnFindQuestsInZone.Size = new System.Drawing.Size(99, 26);
            btnFindQuestsInZone.TabIndex = 35;
            btnFindQuestsInZone.Text = "Find Quests";
            btnFindQuestsInZone.UseVisualStyleBackColor = true;
            btnFindQuestsInZone.Click += BtnFindQuestsInZone_Click;
            // 
            // btnFindNPCsInZone
            // 
            btnFindNPCsInZone.Enabled = false;
            btnFindNPCsInZone.Location = new System.Drawing.Point(7, 205);
            btnFindNPCsInZone.Margin = new System.Windows.Forms.Padding(4);
            btnFindNPCsInZone.Name = "btnFindNPCsInZone";
            btnFindNPCsInZone.Size = new System.Drawing.Size(99, 26);
            btnFindNPCsInZone.TabIndex = 34;
            btnFindNPCsInZone.Text = "Find NPCs";
            btnFindNPCsInZone.UseVisualStyleBackColor = true;
            btnFindNPCsInZone.Click += BtnFindNpcsInZone_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new System.Drawing.Point(192, 97);
            label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(83, 15);
            label15.TabIndex = 32;
            label15.Text = "Sound Pack ID";
            // 
            // lZoneGroupsSoundPackID
            // 
            lZoneGroupsSoundPackID.AutoSize = true;
            lZoneGroupsSoundPackID.Location = new System.Drawing.Point(293, 97);
            lZoneGroupsSoundPackID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsSoundPackID.Name = "lZoneGroupsSoundPackID";
            lZoneGroupsSoundPackID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsSoundPackID.TabIndex = 33;
            lZoneGroupsSoundPackID.Text = "0";
            // 
            // lZoneGroupsDisplayName
            // 
            lZoneGroupsDisplayName.AutoSize = true;
            lZoneGroupsDisplayName.Location = new System.Drawing.Point(107, 19);
            lZoneGroupsDisplayName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsDisplayName.Name = "lZoneGroupsDisplayName";
            lZoneGroupsDisplayName.Size = new System.Drawing.Size(50, 15);
            lZoneGroupsDisplayName.TabIndex = 31;
            lZoneGroupsDisplayName.Text = "<none>";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new System.Drawing.Point(7, 19);
            label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label31.Name = "label31";
            label31.Size = new System.Drawing.Size(80, 15);
            label31.TabIndex = 30;
            label31.Text = "Display Name";
            // 
            // btnZoneGroupsFreshWaterFish
            // 
            btnZoneGroupsFreshWaterFish.Enabled = false;
            btnZoneGroupsFreshWaterFish.Location = new System.Drawing.Point(113, 172);
            btnZoneGroupsFreshWaterFish.Margin = new System.Windows.Forms.Padding(4);
            btnZoneGroupsFreshWaterFish.Name = "btnZoneGroupsFreshWaterFish";
            btnZoneGroupsFreshWaterFish.Size = new System.Drawing.Size(99, 26);
            btnZoneGroupsFreshWaterFish.TabIndex = 29;
            btnZoneGroupsFreshWaterFish.Text = "Freshwater Fish";
            btnZoneGroupsFreshWaterFish.UseVisualStyleBackColor = true;
            btnZoneGroupsFreshWaterFish.Click += BtnZoneGroupsFishLoot_Click;
            // 
            // btnZoneGroupsSaltWaterFish
            // 
            btnZoneGroupsSaltWaterFish.Enabled = false;
            btnZoneGroupsSaltWaterFish.Location = new System.Drawing.Point(7, 172);
            btnZoneGroupsSaltWaterFish.Margin = new System.Windows.Forms.Padding(4);
            btnZoneGroupsSaltWaterFish.Name = "btnZoneGroupsSaltWaterFish";
            btnZoneGroupsSaltWaterFish.Size = new System.Drawing.Size(99, 26);
            btnZoneGroupsSaltWaterFish.TabIndex = 28;
            btnZoneGroupsSaltWaterFish.Text = "Saltwater Fish";
            btnZoneGroupsSaltWaterFish.UseVisualStyleBackColor = true;
            btnZoneGroupsSaltWaterFish.Click += BtnZoneGroupsFishLoot_Click;
            // 
            // lZoneGroupsName
            // 
            lZoneGroupsName.AutoSize = true;
            lZoneGroupsName.Location = new System.Drawing.Point(107, 34);
            lZoneGroupsName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsName.Name = "lZoneGroupsName";
            lZoneGroupsName.Size = new System.Drawing.Size(50, 15);
            lZoneGroupsName.TabIndex = 15;
            lZoneGroupsName.Text = "<none>";
            // 
            // lZoneGroupsBuffID
            // 
            lZoneGroupsBuffID.AutoSize = true;
            lZoneGroupsBuffID.Location = new System.Drawing.Point(107, 154);
            lZoneGroupsBuffID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsBuffID.Name = "lZoneGroupsBuffID";
            lZoneGroupsBuffID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsBuffID.TabIndex = 27;
            lZoneGroupsBuffID.Text = "0";
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Location = new System.Drawing.Point(7, 34);
            label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label38.Name = "label38";
            label38.Size = new System.Drawing.Size(39, 15);
            label38.TabIndex = 14;
            label38.Text = "Name";
            // 
            // label01
            // 
            label01.AutoSize = true;
            label01.Location = new System.Drawing.Point(7, 56);
            label01.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label01.Name = "label01";
            label01.Size = new System.Drawing.Size(86, 15);
            label01.TabIndex = 14;
            label01.Text = "Size && Position";
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new System.Drawing.Point(7, 154);
            label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label36.Name = "label36";
            label36.Size = new System.Drawing.Size(43, 15);
            label36.TabIndex = 26;
            label36.Text = "Buff ID";
            // 
            // lZoneGroupsSizePos
            // 
            lZoneGroupsSizePos.AutoSize = true;
            lZoneGroupsSizePos.Location = new System.Drawing.Point(107, 56);
            lZoneGroupsSizePos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsSizePos.Name = "lZoneGroupsSizePos";
            lZoneGroupsSizePos.Size = new System.Drawing.Size(50, 15);
            lZoneGroupsSizePos.TabIndex = 15;
            lZoneGroupsSizePos.Text = "<none>";
            // 
            // lZoneGroupsPirateDesperado
            // 
            lZoneGroupsPirateDesperado.AutoSize = true;
            lZoneGroupsPirateDesperado.Location = new System.Drawing.Point(293, 112);
            lZoneGroupsPirateDesperado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsPirateDesperado.Name = "lZoneGroupsPirateDesperado";
            lZoneGroupsPirateDesperado.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsPirateDesperado.TabIndex = 25;
            lZoneGroupsPirateDesperado.Text = "0";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new System.Drawing.Point(7, 71);
            label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label24.Name = "label24";
            label24.Size = new System.Drawing.Size(67, 15);
            label24.TabIndex = 16;
            label24.Text = "Image Map";
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new System.Drawing.Point(192, 112);
            label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label34.Name = "label34";
            label34.Size = new System.Drawing.Size(95, 15);
            label34.TabIndex = 24;
            label34.Text = "Pirate desperado";
            // 
            // lZoneGroupsImageMap
            // 
            lZoneGroupsImageMap.AutoSize = true;
            lZoneGroupsImageMap.Location = new System.Drawing.Point(107, 71);
            lZoneGroupsImageMap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsImageMap.Name = "lZoneGroupsImageMap";
            lZoneGroupsImageMap.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsImageMap.TabIndex = 17;
            lZoneGroupsImageMap.Text = "0";
            // 
            // lZoneGroupsFactionChatID
            // 
            lZoneGroupsFactionChatID.AutoSize = true;
            lZoneGroupsFactionChatID.Location = new System.Drawing.Point(152, 139);
            lZoneGroupsFactionChatID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsFactionChatID.Name = "lZoneGroupsFactionChatID";
            lZoneGroupsFactionChatID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsFactionChatID.TabIndex = 23;
            lZoneGroupsFactionChatID.Text = "0";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new System.Drawing.Point(7, 97);
            label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new System.Drawing.Size(55, 15);
            label22.TabIndex = 18;
            label22.Text = "Sound ID";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new System.Drawing.Point(7, 139);
            label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label32.Name = "label32";
            label32.Size = new System.Drawing.Size(128, 15);
            label32.TabIndex = 22;
            label32.Text = "Faction Chat Region ID";
            // 
            // lZoneGroupsSoundID
            // 
            lZoneGroupsSoundID.AutoSize = true;
            lZoneGroupsSoundID.Location = new System.Drawing.Point(107, 97);
            lZoneGroupsSoundID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsSoundID.Name = "lZoneGroupsSoundID";
            lZoneGroupsSoundID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsSoundID.TabIndex = 19;
            lZoneGroupsSoundID.Text = "0";
            // 
            // lZoneGroupsTargetID
            // 
            lZoneGroupsTargetID.AutoSize = true;
            lZoneGroupsTargetID.Location = new System.Drawing.Point(107, 112);
            lZoneGroupsTargetID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupsTargetID.Name = "lZoneGroupsTargetID";
            lZoneGroupsTargetID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupsTargetID.TabIndex = 21;
            lZoneGroupsTargetID.Text = "0";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new System.Drawing.Point(7, 112);
            label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label30.Name = "label30";
            label30.Size = new System.Drawing.Size(54, 15);
            label30.TabIndex = 20;
            label30.Text = "Target ID";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBox3.BackColor = System.Drawing.Color.Transparent;
            groupBox3.Controls.Add(lZoneInstance);
            groupBox3.Controls.Add(btnFindTransferPathsInZone);
            groupBox3.Controls.Add(lZoneDisplayName);
            groupBox3.Controls.Add(label28);
            groupBox3.Controls.Add(label26);
            groupBox3.Controls.Add(lZoneFactionID);
            groupBox3.Controls.Add(label23);
            groupBox3.Controls.Add(lZoneGroupID);
            groupBox3.Controls.Add(label21);
            groupBox3.Controls.Add(lZoneKey);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(lZoneName);
            groupBox3.Controls.Add(label25);
            groupBox3.Controls.Add(lZoneID);
            groupBox3.Controls.Add(label27);
            groupBox3.ForeColor = System.Drawing.SystemColors.ControlText;
            groupBox3.Location = new System.Drawing.Point(718, 10);
            groupBox3.Margin = new System.Windows.Forms.Padding(4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new System.Windows.Forms.Padding(4);
            groupBox3.Size = new System.Drawing.Size(352, 146);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Zone Info";
            // 
            // lZoneInstance
            // 
            lZoneInstance.AutoSize = true;
            lZoneInstance.Location = new System.Drawing.Point(110, 89);
            lZoneInstance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneInstance.Name = "lZoneInstance";
            lZoneInstance.Size = new System.Drawing.Size(50, 15);
            lZoneInstance.TabIndex = 38;
            lZoneInstance.Text = "<none>";
            // 
            // btnFindTransferPathsInZone
            // 
            btnFindTransferPathsInZone.Location = new System.Drawing.Point(246, 113);
            btnFindTransferPathsInZone.Margin = new System.Windows.Forms.Padding(4);
            btnFindTransferPathsInZone.Name = "btnFindTransferPathsInZone";
            btnFindTransferPathsInZone.Size = new System.Drawing.Size(99, 26);
            btnFindTransferPathsInZone.TabIndex = 37;
            btnFindTransferPathsInZone.Text = "Show Paths";
            btnFindTransferPathsInZone.UseVisualStyleBackColor = true;
            btnFindTransferPathsInZone.Click += btnFindTransferPathsInZone_Click;
            // 
            // lZoneDisplayName
            // 
            lZoneDisplayName.AutoSize = true;
            lZoneDisplayName.Location = new System.Drawing.Point(107, 34);
            lZoneDisplayName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneDisplayName.Name = "lZoneDisplayName";
            lZoneDisplayName.Size = new System.Drawing.Size(50, 15);
            lZoneDisplayName.TabIndex = 15;
            lZoneDisplayName.Text = "<none>";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new System.Drawing.Point(7, 49);
            label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label28.Name = "label28";
            label28.Size = new System.Drawing.Size(39, 15);
            label28.TabIndex = 14;
            label28.Text = "Name";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new System.Drawing.Point(7, 89);
            label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label26.Name = "label26";
            label26.Size = new System.Drawing.Size(51, 15);
            label26.TabIndex = 10;
            label26.Text = "Instance";
            // 
            // lZoneFactionID
            // 
            lZoneFactionID.AutoSize = true;
            lZoneFactionID.Location = new System.Drawing.Point(107, 119);
            lZoneFactionID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneFactionID.Name = "lZoneFactionID";
            lZoneFactionID.Size = new System.Drawing.Size(13, 15);
            lZoneFactionID.TabIndex = 9;
            lZoneFactionID.Text = "0";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new System.Drawing.Point(7, 119);
            label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new System.Drawing.Size(60, 15);
            label23.TabIndex = 8;
            label23.Text = "Faction ID";
            // 
            // lZoneGroupID
            // 
            lZoneGroupID.AutoSize = true;
            lZoneGroupID.Location = new System.Drawing.Point(293, 74);
            lZoneGroupID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneGroupID.Name = "lZoneGroupID";
            lZoneGroupID.Size = new System.Drawing.Size(13, 15);
            lZoneGroupID.TabIndex = 7;
            lZoneGroupID.Text = "0";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new System.Drawing.Point(192, 74);
            label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new System.Drawing.Size(54, 15);
            label21.TabIndex = 6;
            label21.Text = "Group ID";
            // 
            // lZoneKey
            // 
            lZoneKey.AutoSize = true;
            lZoneKey.Location = new System.Drawing.Point(107, 74);
            lZoneKey.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneKey.Name = "lZoneKey";
            lZoneKey.Size = new System.Drawing.Size(13, 15);
            lZoneKey.TabIndex = 5;
            lZoneKey.Text = "0";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new System.Drawing.Point(7, 74);
            label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new System.Drawing.Size(56, 15);
            label19.TabIndex = 4;
            label19.Text = "Zone Key";
            // 
            // lZoneName
            // 
            lZoneName.AutoSize = true;
            lZoneName.Location = new System.Drawing.Point(107, 49);
            lZoneName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneName.Name = "lZoneName";
            lZoneName.Size = new System.Drawing.Size(50, 15);
            lZoneName.TabIndex = 3;
            lZoneName.Text = "<none>";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new System.Drawing.Point(7, 34);
            label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new System.Drawing.Size(80, 15);
            label25.TabIndex = 2;
            label25.Text = "Display Name";
            // 
            // lZoneID
            // 
            lZoneID.AutoSize = true;
            lZoneID.Location = new System.Drawing.Point(107, 19);
            lZoneID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lZoneID.Name = "lZoneID";
            lZoneID.Size = new System.Drawing.Size(13, 15);
            lZoneID.TabIndex = 1;
            lZoneID.Text = "0";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new System.Drawing.Point(7, 19);
            label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label27.Name = "label27";
            label27.Size = new System.Drawing.Size(35, 15);
            label27.TabIndex = 0;
            label27.Text = "Index";
            // 
            // btnZonesShowAll
            // 
            btnZonesShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnZonesShowAll.Location = new System.Drawing.Point(618, 13);
            btnZonesShowAll.Margin = new System.Windows.Forms.Padding(4);
            btnZonesShowAll.Name = "btnZonesShowAll";
            btnZonesShowAll.Size = new System.Drawing.Size(92, 26);
            btnZonesShowAll.TabIndex = 8;
            btnZonesShowAll.Text = "Show All";
            btnZonesShowAll.UseVisualStyleBackColor = true;
            btnZonesShowAll.Click += BtnZonesShowAll_Click;
            // 
            // btnSearchZones
            // 
            btnSearchZones.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearchZones.Enabled = false;
            btnSearchZones.Location = new System.Drawing.Point(519, 13);
            btnSearchZones.Margin = new System.Windows.Forms.Padding(4);
            btnSearchZones.Name = "btnSearchZones";
            btnSearchZones.Size = new System.Drawing.Size(92, 26);
            btnSearchZones.TabIndex = 7;
            btnSearchZones.Text = "Search";
            btnSearchZones.UseVisualStyleBackColor = true;
            btnSearchZones.Click += BtnZonesSearch_Click;
            // 
            // dgvZones
            // 
            dgvZones.AllowUserToAddRows = false;
            dgvZones.AllowUserToDeleteRows = false;
            dgvZones.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvZones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvZones.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvZones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvZones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13, Column15, Column11, Column13, Column14 });
            dgvZones.Location = new System.Drawing.Point(13, 44);
            dgvZones.Margin = new System.Windows.Forms.Padding(4);
            dgvZones.Name = "dgvZones";
            dgvZones.ReadOnly = true;
            dgvZones.RowHeadersVisible = false;
            dgvZones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvZones.Size = new System.Drawing.Size(698, 497);
            dgvZones.TabIndex = 6;
            dgvZones.SelectionChanged += DgvZones_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.FillWeight = 40F;
            dataGridViewTextBoxColumn12.HeaderText = "ID";
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.HeaderText = "Internal Name";
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            // 
            // Column15
            // 
            Column15.FillWeight = 60F;
            Column15.HeaderText = "Group ID";
            Column15.Name = "Column15";
            Column15.ReadOnly = true;
            // 
            // Column11
            // 
            Column11.FillWeight = 60F;
            Column11.HeaderText = "Zone Key";
            Column11.Name = "Column11";
            Column11.ReadOnly = true;
            // 
            // Column13
            // 
            Column13.HeaderText = "Display Text";
            Column13.Name = "Column13";
            Column13.ReadOnly = true;
            // 
            // Column14
            // 
            Column14.FillWeight = 60F;
            Column14.HeaderText = "Is Closed";
            Column14.Name = "Column14";
            Column14.ReadOnly = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(9, 16);
            label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(173, 15);
            label10.TabIndex = 5;
            label10.Text = "Search in Zone ID, Key or Name";
            // 
            // tZonesSearch
            // 
            tZonesSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tZonesSearch.Location = new System.Drawing.Point(204, 13);
            tZonesSearch.Margin = new System.Windows.Forms.Padding(4);
            tZonesSearch.Name = "tZonesSearch";
            tZonesSearch.Size = new System.Drawing.Size(307, 23);
            tZonesSearch.TabIndex = 4;
            tZonesSearch.TextChanged += TZonesSearch_TextChanged;
            tZonesSearch.KeyDown += TZonesSearch_KeyDown;
            // 
            // tpGameSettings
            // 
            tpGameSettings.Controls.Add(label151);
            tpGameSettings.Controls.Add(dgvContentConfig);
            tpGameSettings.Location = new System.Drawing.Point(4, 14);
            tpGameSettings.Name = "tpGameSettings";
            tpGameSettings.Padding = new System.Windows.Forms.Padding(3);
            tpGameSettings.Size = new System.Drawing.Size(1082, 546);
            tpGameSettings.TabIndex = 22;
            tpGameSettings.Text = "Game Settings";
            tpGameSettings.UseVisualStyleBackColor = true;
            tpGameSettings.Enter += tpGameSettings_Enter;
            // 
            // label151
            // 
            label151.AutoSize = true;
            label151.Location = new System.Drawing.Point(8, 3);
            label151.Name = "label151";
            label151.Size = new System.Drawing.Size(94, 15);
            label151.TabIndex = 8;
            label151.Text = "Content Configs";
            // 
            // dgvContentConfig
            // 
            dgvContentConfig.AllowUserToAddRows = false;
            dgvContentConfig.AllowUserToDeleteRows = false;
            dgvContentConfig.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvContentConfig.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvContentConfig.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvContentConfig.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContentConfig.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dgvCCId, dgvCCVal });
            dgvContentConfig.Location = new System.Drawing.Point(7, 22);
            dgvContentConfig.Margin = new System.Windows.Forms.Padding(4);
            dgvContentConfig.Name = "dgvContentConfig";
            dgvContentConfig.ReadOnly = true;
            dgvContentConfig.RowHeadersVisible = false;
            dgvContentConfig.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvContentConfig.Size = new System.Drawing.Size(1066, 517);
            dgvContentConfig.TabIndex = 7;
            // 
            // dgvCCId
            // 
            dgvCCId.FillWeight = 84.467F;
            dgvCCId.HeaderText = "ID";
            dgvCCId.MinimumWidth = 32;
            dgvCCId.Name = "dgvCCId";
            dgvCCId.ReadOnly = true;
            // 
            // dgvCCVal
            // 
            dgvCCVal.FillWeight = 113.042969F;
            dgvCCVal.HeaderText = "Value";
            dgvCCVal.Name = "dgvCCVal";
            dgvCCVal.ReadOnly = true;
            // 
            // openDBDlg
            // 
            openDBDlg.DefaultExt = "sqlite3";
            openDBDlg.FileName = "compact.sqlite3";
            openDBDlg.Filter = "SQLite3 files|*.sqlite3|All files|*.*";
            openDBDlg.Title = "Open Server DB File";
            // 
            // openGamePakFileDialog
            // 
            openGamePakFileDialog.Filter = "AA Game Pak|game_pak|All files|*.*";
            openGamePakFileDialog.RestoreDirectory = true;
            openGamePakFileDialog.Title = "Open game_pak";
            // 
            // mainFormToolTip
            // 
            mainFormToolTip.AutoPopDelay = 10000;
            mainFormToolTip.InitialDelay = 1000;
            mainFormToolTip.ReshowDelay = 100;
            mainFormToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Error;
            // 
            // ofdCustomPaths
            // 
            ofdCustomPaths.AddToRecent = false;
            ofdCustomPaths.DefaultExt = "xml";
            ofdCustomPaths.Filter = "XML Files|*.xml|All Files|*.*";
            ofdCustomPaths.Title = "Open custom path";
            // 
            // ofdJsonData
            // 
            ofdJsonData.AddToRecent = false;
            ofdJsonData.DefaultExt = "xml";
            ofdJsonData.Filter = "Json Files|*.json|All Files|*.*";
            ofdJsonData.Title = "Open custom json data";
            // 
            // ilIcons
            // 
            ilIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            ilIcons.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ilIcons.ImageStream");
            ilIcons.TransparentColor = System.Drawing.Color.Transparent;
            ilIcons.Images.SetKeyName(0, "blank24.png");
            ilIcons.Images.SetKeyName(1, "icon_question_yellow.png");
            ilIcons.Images.SetKeyName(2, "icon_exclamation_yellow.png");
            ilIcons.Images.SetKeyName(3, "icon_exclamation_green.png");
            ilIcons.Images.SetKeyName(4, "icon_exclamation_blue.png");
            // 
            // MM
            // 
            MM.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { MMFile, MMBack, MMForward, MMSelectedData, MMLocalizer, MMSplitter, MMCombat, MMGameObjects, MMVersion, MMSystems });
            MM.Location = new System.Drawing.Point(0, 0);
            MM.Name = "MM";
            MM.ShowItemToolTips = true;
            MM.Size = new System.Drawing.Size(1090, 24);
            MM.TabIndex = 4;
            MM.Text = "Menu";
            MM.Visible = false;
            // 
            // MMFile
            // 
            MMFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MMFileTables, toolStripMenuItem1, MMFileSettings, toolStripSeparator2, MMFileExit });
            MMFile.Name = "MMFile";
            MMFile.Size = new System.Drawing.Size(37, 20);
            MMFile.Text = "&File";
            // 
            // MMFileTables
            // 
            MMFileTables.Name = "MMFileTables";
            MMFileTables.Size = new System.Drawing.Size(175, 22);
            MMFileTables.Text = "Tables and Settings";
            MMFileTables.Click += MMFileTables_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new System.Drawing.Size(172, 6);
            // 
            // MMFileSettings
            // 
            MMFileSettings.Name = "MMFileSettings";
            MMFileSettings.Size = new System.Drawing.Size(175, 22);
            MMFileSettings.Text = "&Settings";
            MMFileSettings.Click += MMFileSettings_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(172, 6);
            // 
            // MMFileExit
            // 
            MMFileExit.Name = "MMFileExit";
            MMFileExit.Size = new System.Drawing.Size(175, 22);
            MMFileExit.Text = "E&xit";
            MMFileExit.Click += MMFileExit_Click;
            // 
            // MMBack
            // 
            MMBack.Name = "MMBack";
            MMBack.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Subtract;
            MMBack.Size = new System.Drawing.Size(35, 20);
            MMBack.Text = "<<";
            MMBack.ToolTipText = "Previous Tab";
            MMBack.Click += MMBack_Click;
            // 
            // MMForward
            // 
            MMForward.Name = "MMForward";
            MMForward.ShortcutKeyDisplayString = "";
            MMForward.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Subtract;
            MMForward.Size = new System.Drawing.Size(35, 20);
            MMForward.Text = ">>";
            MMForward.ToolTipText = "Forward Tab";
            MMForward.Click += MMForward_Click;
            // 
            // MMSelectedData
            // 
            MMSelectedData.Name = "MMSelectedData";
            MMSelectedData.Size = new System.Drawing.Size(90, 20);
            MMSelectedData.Text = "Selected &Data";
            MMSelectedData.Click += MMSelectedData_Click;
            // 
            // MMLocalizer
            // 
            MMLocalizer.Name = "MMLocalizer";
            MMLocalizer.ShortcutKeys = System.Windows.Forms.Keys.F8;
            MMLocalizer.Size = new System.Drawing.Size(65, 20);
            MMLocalizer.Text = "Localizer";
            MMLocalizer.ToolTipText = "Find localized texts (F8)";
            MMLocalizer.Click += MMLocalizer_Click;
            // 
            // MMSplitter
            // 
            MMSplitter.Name = "MMSplitter";
            MMSplitter.Size = new System.Drawing.Size(22, 20);
            MMSplitter.Text = "|";
            MMSplitter.Click += MMSplitter_Click;
            // 
            // MMCombat
            // 
            MMCombat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MMSystemBuffs, MMSystemSkills });
            MMCombat.Name = "MMCombat";
            MMCombat.Size = new System.Drawing.Size(62, 20);
            MMCombat.Text = "Combat";
            // 
            // MMSystemBuffs
            // 
            MMSystemBuffs.Name = "MMSystemBuffs";
            MMSystemBuffs.ShortcutKeys = System.Windows.Forms.Keys.F5;
            MMSystemBuffs.Size = new System.Drawing.Size(120, 22);
            MMSystemBuffs.Text = "Buffs";
            MMSystemBuffs.Click += MMSystemBuffs_Click;
            // 
            // MMSystemSkills
            // 
            MMSystemSkills.Name = "MMSystemSkills";
            MMSystemSkills.ShortcutKeys = System.Windows.Forms.Keys.F3;
            MMSystemSkills.Size = new System.Drawing.Size(120, 22);
            MMSystemSkills.Text = "Skills";
            MMSystemSkills.Click += MMSystemSkills_Click;
            // 
            // MMGameObjects
            // 
            MMGameObjects.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MMGameObjectsDoodads, MMGameObjectsNpcs, MMGameObjectsVehicles });
            MMGameObjects.Name = "MMGameObjects";
            MMGameObjects.Size = new System.Drawing.Size(93, 20);
            MMGameObjects.Text = "Game Objects";
            // 
            // MMGameObjectsDoodads
            // 
            MMGameObjectsDoodads.Name = "MMGameObjectsDoodads";
            MMGameObjectsDoodads.ShortcutKeys = System.Windows.Forms.Keys.F4;
            MMGameObjectsDoodads.Size = new System.Drawing.Size(140, 22);
            MMGameObjectsDoodads.Text = "Doodads";
            MMGameObjectsDoodads.Click += MMGameObjectsDoodads_Click;
            // 
            // MMGameObjectsNpcs
            // 
            MMGameObjectsNpcs.Name = "MMGameObjectsNpcs";
            MMGameObjectsNpcs.ShortcutKeys = System.Windows.Forms.Keys.F6;
            MMGameObjectsNpcs.Size = new System.Drawing.Size(140, 22);
            MMGameObjectsNpcs.Text = "NPCs";
            MMGameObjectsNpcs.Click += MMGameObjectsNpcs_Click;
            // 
            // MMGameObjectsVehicles
            // 
            MMGameObjectsVehicles.Name = "MMGameObjectsVehicles";
            MMGameObjectsVehicles.Size = new System.Drawing.Size(140, 22);
            MMGameObjectsVehicles.Text = "Vehicles";
            MMGameObjectsVehicles.Click += MMGameObjectsVehicles_Click;
            // 
            // MMVersion
            // 
            MMVersion.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            MMVersion.Name = "MMVersion";
            MMVersion.Size = new System.Drawing.Size(57, 20);
            MMVersion.Text = "Version";
            // 
            // MMSystems
            // 
            MMSystems.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MMAchievements, MMSystemFactions, MMSystemItems, MMSystemLoot, MMSystemMaps, MMSystemQuests, MMSystemSchedule, MMSystemSpheres, MMSystemTags, MMSystemTrades, MMSystemVendors, MMSystemZones, MMSystemConfigs });
            MMSystems.Name = "MMSystems";
            MMSystems.Size = new System.Drawing.Size(62, 20);
            MMSystems.Text = "Systems";
            // 
            // MMAchievements
            // 
            MMAchievements.Name = "MMAchievements";
            MMAchievements.Size = new System.Drawing.Size(149, 22);
            MMAchievements.Text = "Achievements";
            MMAchievements.Click += MMAchievements_Click;
            // 
            // MMSystemFactions
            // 
            MMSystemFactions.Name = "MMSystemFactions";
            MMSystemFactions.Size = new System.Drawing.Size(149, 22);
            MMSystemFactions.Text = "Factions";
            MMSystemFactions.Click += MMSystemFactions_Click;
            // 
            // MMSystemItems
            // 
            MMSystemItems.Name = "MMSystemItems";
            MMSystemItems.ShortcutKeys = System.Windows.Forms.Keys.F7;
            MMSystemItems.Size = new System.Drawing.Size(149, 22);
            MMSystemItems.Text = "Items";
            MMSystemItems.Click += MMSystemItems_Click;
            // 
            // MMSystemLoot
            // 
            MMSystemLoot.Name = "MMSystemLoot";
            MMSystemLoot.Size = new System.Drawing.Size(149, 22);
            MMSystemLoot.Text = "Loot";
            MMSystemLoot.Click += MMSystemLoot_Click;
            // 
            // MMSystemMaps
            // 
            MMSystemMaps.Name = "MMSystemMaps";
            MMSystemMaps.ShortcutKeys = System.Windows.Forms.Keys.F9;
            MMSystemMaps.Size = new System.Drawing.Size(149, 22);
            MMSystemMaps.Text = "Maps";
            MMSystemMaps.Click += MMSystemMaps_Click;
            // 
            // MMSystemQuests
            // 
            MMSystemQuests.Name = "MMSystemQuests";
            MMSystemQuests.ShortcutKeys = System.Windows.Forms.Keys.F2;
            MMSystemQuests.Size = new System.Drawing.Size(149, 22);
            MMSystemQuests.Text = "Quests";
            MMSystemQuests.Click += MMSystemQuests_Click;
            // 
            // MMSystemSchedule
            // 
            MMSystemSchedule.Name = "MMSystemSchedule";
            MMSystemSchedule.Size = new System.Drawing.Size(149, 22);
            MMSystemSchedule.Text = "Schedule";
            MMSystemSchedule.Click += MMSystemSchedule_Click;
            // 
            // MMSystemSpheres
            // 
            MMSystemSpheres.Name = "MMSystemSpheres";
            MMSystemSpheres.Size = new System.Drawing.Size(149, 22);
            MMSystemSpheres.Text = "Spheres";
            MMSystemSpheres.Click += MMSystemSpheres_Click;
            // 
            // MMSystemTags
            // 
            MMSystemTags.Name = "MMSystemTags";
            MMSystemTags.Size = new System.Drawing.Size(149, 22);
            MMSystemTags.Text = "Tags";
            MMSystemTags.Click += MMSystemTags_Click;
            // 
            // MMSystemTrades
            // 
            MMSystemTrades.Name = "MMSystemTrades";
            MMSystemTrades.Size = new System.Drawing.Size(149, 22);
            MMSystemTrades.Text = "Trades";
            MMSystemTrades.Click += MMSystemTrades_Click;
            // 
            // MMSystemVendors
            // 
            MMSystemVendors.Name = "MMSystemVendors";
            MMSystemVendors.Size = new System.Drawing.Size(149, 22);
            MMSystemVendors.Text = "Vendors";
            MMSystemVendors.Click += MMSystemVendors_Click;
            // 
            // MMSystemZones
            // 
            MMSystemZones.Name = "MMSystemZones";
            MMSystemZones.Size = new System.Drawing.Size(149, 22);
            MMSystemZones.Text = "Zones";
            MMSystemZones.Click += MMSystemZones_Click;
            // 
            // MMSystemConfigs
            // 
            MMSystemConfigs.Name = "MMSystemConfigs";
            MMSystemConfigs.Size = new System.Drawing.Size(149, 22);
            MMSystemConfigs.Text = "Game Configs";
            // 
            // TBMain
            // 
            TBMain.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F);
            TBMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            TBMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { TBFile, TBS1, TMBack, TBForward, TBS2, TBSelectedData, TBLocalizer, toolStripSeparator1, TBConfigs, TBMap, TBSplit, toolStripButton1, TBBuffs, TBDoodads, TBFactions, TBItems, TBLoot, TBNpc, TBQuests, TBSchedules, TBSkills, TBSpheres, TBTags, TBTrades, TBSlaves, TBVendors, TBZones });
            TBMain.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            TBMain.Location = new System.Drawing.Point(0, 0);
            TBMain.Name = "TBMain";
            TBMain.Size = new System.Drawing.Size(1090, 31);
            TBMain.TabIndex = 5;
            TBMain.Text = "Toolbar";
            // 
            // TBFile
            // 
            TBFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TBFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { TBFileTables, toolStripSeparator3, TBFileSettings, TBFileSwitchProfileMenu, toolStripSeparator4, TBFileExit });
            TBFile.Image = (System.Drawing.Image)resources.GetObject("TBFile.Image");
            TBFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBFile.Name = "TBFile";
            TBFile.Size = new System.Drawing.Size(42, 23);
            TBFile.Text = "File";
            // 
            // TBFileTables
            // 
            TBFileTables.Name = "TBFileTables";
            TBFileTables.Size = new System.Drawing.Size(159, 24);
            TBFileTables.Text = "Tables";
            TBFileTables.Click += TBFileTables_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(156, 6);
            // 
            // TBFileSettings
            // 
            TBFileSettings.Name = "TBFileSettings";
            TBFileSettings.Size = new System.Drawing.Size(159, 24);
            TBFileSettings.Text = "Settings";
            TBFileSettings.Click += TBFileSettings_Click;
            // 
            // TBFileSwitchProfileMenu
            // 
            TBFileSwitchProfileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { TBMenuFileSwitchSelect });
            TBFileSwitchProfileMenu.Name = "TBFileSwitchProfileMenu";
            TBFileSwitchProfileMenu.Size = new System.Drawing.Size(159, 24);
            TBFileSwitchProfileMenu.Text = "Switch profile";
            // 
            // TBMenuFileSwitchSelect
            // 
            TBMenuFileSwitchSelect.Name = "TBMenuFileSwitchSelect";
            TBMenuFileSwitchSelect.Size = new System.Drawing.Size(136, 24);
            TBMenuFileSwitchSelect.Text = "<profile>";
            TBMenuFileSwitchSelect.Click += TBMenuFileSwitchSelect_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new System.Drawing.Size(156, 6);
            // 
            // TBFileExit
            // 
            TBFileExit.Name = "TBFileExit";
            TBFileExit.Size = new System.Drawing.Size(159, 24);
            TBFileExit.Text = "Exit";
            TBFileExit.Click += TBFileExit_Click;
            // 
            // TBS1
            // 
            TBS1.Name = "TBS1";
            TBS1.Size = new System.Drawing.Size(6, 23);
            // 
            // TMBack
            // 
            TMBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TMBack.Image = (System.Drawing.Image)resources.GetObject("TMBack.Image");
            TMBack.ImageTransparentColor = System.Drawing.Color.Magenta;
            TMBack.Name = "TMBack";
            TMBack.Size = new System.Drawing.Size(33, 23);
            TMBack.Text = "<<";
            TMBack.ToolTipText = "Previous page";
            TMBack.Click += TMBack_Click;
            // 
            // TBForward
            // 
            TBForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TBForward.Image = (System.Drawing.Image)resources.GetObject("TBForward.Image");
            TBForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBForward.Name = "TBForward";
            TBForward.Size = new System.Drawing.Size(33, 23);
            TBForward.Text = ">>";
            TBForward.ToolTipText = "Next Page";
            TBForward.Click += TBForward_Click;
            // 
            // TBS2
            // 
            TBS2.Name = "TBS2";
            TBS2.Size = new System.Drawing.Size(6, 23);
            // 
            // TBSelectedData
            // 
            TBSelectedData.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TBSelectedData.Image = (System.Drawing.Image)resources.GetObject("TBSelectedData.Image");
            TBSelectedData.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSelectedData.Name = "TBSelectedData";
            TBSelectedData.Size = new System.Drawing.Size(96, 23);
            TBSelectedData.Text = "Selected Data";
            TBSelectedData.Click += TBSelectedData_Click;
            // 
            // TBLocalizer
            // 
            TBLocalizer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBLocalizer.Image = Properties.Resources.icon_map_globe;
            TBLocalizer.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBLocalizer.Name = "TBLocalizer";
            TBLocalizer.Size = new System.Drawing.Size(28, 28);
            TBLocalizer.Text = "Localizer";
            TBLocalizer.ToolTipText = "Localizer (F8)";
            TBLocalizer.Click += TBLocalizer_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(6, 23);
            // 
            // TBConfigs
            // 
            TBConfigs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBConfigs.Image = (System.Drawing.Image)resources.GetObject("TBConfigs.Image");
            TBConfigs.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBConfigs.Name = "TBConfigs";
            TBConfigs.Size = new System.Drawing.Size(28, 28);
            TBConfigs.Text = "Game Settings";
            TBConfigs.Click += TBConfigs_Click;
            // 
            // TBMap
            // 
            TBMap.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBMap.Image = (System.Drawing.Image)resources.GetObject("TBMap.Image");
            TBMap.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBMap.Name = "TBMap";
            TBMap.Size = new System.Drawing.Size(28, 28);
            TBMap.Text = "Map";
            TBMap.ToolTipText = "Map (F9)";
            TBMap.Click += TBMap_Click;
            // 
            // TBSplit
            // 
            TBSplit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TBSplit.Image = (System.Drawing.Image)resources.GetObject("TBSplit.Image");
            TBSplit.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSplit.Name = "TBSplit";
            TBSplit.Size = new System.Drawing.Size(23, 23);
            TBSplit.Text = "|";
            TBSplit.Click += TBSplit_Click;
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new System.Drawing.Size(28, 28);
            toolStripButton1.Text = "Achievements";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // TBBuffs
            // 
            TBBuffs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBBuffs.Image = (System.Drawing.Image)resources.GetObject("TBBuffs.Image");
            TBBuffs.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBBuffs.Name = "TBBuffs";
            TBBuffs.Size = new System.Drawing.Size(28, 28);
            TBBuffs.Text = "Buffs";
            TBBuffs.ToolTipText = "Buffs (F5)";
            TBBuffs.Click += TBBuffs_Click;
            // 
            // TBDoodads
            // 
            TBDoodads.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBDoodads.Image = (System.Drawing.Image)resources.GetObject("TBDoodads.Image");
            TBDoodads.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBDoodads.Name = "TBDoodads";
            TBDoodads.Size = new System.Drawing.Size(28, 28);
            TBDoodads.Text = "Doodads";
            TBDoodads.ToolTipText = "Doodads (F4)";
            TBDoodads.Click += TBDoodads_Click;
            // 
            // TBFactions
            // 
            TBFactions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBFactions.Image = (System.Drawing.Image)resources.GetObject("TBFactions.Image");
            TBFactions.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBFactions.Name = "TBFactions";
            TBFactions.Size = new System.Drawing.Size(28, 28);
            TBFactions.Text = "Factions";
            TBFactions.Click += TBFactions_Click;
            // 
            // TBItems
            // 
            TBItems.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBItems.Image = (System.Drawing.Image)resources.GetObject("TBItems.Image");
            TBItems.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBItems.Name = "TBItems";
            TBItems.Size = new System.Drawing.Size(28, 28);
            TBItems.Text = "Items";
            TBItems.ToolTipText = "Items (F7)";
            TBItems.Click += TBItems_Click;
            // 
            // TBLoot
            // 
            TBLoot.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBLoot.Image = (System.Drawing.Image)resources.GetObject("TBLoot.Image");
            TBLoot.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBLoot.Name = "TBLoot";
            TBLoot.Size = new System.Drawing.Size(28, 28);
            TBLoot.Text = "Loot";
            TBLoot.Click += TBLoot_Click;
            // 
            // TBNpc
            // 
            TBNpc.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBNpc.Image = (System.Drawing.Image)resources.GetObject("TBNpc.Image");
            TBNpc.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBNpc.Name = "TBNpc";
            TBNpc.Size = new System.Drawing.Size(28, 28);
            TBNpc.Text = "NPCs";
            TBNpc.ToolTipText = "NPCs (F6)";
            TBNpc.Click += TBNpc_Click;
            // 
            // TBQuests
            // 
            TBQuests.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBQuests.Image = (System.Drawing.Image)resources.GetObject("TBQuests.Image");
            TBQuests.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBQuests.Name = "TBQuests";
            TBQuests.Size = new System.Drawing.Size(28, 28);
            TBQuests.Text = "Quests";
            TBQuests.ToolTipText = "Quests (F2)";
            TBQuests.Click += TBQuests_Click;
            // 
            // TBSchedules
            // 
            TBSchedules.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBSchedules.Image = (System.Drawing.Image)resources.GetObject("TBSchedules.Image");
            TBSchedules.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSchedules.Name = "TBSchedules";
            TBSchedules.Size = new System.Drawing.Size(28, 28);
            TBSchedules.Text = "Schedules";
            TBSchedules.Click += TBSchedules_Click;
            // 
            // TBSkills
            // 
            TBSkills.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBSkills.Image = (System.Drawing.Image)resources.GetObject("TBSkills.Image");
            TBSkills.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSkills.Name = "TBSkills";
            TBSkills.Size = new System.Drawing.Size(28, 28);
            TBSkills.Text = "Skills";
            TBSkills.ToolTipText = "Skills (F3)";
            TBSkills.Click += TBSkills_Click;
            // 
            // TBSpheres
            // 
            TBSpheres.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBSpheres.Image = (System.Drawing.Image)resources.GetObject("TBSpheres.Image");
            TBSpheres.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSpheres.Name = "TBSpheres";
            TBSpheres.Size = new System.Drawing.Size(28, 28);
            TBSpheres.Text = "Spheres";
            TBSpheres.Click += TBSpheres_Click;
            // 
            // TBTags
            // 
            TBTags.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBTags.Image = (System.Drawing.Image)resources.GetObject("TBTags.Image");
            TBTags.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBTags.Name = "TBTags";
            TBTags.Size = new System.Drawing.Size(28, 28);
            TBTags.Text = "Tags";
            TBTags.Click += TBTags_Click;
            // 
            // TBTrades
            // 
            TBTrades.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBTrades.Image = (System.Drawing.Image)resources.GetObject("TBTrades.Image");
            TBTrades.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBTrades.Name = "TBTrades";
            TBTrades.Size = new System.Drawing.Size(28, 28);
            TBTrades.Text = "Trades";
            TBTrades.Click += TBTrades_Click;
            // 
            // TBSlaves
            // 
            TBSlaves.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBSlaves.Image = (System.Drawing.Image)resources.GetObject("TBSlaves.Image");
            TBSlaves.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBSlaves.Name = "TBSlaves";
            TBSlaves.Size = new System.Drawing.Size(28, 28);
            TBSlaves.Text = "Vehicles";
            TBSlaves.Click += TBSlaves_Click;
            // 
            // TBVendors
            // 
            TBVendors.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            TBVendors.Image = (System.Drawing.Image)resources.GetObject("TBVendors.Image");
            TBVendors.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBVendors.Name = "TBVendors";
            TBVendors.Size = new System.Drawing.Size(63, 23);
            TBVendors.Text = "Vendors";
            TBVendors.Visible = false;
            TBVendors.Click += TBVendors_Click;
            // 
            // TBZones
            // 
            TBZones.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            TBZones.Image = (System.Drawing.Image)resources.GetObject("TBZones.Image");
            TBZones.ImageTransparentColor = System.Drawing.Color.Magenta;
            TBZones.Name = "TBZones";
            TBZones.Size = new System.Drawing.Size(28, 28);
            TBZones.Text = "Zones";
            TBZones.Click += TBZones_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.DefaultExt = "xml";
            openFileDialog1.Filter = "XML Files|*.xml|All Files|*.*";
            openFileDialog1.Title = "Open custom path";
            // 
            // openFileDialog2
            // 
            openFileDialog2.DefaultExt = "xml";
            openFileDialog2.Filter = "XML Files|*.xml|All Files|*.*";
            openFileDialog2.Title = "Open custom path";
            // 
            // openFileDialog3
            // 
            openFileDialog3.DefaultExt = "xml";
            openFileDialog3.Filter = "XML Files|*.xml|All Files|*.*";
            openFileDialog3.Title = "Open custom path";
            // 
            // openFileDialog4
            // 
            openFileDialog4.DefaultExt = "xml";
            openFileDialog4.Filter = "XML Files|*.xml|All Files|*.*";
            openFileDialog4.Title = "Open custom path";
            // 
            // ofdLoadUnitMovementDialog
            // 
            ofdLoadUnitMovementDialog.AddToRecent = false;
            ofdLoadUnitMovementDialog.DefaultExt = "json";
            ofdLoadUnitMovementDialog.FileName = "unit_movement.json";
            ofdLoadUnitMovementDialog.Filter = "JSON Files|*.json|All Files|*.*";
            ofdLoadUnitMovementDialog.Title = "Open Unit Movement File";
            // 
            // openFolderDlg
            // 
            openFolderDlg.RootFolder = System.Environment.SpecialFolder.MyComputer;
            openFolderDlg.ShowNewFolderButton = false;
            // 
            // label154
            // 
            label154.AutoSize = true;
            label154.Location = new System.Drawing.Point(513, 213);
            label154.Name = "label154";
            label154.Size = new System.Drawing.Size(36, 15);
            label154.TabIndex = 15;
            label154.Text = "NPCs";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1090, 590);
            Controls.Add(TBMain);
            Controls.Add(tcViewer);
            Controls.Add(MM);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4);
            Name = "MainForm";
            Text = "AAEmu.DBViewer";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            tcViewer.ResumeLayout(false);
            tpSettings.ResumeLayout(false);
            tpSettings.PerformLayout();
            tpTables.ResumeLayout(false);
            tpTables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSimple).EndInit();
            tpCurrentRecord.ResumeLayout(false);
            tpCurrentRecord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCurrentData).EndInit();
            tpLocalizer.ResumeLayout(false);
            tpLocalizer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalized).EndInit();
            tpMap.ResumeLayout(false);
            groupBox20.ResumeLayout(false);
            groupBox20.PerformLayout();
            groupBox19.ResumeLayout(false);
            groupBox19.PerformLayout();
            groupBox18.ResumeLayout(false);
            groupBox17.ResumeLayout(false);
            tpV1.ResumeLayout(false);
            tpV1.PerformLayout();
            tpAchievements.ResumeLayout(false);
            tpAchievements.PerformLayout();
            tpBuffs.ResumeLayout(false);
            tpBuffs.PerformLayout();
            groupBox14.ResumeLayout(false);
            groupBox14.PerformLayout();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tvPopup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuffs).EndInit();
            tpDoodads.ResumeLayout(false);
            tpDoodads.PerformLayout();
            tcDoodads.ResumeLayout(false);
            tpDoodadInfo.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            tpDoodadFunctions.ResumeLayout(false);
            groupBox10.ResumeLayout(false);
            groupBox10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoodadFuncGroups).EndInit();
            tpDoodadTools.ResumeLayout(false);
            tpDoodadTools.PerformLayout();
            tpDoodadWorkflow.ResumeLayout(false);
            tpDoodadWorkflow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoodads).EndInit();
            tpFactions.ResumeLayout(false);
            tpFactions.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFactions).EndInit();
            tpItems.ResumeLayout(false);
            tpItems.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItem).EndInit();
            tpLoot.ResumeLayout(false);
            tpLoot.PerformLayout();
            groupBox11.ResumeLayout(false);
            groupBox11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoot).EndInit();
            tpNPCs.ResumeLayout(false);
            tpNPCs.PerformLayout();
            groupBox13.ResumeLayout(false);
            groupBox13.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNPCs).EndInit();
            tpQuests.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox12.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvQuests).EndInit();
            tpSchedules.ResumeLayout(false);
            tcScheduleTypes.ResumeLayout(false);
            tpScheduleIRL.ResumeLayout(false);
            tpScheduleGame.ResumeLayout(false);
            tpTowerDefs.ResumeLayout(false);
            tpAttendance.ResumeLayout(false);
            tpSkills.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel1.PerformLayout();
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSkills).EndInit();
            tcSkillInfo.ResumeLayout(false);
            tpSkillInfo.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tpSkillItems.ResumeLayout(false);
            tpSkillItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSkillProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSkillReagents).EndInit();
            tpSkillExecution.ResumeLayout(false);
            tpSkillExecution.PerformLayout();
            gbSkillPlotEventInfo.ResumeLayout(false);
            gbSkillPlotEventInfo.PerformLayout();
            cmPlotBookmarks.ResumeLayout(false);
            tpSpheres.ResumeLayout(false);
            tpSpheres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvSpheres).EndInit();
            tpTags.ResumeLayout(false);
            tpTags.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).EndInit();
            tpTrade.ResumeLayout(false);
            tpTrade.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbTradeRate).EndInit();
            tpSlaves.ResumeLayout(false);
            tpSlaves.PerformLayout();
            groupBox15.ResumeLayout(false);
            groupBox15.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSlaves).EndInit();
            tpVendors.ResumeLayout(false);
            groupBox16.ResumeLayout(false);
            tpZones.ResumeLayout(false);
            tpZones.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvZones).EndInit();
            tpGameSettings.ResumeLayout(false);
            tpGameSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContentConfig).EndInit();
            MM.ResumeLayout(false);
            MM.PerformLayout();
            TBMain.ResumeLayout(false);
            TBMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.ListBox lbTableNames;
        private System.Windows.Forms.TabControl tcViewer;
        private System.Windows.Forms.TabPage tpTables;
        private System.Windows.Forms.TabPage tpItems;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item_Name_EN_US;
        private System.Windows.Forms.Button btnItemSearch;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lItemCategory;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lItemName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lItemID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lItemLevel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.OpenFileDialog openDBDlg;
        private System.Windows.Forms.TabPage tpLoot;
        private System.Windows.Forms.Button btnFindItemInLoot;
        private System.Windows.Forms.DataGridView dgvLoot;
        private System.Windows.Forms.Button btnLootSearch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tLootSearch;
        private System.Windows.Forms.RichTextBox rtItemDesc;
        private System.Windows.Forms.Label itemIcon;
        private System.Windows.Forms.TabPage tpSkills;
        private System.Windows.Forms.Button btnSkillSearch;
        private System.Windows.Forms.DataGridView dgvSkills;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label skillIcon;
        private System.Windows.Forms.RichTextBox rtSkillDescription;
        private System.Windows.Forms.Label lSkillName;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lSkillID;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lSkillCost;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lSkillGCD;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lSkillCooldown;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lSkillLabor;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lSkillMana;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnFindItemSkill;
        private System.Windows.Forms.OpenFileDialog openGamePakFileDialog;
        private System.Windows.Forms.TabPage tpCurrentRecord;
        private System.Windows.Forms.Label labelCurrentDataInfo;
        private System.Windows.Forms.DataGridView dgvCurrentData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.TabControl tcSkillInfo;
        private System.Windows.Forms.TabPage tpSkillInfo;
        private System.Windows.Forms.TabPage tpSkillItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridView dgvSkillProducts;
        private System.Windows.Forms.DataGridView dgvSkillReagents;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label labelSkillReagents;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.TabPage tpZones;
        private System.Windows.Forms.Button btnSearchZones;
        private System.Windows.Forms.DataGridView dgvZones;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tZonesSearch;
        private System.Windows.Forms.Button btnZonesShowAll;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lZoneName;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label lZoneID;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column15;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column14;
        private System.Windows.Forms.Label lZoneKey;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lZoneGroupsSizePos;
        private System.Windows.Forms.Label label01;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label lZoneFactionID;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lZoneGroupID;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lZoneGroupsName;
        private System.Windows.Forms.Label lZoneGroupsBuffID;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label lZoneGroupsPirateDesperado;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label lZoneGroupsImageMap;
        private System.Windows.Forms.Label lZoneGroupsFactionChatID;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label lZoneGroupsSoundID;
        private System.Windows.Forms.Label lZoneGroupsTargetID;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Button btnZoneGroupsFreshWaterFish;
        private System.Windows.Forms.Button btnZoneGroupsSaltWaterFish;
        private System.Windows.Forms.Label lZoneDisplayName;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lZoneGroupsDisplayName;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lZoneGroupsSoundPackID;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label lWorldGroupImageSizeAndPos;
        private System.Windows.Forms.Label lWorldGroupTargetID;
        private System.Windows.Forms.Label lWorldGroupName;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lWorldGroupImageMap;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label lWorldGroupSizeAndPos;
        private System.Windows.Forms.TabPage tpNPCs;
        private System.Windows.Forms.Button btnSearchNPC;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.DataGridView dgvNPCs;
        private System.Windows.Forms.DataGridView dgvSimple;
        private System.Windows.Forms.Button btnSimpleSQL;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.TabPage tpFactions;
        private System.Windows.Forms.Button btnSearchFaction;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.TextBox tSearchFaction;
        private System.Windows.Forms.DataGridView dgvFactions;
        private System.Windows.Forms.Button btnFactionsAll;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label lFactionName;
        private System.Windows.Forms.Label lFactionID;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column30;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column24;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column29;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label lFactionOwnerName;
        private System.Windows.Forms.Label lFactionOwnerID;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label lFactionOwnerTypeID;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label LFactionPoliticalSystemID;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label lFactionGuardLink;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label lFactionAggroLink;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label lFactionDiplomacyLinkID;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.Label lFactionIsDiplomacyTarget;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.Label lFactionMotherID;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label lFactionHostileHaranya;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label lFactionHostileNuia;
        private System.Windows.Forms.Label label76;
        private System.Windows.Forms.Label lFactionHostilePirate;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TabPage tpDoodads;
        private System.Windows.Forms.Button btnSearchDoodads;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.DataGridView dgvDoodads;
        private System.Windows.Forms.TabControl tcDoodads;
        private System.Windows.Forms.TabPage tpDoodadInfo;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.Label lDoodadID;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label lDoodadOnceOneMan;
        private System.Windows.Forms.Label lDoodadName;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.TabPage tpDoodadFunctions;
        private System.Windows.Forms.Label lDoodadModel;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Label lDoodadMinTime;
        private System.Windows.Forms.Label label75;
        private System.Windows.Forms.Label lDoodadPercent;
        private System.Windows.Forms.Label label73;
        private System.Windows.Forms.Label lDoodadMgmtSpawn;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.Label lDoodadShowName;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.Label lDoodadOnceOneInteraction;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.Label lDoodadGroupID;
        private System.Windows.Forms.Label label88;
        private System.Windows.Forms.Label lDoodadMilestoneID;
        private System.Windows.Forms.Label label86;
        private System.Windows.Forms.Label lDoodadForceToDTopPriority;
        private System.Windows.Forms.Label label84;
        private System.Windows.Forms.Label lDoodadUseCreatorFaction;
        private System.Windows.Forms.Label label82;
        private System.Windows.Forms.Label lDoodadModelKindID;
        private System.Windows.Forms.Label label80;
        private System.Windows.Forms.Label lDoodadMaxTime;
        private System.Windows.Forms.Label label78;
        private System.Windows.Forms.Label lDoodadCollideVehicle;
        private System.Windows.Forms.Label label104;
        private System.Windows.Forms.Label lDoodadCollideShip;
        private System.Windows.Forms.Label label102;
        private System.Windows.Forms.Label lDoodadSimRadius;
        private System.Windows.Forms.Label label100;
        private System.Windows.Forms.Label lDoodadTargetDecalSize;
        private System.Windows.Forms.Label label98;
        private System.Windows.Forms.Label lDoodadUseTargetHighlight;
        private System.Windows.Forms.Label label96;
        private System.Windows.Forms.Label lDoodadUseTargetSilhouette;
        private System.Windows.Forms.Label label94;
        private System.Windows.Forms.Label lDoodadUseTargetDecal;
        private System.Windows.Forms.Label label92;
        private System.Windows.Forms.Label lDoodadShowMinimap;
        private System.Windows.Forms.Label label90;
        private System.Windows.Forms.Label lDoodadParentable;
        private System.Windows.Forms.Label label114;
        private System.Windows.Forms.Label lDoodadLoadModelFromWorld;
        private System.Windows.Forms.Label label112;
        private System.Windows.Forms.Label lDoodadForceUpAction;
        private System.Windows.Forms.Label label110;
        private System.Windows.Forms.Label lDoodadMarkModel;
        private System.Windows.Forms.Label label108;
        private System.Windows.Forms.Label lDoodadClimateID;
        private System.Windows.Forms.Label label106;
        private System.Windows.Forms.Label lDoodadGrowthTime;
        private System.Windows.Forms.Label label120;
        private System.Windows.Forms.Label lDoodadFactionID;
        private System.Windows.Forms.Label label118;
        private System.Windows.Forms.Label lDoodadChildable;
        private System.Windows.Forms.Label label116;
        private System.Windows.Forms.Label lDoodadRestrictZoneID;
        private System.Windows.Forms.Label label126;
        private System.Windows.Forms.Label lDoodadNoCollision;
        private System.Windows.Forms.Label label124;
        private System.Windows.Forms.Label lDoodadDespawnOnCollision;
        private System.Windows.Forms.Label label122;
        private System.Windows.Forms.Label lDoodadSaveIndun;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.Label lDoodadGroupName;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.Label label70;
        private System.Windows.Forms.Label lDoodadGroupRemovedByHouse;
        private System.Windows.Forms.Label label77;
        private System.Windows.Forms.Label lDoodadGroupGuardOnFieldTime;
        private System.Windows.Forms.Label label72;
        private System.Windows.Forms.Label lDoodadGroupIsExport;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.DataGridView dgvDoodadFuncGroups;
        private System.Windows.Forms.Label lDoodadFuncGroupID;
        private System.Windows.Forms.Label label79;
        private System.Windows.Forms.Label lDoodadFuncGroupName;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.Label lDoodadFuncGroupModel;
        private System.Windows.Forms.Label label99;
        private System.Windows.Forms.Label lDoodadFuncGroupComment;
        private System.Windows.Forms.Label label95;
        private System.Windows.Forms.Label lDoodadFuncGroupPhaseMsg;
        private System.Windows.Forms.Label label91;
        private System.Windows.Forms.Label lDoodadFuncGroupKindID;
        private System.Windows.Forms.Label label87;
        private System.Windows.Forms.Label lDoodadFuncGroupIsMsgToZone;
        private System.Windows.Forms.Label label111;
        private System.Windows.Forms.Label lDoodadFuncGroupSoundID;
        private System.Windows.Forms.Label label107;
        private System.Windows.Forms.Label lDoodadFuncGroupSoundTime;
        private System.Windows.Forms.Label label103;
        private System.Windows.Forms.Button btnFindNPCsInZone;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.Label LLootGroupPackID;
        private System.Windows.Forms.Label label101;
        private System.Windows.Forms.Label LLootPackGroupNumber;
        private System.Windows.Forms.Label label74;
        private System.Windows.Forms.Button btnFindQuestsInZone;
        private System.Windows.Forms.TabPage tpQuests;
        private System.Windows.Forms.Button btnQuestsSearch;
        private System.Windows.Forms.Label label89;
        private System.Windows.Forms.DataGridView dgvQuests;
        private System.Windows.Forms.Label lItemAddGMCommand;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.Label lNPCTemplate;
        private System.Windows.Forms.Label label81;
        private System.Windows.Forms.Label lGMNPCSpawn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column18;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column17;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column16;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column21;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column34;
        private System.Windows.Forms.ComboBox cbItemSearchItemArmorSlotTypeList;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label label83;
        private System.Windows.Forms.ComboBox cbItemSearchItemCategoryTypeList;
        private System.Windows.Forms.Label labelZoneGroupRestrictions;
        private System.Windows.Forms.ToolTip mainFormToolTip;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column35;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column19;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column20;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column36;
        private System.Windows.Forms.TabPage tpLocalizer;
        private System.Windows.Forms.DataGridView dgvLocalized;
        private System.Windows.Forms.TextBox tSearchLocalized;
        private System.Windows.Forms.Label label93;
        private System.Windows.Forms.TabPage tpV1;
        private System.Windows.Forms.TabPage tpBuffs;
        private System.Windows.Forms.GroupBox groupBox14;
        private System.Windows.Forms.Label lBuffId;
        private System.Windows.Forms.Label label113;
        private System.Windows.Forms.Button btnSearchBuffs;
        private System.Windows.Forms.Label label115;
        private System.Windows.Forms.DataGridView dgvBuffs;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column52;
        private System.Windows.Forms.FlowLayoutPanel flpBuff;
        private System.Windows.Forms.Label lBuffName;
        private System.Windows.Forms.Label label105;
        private System.Windows.Forms.Label buffIcon;
        private System.Windows.Forms.Label label97;
        private System.Windows.Forms.Label label109;
        private System.Windows.Forms.RichTextBox rtBuffDesc;
        private System.Windows.Forms.Label lBuffDuration;
        private System.Windows.Forms.Label label119;
        private System.Windows.Forms.Label lSpace;
        private System.Windows.Forms.Label lBuffTags;
        private System.Windows.Forms.Label label117;
        private System.Windows.Forms.Label lSkillTags;
        private System.Windows.Forms.Label label123;
        private System.Windows.Forms.Label lNPCTags;
        private System.Windows.Forms.Label label125;
        private System.Windows.Forms.Label lItemTags;
        private System.Windows.Forms.Label label127;
        private System.Windows.Forms.Button btnExportDataForVieweD;
        private System.Windows.Forms.Button btnShowNPCsOnMap;
        private System.Windows.Forms.Button btnFindTransferPathsInZone;
        private System.Windows.Forms.Button btnExportNPCSpawnData;
        private System.Windows.Forms.TabPage tpMap;
        private System.Windows.Forms.Button btnMap;
        private System.Windows.Forms.Button btnFindAllTransferPaths;
        private System.Windows.Forms.TabPage tpDoodadTools;
        private System.Windows.Forms.Button btnShowDoodadOnMap;
        private System.Windows.Forms.Button btnFindAllQuestSpheres;
        private System.Windows.Forms.Label label128;
        private System.Windows.Forms.Label label129;
        private System.Windows.Forms.Label label131;
        private System.Windows.Forms.Button btnFindAllHousing;
        private System.Windows.Forms.Button btnFindAllSubzone;
        private System.Windows.Forms.TextBox eQuestSignSphereSearch;
        private System.Windows.Forms.Label label130;
        private System.Windows.Forms.CheckBox cbQuestSignSphereSearchShowAll;
        private System.Windows.Forms.Button btnQuestFindRelatedOnMap;
        private System.Windows.Forms.Label lZoneInstance;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox tFilterTables;
        private System.Windows.Forms.Button btnLoadCustomPaths;
        private System.Windows.Forms.OpenFileDialog ofdCustomPaths;
        private System.Windows.Forms.Label lBuffAddGMCommand;
        private System.Windows.Forms.Button btnFindDoodadsInZone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column23;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column28;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column25;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column26;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column31;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column22;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column53;
        private System.Windows.Forms.Button btnLoadCustomAAEmuJson;
        private System.Windows.Forms.OpenFileDialog ofdJsonData;
        private System.Windows.Forms.Button btnShowEntityAreaShape;
        private System.Windows.Forms.TabPage tpSkillExecution;
        private System.Windows.Forms.TreeView tvSkill;
        private System.Windows.Forms.ImageList ilIcons;
        private System.Windows.Forms.ImageList ilMiniIcons;
        private System.Windows.Forms.GroupBox gbSkillPlotEventInfo;
        private System.Windows.Forms.Label lPlotEventP9;
        private System.Windows.Forms.Label lPlotEventP8;
        private System.Windows.Forms.Label lPlotEventP7;
        private System.Windows.Forms.Label lPlotEventP6;
        private System.Windows.Forms.Label lPlotEventP5;
        private System.Windows.Forms.Label lPlotEventP4;
        private System.Windows.Forms.Label lPlotEventP3;
        private System.Windows.Forms.Label lPlotEventP2;
        private System.Windows.Forms.Label lPlotEventP1;
        private System.Windows.Forms.Label lPlotEventTickets;
        private System.Windows.Forms.Label lPlotEventTargetUpdate;
        private System.Windows.Forms.Label lPlotEventSourceUpdate;
        private System.Windows.Forms.Label lPlotEventAoE;
        private System.Windows.Forms.TabPage tpTrade;
        private System.Windows.Forms.Label label132;
        private System.Windows.Forms.Label label121;
        private System.Windows.Forms.ListBox lbTradeDestination;
        private System.Windows.Forms.ListBox lbTradeSource;
        private System.Windows.Forms.Label lTradeRatio;
        private System.Windows.Forms.Label lTradeProfit;
        private System.Windows.Forms.Label label133;
        private System.Windows.Forms.Label label134;
        private System.Windows.Forms.Label lTradeRoute;
        private System.Windows.Forms.Button btnExportDoodadSpawnData;
        private System.Windows.Forms.Label lDoodadPhaseFuncsActualType;
        private System.Windows.Forms.Label lDoodadPhaseFuncsActualId;
        private System.Windows.Forms.Label label136;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column27;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column32;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column33;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column54;
        private System.Windows.Forms.ComboBox cbItemSearchRange;
        private System.Windows.Forms.Label label135;
        private System.Windows.Forms.TabPage tpDoodadWorkflow;
        private System.Windows.Forms.TreeView tvDoodadDetails;
        private System.Windows.Forms.CheckBox cbDoodadWorkflowHideEmpty;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TreeView tvQuestWorkflow;
        private System.Windows.Forms.CheckBox cbQuestWorkflowHideEmpty;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.RichTextBox rtQuestText;
        private System.Windows.Forms.TreeView tvBuffTriggers;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label85;
        private System.Windows.Forms.CheckBox cbBuffsHideEmpty;
        private System.Windows.Forms.TabPage tpTags;
        private System.Windows.Forms.Button btnSearchTags;
        private System.Windows.Forms.DataGridView dgvTags;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private System.Windows.Forms.Label label137;
        private System.Windows.Forms.TextBox tSearchTags;
        private System.Windows.Forms.TreeView tvTagInfo;
        private System.Windows.Forms.Label label138;
        private System.Windows.Forms.Label lItemImplId;
        private System.Windows.Forms.Label label140;
        private System.Windows.Forms.Label label139;
        private System.Windows.Forms.ComboBox cbItemSearchType;
        private System.Windows.Forms.Button btnCopySkillExecutionTree;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.Button btnSkillTreeCollapse;
        private System.Windows.Forms.Button btnShowNpcLoot;
        private System.Windows.Forms.Button btnFindLootNpc;
        private System.Windows.Forms.Label label141;
        private System.Windows.Forms.Button btnLoadAAEmuWater;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn LootGroupRate;
        private System.Windows.Forms.TabPage tpSlaves;
        private System.Windows.Forms.GroupBox groupBox15;
        private System.Windows.Forms.Label lSlaveTemplate;
        private System.Windows.Forms.Label label146;
        private System.Windows.Forms.Button btnSearchSlave;
        private System.Windows.Forms.Label label147;
        private System.Windows.Forms.TextBox tSearchSlave;
        private System.Windows.Forms.DataGridView dgvSlaves;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column37;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column38;
        private System.Windows.Forms.Label lSlaveName;
        private System.Windows.Forms.Label label143;
        private System.Windows.Forms.Label label142;
        private System.Windows.Forms.TreeView tvNPCInfo;
        private System.Windows.Forms.ComboBox cbItemSearch;
        private System.Windows.Forms.ComboBox cbSearchNPC;
        private System.Windows.Forms.ComboBox cbQuestSearch;
        private System.Windows.Forms.ComboBox cbSkillSearch;
        private System.Windows.Forms.ComboBox cbSearchDoodads;
        private System.Windows.Forms.ComboBox cbSearchBuffs;
        private System.Windows.Forms.ComboBox cbSimpleSQL;
        private System.Windows.Forms.TreeView tvSlaveInfo;
        private System.Windows.Forms.CheckBox cbNpcCollapseLoot;
        private System.Windows.Forms.TabPage tpSchedules;
        private System.Windows.Forms.ListBox lbSchedulesIRL;
        private System.Windows.Forms.TreeView tvSchedule;
        private System.Windows.Forms.TabControl tcScheduleTypes;
        private System.Windows.Forms.TabPage tpScheduleIRL;
        private System.Windows.Forms.TabPage tpScheduleGame;
        private System.Windows.Forms.ListBox lbSchedulesGame;
        private System.Windows.Forms.TabPage tpTowerDefs;
        private System.Windows.Forms.ListBox lbTowerDefs;
        private System.Windows.Forms.TabPage tpSpheres;
        private System.Windows.Forms.DataGridView DgvSpheres;
        private System.Windows.Forms.ComboBox CbSearchSpheres;
        private System.Windows.Forms.Button BtnSearchSpheres;
        private System.Windows.Forms.Label label144;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column40;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column39;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column41;
        private System.Windows.Forms.TreeView TvSpheres;
        private System.Windows.Forms.MenuStrip MM;
        private System.Windows.Forms.ToolStripMenuItem MMFile;
        private System.Windows.Forms.ToolStripMenuItem MMFileExit;
        private System.Windows.Forms.ToolStripMenuItem MMFileTables;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MMSelectedData;
        private System.Windows.Forms.ToolStripMenuItem MMLocalizer;
        private System.Windows.Forms.ToolStripMenuItem MMGameObjects;
        private System.Windows.Forms.ToolStripMenuItem MMGameObjectsNpcs;
        private System.Windows.Forms.ToolStripMenuItem MMGameObjectsVehicles;
        private System.Windows.Forms.ToolStripMenuItem MMSystems;
        private System.Windows.Forms.ToolStripMenuItem MMSystemItems;
        private System.Windows.Forms.ToolStripMenuItem MMSystemMaps;
        private System.Windows.Forms.ToolStripMenuItem MMSystemLoot;
        private System.Windows.Forms.ToolStripMenuItem MMSystemSchedule;
        private System.Windows.Forms.ToolStripMenuItem MMSystemTags;
        private System.Windows.Forms.ToolStripMenuItem MMSystemTrades;
        private System.Windows.Forms.ToolStripMenuItem MMSystemZones;
        private System.Windows.Forms.ToolStripMenuItem MMSplitter;
        private System.Windows.Forms.ToolStripMenuItem MMVersion;
        private System.Windows.Forms.ToolStripMenuItem MMSystemFactions;
        private System.Windows.Forms.ToolStripMenuItem MMCombat;
        private System.Windows.Forms.ToolStripMenuItem MMSystemBuffs;
        private System.Windows.Forms.ToolStripMenuItem MMSystemSkills;
        private System.Windows.Forms.ToolStripMenuItem MMSystemQuests;
        private System.Windows.Forms.ToolStripMenuItem MMGameObjectsDoodads;
        private System.Windows.Forms.ToolStripMenuItem MMBack;
        private System.Windows.Forms.ToolStripMenuItem MMForward;
        private System.Windows.Forms.ToolStripMenuItem MMSystemSpheres;
        private System.Windows.Forms.ToolStrip TBMain;
        private System.Windows.Forms.ToolStripDropDownButton TBFile;
        private System.Windows.Forms.ToolStripMenuItem TBFileExit;
        private System.Windows.Forms.ToolStripSeparator TBS1;
        private System.Windows.Forms.ToolStripButton TMBack;
        private System.Windows.Forms.ToolStripButton TBForward;
        private System.Windows.Forms.ToolStripSeparator TBS2;
        private System.Windows.Forms.ToolStripButton TBSelectedData;
        private System.Windows.Forms.ToolStripButton TBLocalizer;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton TBMap;
        private System.Windows.Forms.ToolStripButton TBSplit;
        private System.Windows.Forms.ToolStripButton TBBuffs;
        private System.Windows.Forms.ToolStripButton TBDoodads;
        private System.Windows.Forms.ToolStripButton TBFactions;
        private System.Windows.Forms.ToolStripButton TBItems;
        private System.Windows.Forms.ToolStripButton TBLoot;
        private System.Windows.Forms.ToolStripButton TBNpc;
        private System.Windows.Forms.ToolStripButton TBQuests;
        private System.Windows.Forms.ToolStripButton TBSchedules;
        private System.Windows.Forms.ToolStripButton TBSkills;
        private System.Windows.Forms.ToolStripButton TBSpheres;
        private System.Windows.Forms.ToolStripButton TBTags;
        private System.Windows.Forms.ToolStripButton TBTrades;
        private System.Windows.Forms.ToolStripButton TBSlaves;
        private System.Windows.Forms.ToolStripButton TBZones;
        private System.Windows.Forms.ToolStripMenuItem TBFileTables;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column48;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column49;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column51;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column50;
        private System.Windows.Forms.Label lQuestAddGMCommand;
        private System.Windows.Forms.Label lDoodadAddGMCommand;
        private System.Windows.Forms.Label lDoodadRemoveGMCommand;
        private System.Windows.Forms.TabPage tpSettings;
        private System.Windows.Forms.Label lCurrentPakFile;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnFindGameClient;
        private System.Windows.Forms.Button btnOpenServerDB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbItemSearchLanguage;
        private System.Windows.Forms.ToolStripMenuItem MMFileSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem TBFileSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem TBFileSwitchProfileMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem TBMenuFileSwitchSelect;
        private System.Windows.Forms.TextBox TSaveProfileName;
        private System.Windows.Forms.Button BtnSaveProfileAs;
        private System.Windows.Forms.Button BtnLoadProfile;
        private System.Windows.Forms.Label label145;
        private System.Windows.Forms.ListBox LbProfiles;
        private System.Windows.Forms.Button BtnDeleteProfile;
        private System.Windows.Forms.Label lAppVersion;
        private System.Windows.Forms.Button BtnLoadUntMovement;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.OpenFileDialog openFileDialog3;
        private System.Windows.Forms.OpenFileDialog openFileDialog4;
        private System.Windows.Forms.OpenFileDialog ofdLoadUnitMovementDialog;
        private System.Windows.Forms.Label label148;
        private System.Windows.Forms.TextBox tExportedObjFilter;
        private System.Windows.Forms.Button BtnAdditionalServerDb;
        private System.Windows.Forms.Label label149;
        private System.Windows.Forms.ComboBox CbSimpleSqlSourceDb;
        private System.Windows.Forms.TabPage tpAchievements;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripMenuItem MMAchievements;
        private System.Windows.Forms.TreeView TvAchievements;
        private System.Windows.Forms.TextBox TSearchAchievements;
        private System.Windows.Forms.Button BtnAchievementFilter;
        private System.Windows.Forms.RichTextBox RtAchievementInfo;
        private System.Windows.Forms.Label LAchievementReward;
        private System.Windows.Forms.Label LAchievementIcon;
        private System.Windows.Forms.ContextMenuStrip cmPlotBookmarks;
        private System.Windows.Forms.ToolStripMenuItem tsmiPlotBookmarkHeader;
        private System.Windows.Forms.ToolStripSeparator tssPlotBookmark1;
        private System.Windows.Forms.TabPage tpVendors;
        private System.Windows.Forms.GroupBox groupBox16;
        private System.Windows.Forms.ToolStripButton TBVendors;
        private System.Windows.Forms.ToolStripMenuItem MMSystemVendors;
        private System.Windows.Forms.CheckedListBox clbVendorTypes;
        private System.Windows.Forms.ContextMenuStrip tvPopup;
        private System.Windows.Forms.ToolStripMenuItem tvPopupCopyTree;
        private System.Windows.Forms.ToolStripMenuItem tvPopupMenuName;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem tvPopupCopyNode;
        private System.Windows.Forms.Label label150;
        private System.Windows.Forms.TabPage tpAttendance;
        private System.Windows.Forms.ListBox lbAttendance;
        private System.Windows.Forms.ComboBox cbAttendanceFilter;
        private System.Windows.Forms.Button BtnLoadDoodadsFromPak;
        private System.Windows.Forms.Button BtnLoadNpcSpawnersFromPak;
        private System.Windows.Forms.TabPage tpGameSettings;
        private System.Windows.Forms.DataGridView dgvContentConfig;
        private System.Windows.Forms.ToolStripButton TBConfigs;
        private System.Windows.Forms.ToolStripMenuItem MMSystemConfigs;
        private System.Windows.Forms.Label label151;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCCId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCCVal;
        private System.Windows.Forms.Label label152;
        private System.Windows.Forms.Label lTradeMultiplier;
        private System.Windows.Forms.Label lTradeRate;
        private System.Windows.Forms.TrackBar tbTradeRate;
        private System.Windows.Forms.Button btnFindClientDataDirectory;
        private System.Windows.Forms.Label label153;
        private System.Windows.Forms.FolderBrowserDialog openFolderDlg;
        public System.Windows.Forms.ComboBox cbLoadFromInstanceSelect;
        private System.Windows.Forms.GroupBox groupBox17;
        private System.Windows.Forms.GroupBox groupBox19;
        private System.Windows.Forms.GroupBox groupBox18;
        private System.Windows.Forms.GroupBox groupBox20;
        private System.Windows.Forms.ListBox lbSpecialtyNpcs;
        private System.Windows.Forms.Label label154;
    }
}

