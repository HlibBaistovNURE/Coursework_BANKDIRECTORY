using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;


namespace BankDirectory
{
    public partial class Form1 : Form
    {
        private List<Bank> banks = new List<Bank>();
        private List<Client> clients = new List<Client>();
        private List<ClientBank> clientBanks = new List<ClientBank>();

        private int nextBankId = 1;
        private int nextClientId = 1;

        private string fileName = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
    "banks_data.json"
);

        private TabControl tabs;
        // Вкладка "Банки"
        private DataGridView tableBanks;
        private TextBox txtBankName;
        private TextBox txtBankAddress;
        private TextBox txtBankOwnership;
        private ComboBox cmbBankStatus;
        private TextBox txtDepositRate;
        private TextBox txtCreditRate;
        private TextBox txtBankSearch;
        private ComboBox cmbBankFilter;


        // Вкладка "Клієнти"
        private DataGridView tableClients;
        private TextBox txtClientName;
        private TextBox txtClientPhone;
        private ComboBox cmbServiceType;
        private DataGridView tableClientBanks;
        private ComboBox cmbClientForBank;
        private ComboBox cmbBankForClient;
        private TextBox txtClientSearchName;
        private TextBox txtClientSearchPhone;

        // Вкладка "Розрахунки"
        private ComboBox cmbCalcClient;
        private ComboBox cmbCalcBank;
        private TextBox txtAmount;
        private TextBox txtYears;

        public Form1()
        {
            InitializeComponent();

            LoadData();

            if (banks.Count == 0)
            {
                AddTestData();
                SaveData();
            }

            CreateInterface();
        }

        private void CreateInterface()
        {
            Text = "Довідник комерційних банків";
            Width = 1150;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            Controls.Add(tabs);

            TabPage tabBanks = new TabPage("Банки");
            TabPage tabClients = new TabPage("Клієнти");
            TabPage tabCalculations = new TabPage("Розрахунки");

            tabs.TabPages.Add(tabBanks);
            tabs.TabPages.Add(tabClients);
            tabs.TabPages.Add(tabCalculations);

            CreateBanksTab(tabBanks);
            CreateClientsTab(tabClients);

            CreateCalculationsTab(tabCalculations);

            RefreshAll();
            ShowClientBanks();
            RefreshComboBoxes();
        }
        private void RefreshAll()
        {
            ShowBanks(banks);
            ShowClients();
            ShowClientBanks();
            RefreshComboBoxes();
        }


        private void CreateClientsTab(TabPage page)
        {
            Label lblClientName = new Label();
            lblClientName.Text = "ПІБ клієнта:";
            lblClientName.Left = 20;
            lblClientName.Top = 25;
            lblClientName.Width = 130;
            page.Controls.Add(lblClientName);

            txtClientName = new TextBox();
            txtClientName.Left = 160;
            txtClientName.Top = 22;
            txtClientName.Width = 240;
            page.Controls.Add(txtClientName);

            Label lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Left = 20;
            lblPhone.Top = 60;
            lblPhone.Width = 130;
            page.Controls.Add(lblPhone);

            txtClientPhone = new TextBox();
            txtClientPhone.Left = 160;
            txtClientPhone.Top = 57;
            txtClientPhone.Width = 240;
            page.Controls.Add(txtClientPhone);

            Label lblService = new Label();
            lblService.Text = "Тип обслуговування:";
            lblService.Left = 20;
            lblService.Top = 95;
            lblService.Width = 130;
            page.Controls.Add(lblService);

            cmbServiceType = new ComboBox();
            cmbServiceType.Left = 160;
            cmbServiceType.Top = 92;
            cmbServiceType.Width = 240;
            cmbServiceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServiceType.Items.AddRange(new string[] { "Звичайний", "Преміум", "Бізнес" });
            cmbServiceType.SelectedIndex = 0;
            page.Controls.Add(cmbServiceType);

            Button btnAddClient = new Button();
            btnAddClient.Text = "Додати";
            btnAddClient.Left = 20;
            btnAddClient.Top = 140;
            btnAddClient.Width = 110;
            btnAddClient.Click += BtnAddClient_Click;
            page.Controls.Add(btnAddClient);

            Button btnEditClient = new Button();
            btnEditClient.Text = "Редагувати";
            btnEditClient.Left = 140;
            btnEditClient.Top = 140;
            btnEditClient.Width = 110;
            btnEditClient.Click += BtnEditClient_Click;
            page.Controls.Add(btnEditClient);

            Button btnDeleteClient = new Button();
            btnDeleteClient.Text = "Видалити";
            btnDeleteClient.Left = 260;
            btnDeleteClient.Top = 140;
            btnDeleteClient.Width = 110;
            btnDeleteClient.Click += BtnDeleteClient_Click;
            page.Controls.Add(btnDeleteClient);

            Button btnClearClient = new Button();
            btnClearClient.Text = "Очистити";
            btnClearClient.Left = 380;
            btnClearClient.Top = 140;
            btnClearClient.Width = 110;
            btnClearClient.Click += BtnClearClient_Click;
            page.Controls.Add(btnClearClient);

            Label lblSearchName = new Label();
            lblSearchName.Text = "Пошук за ПІБ:";
            lblSearchName.Left = 20;
            lblSearchName.Top = 180;
            lblSearchName.Width = 130;
            page.Controls.Add(lblSearchName);

            txtClientSearchName = new TextBox();
            txtClientSearchName.Left = 160;
            txtClientSearchName.Top = 177;
            txtClientSearchName.Width = 240;
            page.Controls.Add(txtClientSearchName);

            Button btnSearchClientName = new Button();
            btnSearchClientName.Text = "Пошук";
            btnSearchClientName.Left = 410;
            btnSearchClientName.Top = 175;
            btnSearchClientName.Width = 90;
            btnSearchClientName.Click += BtnSearchClientName_Click;
            page.Controls.Add(btnSearchClientName);

            Label lblSearchPhone = new Label();
            lblSearchPhone.Text = "Пошук за телефоном:";
            lblSearchPhone.Left = 20;
            lblSearchPhone.Top = 215;
            lblSearchPhone.Width = 140;
            page.Controls.Add(lblSearchPhone);

            txtClientSearchPhone = new TextBox();
            txtClientSearchPhone.Left = 160;
            txtClientSearchPhone.Top = 212;
            txtClientSearchPhone.Width = 240;
            page.Controls.Add(txtClientSearchPhone);

            Button btnSearchClientPhone = new Button();
            btnSearchClientPhone.Text = "Пошук";
            btnSearchClientPhone.Left = 410;
            btnSearchClientPhone.Top = 210;
            btnSearchClientPhone.Width = 90;
            btnSearchClientPhone.Click += BtnSearchClientPhone_Click;
            page.Controls.Add(btnSearchClientPhone);

            Button btnClientStatistics = new Button();
            btnClientStatistics.Text = "Статистика";
            btnClientStatistics.Left = 20;
            btnClientStatistics.Top = 250;
            btnClientStatistics.Width = 130;
            btnClientStatistics.Click += BtnStatistics_Click;
            page.Controls.Add(btnClientStatistics);

            Button btnShowAllClients = new Button();
            btnShowAllClients.Text = "Показати всіх";
            btnShowAllClients.Left = 160;
            btnShowAllClients.Top = 250;
            btnShowAllClients.Width = 130;
            btnShowAllClients.Click += BtnShowAllClients_Click;
            page.Controls.Add(btnShowAllClients);

            Label lblLinkTitle = new Label();
            lblLinkTitle.Text = "Прив'язка клієнта до банку:";
            lblLinkTitle.Left = 560;
            lblLinkTitle.Top = 25;
            lblLinkTitle.Width = 250;
            page.Controls.Add(lblLinkTitle);

            Label lblClientSelect = new Label();
            lblClientSelect.Text = "Клієнт:";
            lblClientSelect.Left = 560;
            lblClientSelect.Top = 60;
            lblClientSelect.Width = 90;
            page.Controls.Add(lblClientSelect);

            cmbClientForBank = new ComboBox();
            cmbClientForBank.Left = 660;
            cmbClientForBank.Top = 57;
            cmbClientForBank.Width = 250;
            cmbClientForBank.DropDownStyle = ComboBoxStyle.DropDownList;
            page.Controls.Add(cmbClientForBank);

            Label lblBankSelect = new Label();
            lblBankSelect.Text = "Банк:";
            lblBankSelect.Left = 560;
            lblBankSelect.Top = 95;
            lblBankSelect.Width = 90;
            page.Controls.Add(lblBankSelect);

            cmbBankForClient = new ComboBox();
            cmbBankForClient.Left = 660;
            cmbBankForClient.Top = 92;
            cmbBankForClient.Width = 250;
            cmbBankForClient.DropDownStyle = ComboBoxStyle.DropDownList;
            page.Controls.Add(cmbBankForClient);

            Button btnAddLink = new Button();
            btnAddLink.Text = "Додати зв'язок";
            btnAddLink.Left = 560;
            btnAddLink.Top = 140;
            btnAddLink.Width = 160;
            btnAddLink.Click += BtnAddClientBank_Click;
            page.Controls.Add(btnAddLink);

            Button btnDeleteLink = new Button();
            btnDeleteLink.Text = "Видалити зв'язок";
            btnDeleteLink.Left = 740;
            btnDeleteLink.Top = 140;
            btnDeleteLink.Width = 170;
            btnDeleteLink.Click += BtnDeleteClientBank_Click;
            page.Controls.Add(btnDeleteLink);

            Label lblClientsTable = new Label();
            lblClientsTable.Text = "Список клієнтів:";
            lblClientsTable.Left = 20;
            lblClientsTable.Top = 290;
            lblClientsTable.Width = 200;
            page.Controls.Add(lblClientsTable);

            tableClients = new DataGridView();
            tableClients.Left = 20;
            tableClients.Top = 320;
            tableClients.Width = 500;
            tableClients.Height = 270;
            tableClients.ReadOnly = true;
            tableClients.AllowUserToAddRows = false;
            tableClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableClients.CellClick += TableClients_CellClick;
            tableClients.SelectionChanged += TableClients_SelectionChanged;
            page.Controls.Add(tableClients);

            Label lblLinksTable = new Label();
            lblLinksTable.Text = "Банки, у яких обслуговуються клієнти:";
            lblLinksTable.Left = 560;
            lblLinksTable.Top = 290;
            lblLinksTable.Width = 350;
            page.Controls.Add(lblLinksTable);

            tableClientBanks = new DataGridView();
            tableClientBanks.Left = 560;
            tableClientBanks.Top = 320;
            tableClientBanks.Width = 520;
            tableClientBanks.Height = 270;
            tableClientBanks.ReadOnly = true;
            tableClientBanks.AllowUserToAddRows = false;
            tableClientBanks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableClientBanks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            page.Controls.Add(tableClientBanks);
        }
        private void CreateCalculationsTab(TabPage page)
        {
            Label lblClient = new Label();
            lblClient.Text = "Клієнт:";
            lblClient.Left = 40;
            lblClient.Top = 40;
            lblClient.Width = 120;
            page.Controls.Add(lblClient);

            cmbCalcClient = new ComboBox();
            cmbCalcClient.Left = 180;
            cmbCalcClient.Top = 37;
            cmbCalcClient.Width = 260;
            cmbCalcClient.DropDownStyle = ComboBoxStyle.DropDownList;
            page.Controls.Add(cmbCalcClient);

            Label lblBank = new Label();
            lblBank.Text = "Банк:";
            lblBank.Left = 40;
            lblBank.Top = 80;
            lblBank.Width = 120;
            page.Controls.Add(lblBank);

            cmbCalcBank = new ComboBox();
            cmbCalcBank.Left = 180;
            cmbCalcBank.Top = 77;
            cmbCalcBank.Width = 260;
            cmbCalcBank.DropDownStyle = ComboBoxStyle.DropDownList;
            page.Controls.Add(cmbCalcBank);

            Label lblAmount = new Label();
            lblAmount.Text = "Сума:";
            lblAmount.Left = 40;
            lblAmount.Top = 120;
            lblAmount.Width = 120;
            page.Controls.Add(lblAmount);

            txtAmount = new TextBox();
            txtAmount.Left = 180;
            txtAmount.Top = 117;
            txtAmount.Width = 260;
            page.Controls.Add(txtAmount);

            Label lblYears = new Label();
            lblYears.Text = "Кількість років:";
            lblYears.Left = 40;
            lblYears.Top = 160;
            lblYears.Width = 120;
            page.Controls.Add(lblYears);

            txtYears = new TextBox();
            txtYears.Left = 180;
            txtYears.Top = 157;
            txtYears.Width = 260;
            page.Controls.Add(txtYears);

            Button btnDeposit = new Button();
            btnDeposit.Text = "Розрахувати депозит";
            btnDeposit.Left = 40;
            btnDeposit.Top = 220;
            btnDeposit.Width = 190;
            btnDeposit.Height = 45;
            btnDeposit.Click += BtnCalculateDeposit_Click;
            page.Controls.Add(btnDeposit);

            Button btnCredit = new Button();
            btnCredit.Text = "Розрахувати кредит";
            btnCredit.Left = 250;
            btnCredit.Top = 220;
            btnCredit.Width = 190;
            btnCredit.Height = 45;
            btnCredit.Click += BtnCalculateCredit_Click;
            page.Controls.Add(btnCredit);

            Label lblInfo = new Label();
            lblInfo.Text = "Депозит: прибуток = сума * ставка / 100 * роки\n" +
                           "Кредит: переплата = сума * ставка / 100 * роки\n" +
                           "Щомісячний платіж = загальна сума / кількість місяців";
            lblInfo.Left = 520;
            lblInfo.Top = 40;
            lblInfo.Width = 500;
            lblInfo.Height = 100;
            page.Controls.Add(lblInfo);
        }

        private void AddTestData()
        {
            banks.Add(new Bank(nextBankId++, "ПриватБанк", "м. Київ, вул. Центральна 1", "Приватна", "Активний", 14.5, 28.0));
            banks.Add(new Bank(nextBankId++, "Ощадбанк", "м. Харків, просп. Науки 10", "Державна", "Активний", 13.0, 25.0));
            banks.Add(new Bank(nextBankId++, "Monobank", "м. Київ, вул. Набережно-Хрещатицька 1", "Приватна", "Активний", 15.5, 27.5));
            banks.Add(new Bank(nextBankId++, "ПУМБ", "м. Дніпро, вул. Європейська 15", "Приватна", "Активний", 14.2, 29.0));
            banks.Add(new Bank(nextBankId++, "Укргазбанк", "м. Львів, вул. Банківська 7", "Державна", "Активний", 13.8, 26.5));
            banks.Add(new Bank(nextBankId++, "Альфа-Банк", "м. Одеса, вул. Грецька 20", "Приватна", "Неактивний", 11.0, 31.0));
            banks.Add(new Bank(nextBankId++, "Кредобанк", "м. Львів, вул. Січових Стрільців 12", "Приватна", "Активний", 12.7, 24.5));
            banks.Add(new Bank(nextBankId++, "Райффайзен Банк", "м. Київ, вул. Генерала Алмазова 4", "Приватна", "Активний", 12.5, 23.8));

            clients.Add(new Client(nextClientId++, "Петренко Іван Богданович", "+380501112233", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Коваль Олена Сергіївна", "+380671234567", "Преміум"));
            clients.Add(new Client(nextClientId++, "Шевченко Андрій Миколайович", "+380931112244", "Бізнес"));
            clients.Add(new Client(nextClientId++, "Бондар Марія Олександрівна", "+380661234111", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Мельник Дмитро Вікторович", "+380971112233", "Преміум"));
            clients.Add(new Client(nextClientId++, "Ткаченко Софія Андріївна", "+380631234567", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Кравченко Максим Ігорович", "+380991234888", "Бізнес"));
            clients.Add(new Client(nextClientId++, "Лисенко Анна Володимирівна", "+380681234555", "Преміум"));
            clients.Add(new Client(nextClientId++, "Мороз Олександр Петрович", "+380501234999", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Савчук Наталія Романівна", "+380731112222", "Бізнес"));
            clients.Add(new Client(nextClientId++, "Романенко Владислав Олегович", "+380661119900", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Гончарук Ірина Василівна", "+380931234000", "Преміум"));
            clients.Add(new Client(nextClientId++, "Поліщук Артем Сергійович", "+380971234321", "Бізнес"));
            clients.Add(new Client(nextClientId++, "Даниленко Юлія Ігорівна", "+380631112200", "Звичайний"));
            clients.Add(new Client(nextClientId++, "Сидоренко Павло Андрійович", "+380501112288", "Преміум"));

            clientBanks.Add(new ClientBank(1, 1));
            clientBanks.Add(new ClientBank(1, 3));
            clientBanks.Add(new ClientBank(2, 2));
            clientBanks.Add(new ClientBank(2, 5));
            clientBanks.Add(new ClientBank(3, 1));
            clientBanks.Add(new ClientBank(3, 3));
            clientBanks.Add(new ClientBank(4, 4));
            clientBanks.Add(new ClientBank(5, 3));
            clientBanks.Add(new ClientBank(5, 8));
            clientBanks.Add(new ClientBank(6, 5));
            clientBanks.Add(new ClientBank(7, 1));
            clientBanks.Add(new ClientBank(7, 7));
            clientBanks.Add(new ClientBank(8, 2));
            clientBanks.Add(new ClientBank(9, 6));
            clientBanks.Add(new ClientBank(10, 8));
            clientBanks.Add(new ClientBank(11, 3));
            clientBanks.Add(new ClientBank(11, 4));
            clientBanks.Add(new ClientBank(12, 1));
            clientBanks.Add(new ClientBank(13, 7));
            clientBanks.Add(new ClientBank(14, 5));
            clientBanks.Add(new ClientBank(14, 8));
            clientBanks.Add(new ClientBank(15, 2));
            clientBanks.Add(new ClientBank(15, 3));
        }
        private void CreateBanksTab(TabPage page)
        {
            Label lblName = new Label();
            lblName.Text = "Назва банку:";
            lblName.Left = 20;
            lblName.Top = 25;
            lblName.Width = 130;
            page.Controls.Add(lblName);

            txtBankName = new TextBox();
            txtBankName.Left = 160;
            txtBankName.Top = 22;
            txtBankName.Width = 220;
            page.Controls.Add(txtBankName);

            Label lblAddress = new Label();
            lblAddress.Text = "Адреса:";
            lblAddress.Left = 20;
            lblAddress.Top = 60;
            lblAddress.Width = 130;
            page.Controls.Add(lblAddress);

            txtBankAddress = new TextBox();
            txtBankAddress.Left = 160;
            txtBankAddress.Top = 57;
            txtBankAddress.Width = 220;
            page.Controls.Add(txtBankAddress);

            Label lblOwnership = new Label();
            lblOwnership.Text = "Форма власності:";
            lblOwnership.Left = 20;
            lblOwnership.Top = 95;
            lblOwnership.Width = 130;
            page.Controls.Add(lblOwnership);

            txtBankOwnership = new TextBox();
            txtBankOwnership.Left = 160;
            txtBankOwnership.Top = 92;
            txtBankOwnership.Width = 220;
            page.Controls.Add(txtBankOwnership);

            Label lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Left = 20;
            lblStatus.Top = 130;
            lblStatus.Width = 130;
            page.Controls.Add(lblStatus);

            cmbBankStatus = new ComboBox();
            cmbBankStatus.Left = 160;
            cmbBankStatus.Top = 127;
            cmbBankStatus.Width = 220;
            cmbBankStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBankStatus.Items.AddRange(new string[] { "Активний", "Неактивний" });
            cmbBankStatus.SelectedIndex = 0;
            page.Controls.Add(cmbBankStatus);

            Label lblDeposit = new Label();
            lblDeposit.Text = "Депозитна ставка, %:";
            lblDeposit.Left = 20;
            lblDeposit.Top = 165;
            lblDeposit.Width = 130;
            page.Controls.Add(lblDeposit);

            txtDepositRate = new TextBox();
            txtDepositRate.Left = 160;
            txtDepositRate.Top = 162;
            txtDepositRate.Width = 220;
            page.Controls.Add(txtDepositRate);

            Label lblCredit = new Label();
            lblCredit.Text = "Кредитна ставка, %:";
            lblCredit.Left = 20;
            lblCredit.Top = 200;
            lblCredit.Width = 130;
            page.Controls.Add(lblCredit);

            txtCreditRate = new TextBox();
            txtCreditRate.Left = 160;
            txtCreditRate.Top = 197;
            txtCreditRate.Width = 220;
            page.Controls.Add(txtCreditRate);

            Button btnAddBank = new Button();
            btnAddBank.Text = "Додати";
            btnAddBank.Left = 20;
            btnAddBank.Top = 245;
            btnAddBank.Width = 110;
            btnAddBank.Click += BtnAddBank_Click;
            page.Controls.Add(btnAddBank);

            Button btnEditBank = new Button();
            btnEditBank.Text = "Редагувати";
            btnEditBank.Left = 140;
            btnEditBank.Top = 245;
            btnEditBank.Width = 110;
            btnEditBank.Click += BtnEditBank_Click;
            page.Controls.Add(btnEditBank);

            Button btnDeleteBank = new Button();
            btnDeleteBank.Text = "Видалити";
            btnDeleteBank.Left = 260;
            btnDeleteBank.Top = 245;
            btnDeleteBank.Width = 110;
            btnDeleteBank.Click += BtnDeleteBank_Click;
            page.Controls.Add(btnDeleteBank);

            Button btnClearBank = new Button();
            btnClearBank.Text = "Очистити";
            btnClearBank.Left = 380;
            btnClearBank.Top = 245;
            btnClearBank.Width = 110;
            btnClearBank.Click += BtnClearBank_Click;
            page.Controls.Add(btnClearBank);

            Label lblSearch = new Label();
            lblSearch.Text = "Пошук за назвою:";
            lblSearch.Left = 520;
            lblSearch.Top = 25;
            lblSearch.Width = 130;
            page.Controls.Add(lblSearch);

            txtBankSearch = new TextBox();
            txtBankSearch.Left = 660;
            txtBankSearch.Top = 22;
            txtBankSearch.Width = 220;
            page.Controls.Add(txtBankSearch);

            Button btnSearch = new Button();
            btnSearch.Text = "Пошук";
            btnSearch.Left = 890;
            btnSearch.Top = 20;
            btnSearch.Width = 100;
            btnSearch.Click += BtnSearchBank_Click;
            page.Controls.Add(btnSearch);

            Label lblFilter = new Label();
            lblFilter.Text = "Фільтр статусу:";
            lblFilter.Left = 520;
            lblFilter.Top = 60;
            lblFilter.Width = 130;
            page.Controls.Add(lblFilter);

            cmbBankFilter = new ComboBox();
            cmbBankFilter.Left = 660;
            cmbBankFilter.Top = 57;
            cmbBankFilter.Width = 220;
            cmbBankFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBankFilter.Items.AddRange(new string[] { "Всі", "Активний", "Неактивний" });
            cmbBankFilter.SelectedIndex = 0;
            cmbBankFilter.SelectedIndexChanged += CmbBankFilter_SelectedIndexChanged;
            page.Controls.Add(cmbBankFilter);

            Button btnShowAll = new Button();
            btnShowAll.Text = "Показати всі";
            btnShowAll.Left = 890;
            btnShowAll.Top = 55;
            btnShowAll.Width = 100;
            btnShowAll.Click += BtnShowAllBanks_Click;
            page.Controls.Add(btnShowAll);

            Button btnBestDeposit = new Button();
            btnBestDeposit.Text = "Найкращий депозит";
            btnBestDeposit.Left = 520;
            btnBestDeposit.Top = 100;
            btnBestDeposit.Width = 170;
            btnBestDeposit.Click += BtnBestDeposit_Click;
            page.Controls.Add(btnBestDeposit);

            Button btnBestCredit = new Button();
            btnBestCredit.Text = "Найкращий кредит";
            btnBestCredit.Left = 710;
            btnBestCredit.Top = 100;
            btnBestCredit.Width = 170;
            btnBestCredit.Click += BtnBestCredit_Click;
            page.Controls.Add(btnBestCredit);

            tableBanks = new DataGridView();
            tableBanks.Left = 20;
            tableBanks.Top = 310;
            tableBanks.Width = 1080;
            tableBanks.Height = 300;
            tableBanks.ReadOnly = true;
            tableBanks.AllowUserToAddRows = false;
            tableBanks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableBanks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableBanks.CellClick += TableBanks_CellClick;
            page.Controls.Add(tableBanks);
        }
        private void ShowBanks(List<Bank> list)
        {
            tableBanks.DataSource = null;

            tableBanks.DataSource = list.Select(b => new
            {
                Id = b.Id,
                Назва = b.Name,
                Адреса = b.Address,
                Власність = b.Ownership,
                Статус = b.Status,
                Депозит = b.DepositRate,
                Кредит = b.CreditRate
            }).ToList();

            if (tableBanks.Columns["Id"] != null)
            {
                tableBanks.Columns["Id"].Visible = false;
            }
        }

        private void ShowClients()
        {
            tableClients.DataSource = null;

            tableClients.DataSource = clients.Select(c => new
            {
                Id = c.Id,
                ПІБ = c.FullName,
                Телефон = c.Phone,
                Тип_обслуговування = c.ServiceType
            }).ToList();

            if (tableClients.Columns["Id"] != null)
            {
                tableClients.Columns["Id"].Visible = false;
            }
        }
        private void ShowClientsList(List<Client> list)
        {
            tableClients.DataSource = null;

            tableClients.DataSource = list.Select(c => new
            {
                Id = c.Id,
                ПІБ = c.FullName,
                Телефон = c.Phone,
                Тип_обслуговування = c.ServiceType
            }).ToList();

            if (tableClients.Columns["Id"] != null)
            {
                tableClients.Columns["Id"].Visible = false;
            }
        }
        private void ShowClientBanks()
        {
            tableClientBanks.DataSource = null;

            tableClientBanks.DataSource = clientBanks.Select(cb => new
            {
                Клієнт = GetClientName(cb.ClientId),
                Банк = GetBankName(cb.BankId)
            }).ToList();
        }
        private void RefreshComboBoxes()
        {
            cmbClientForBank.DataSource = null;
            cmbClientForBank.DataSource = clients.ToList();
            cmbClientForBank.DisplayMember = "FullName";
            cmbClientForBank.ValueMember = "Id";

            cmbBankForClient.DataSource = null;
            cmbBankForClient.DataSource = banks.ToList();
            cmbBankForClient.DisplayMember = "Name";
            cmbBankForClient.ValueMember = "Id";

            cmbCalcClient.DataSource = null;
            cmbCalcClient.DataSource = clients.ToList();
            cmbCalcClient.DisplayMember = "FullName";
            cmbCalcClient.ValueMember = "Id";

            cmbCalcBank.DataSource = null;
            cmbCalcBank.DataSource = banks.ToList();
            cmbCalcBank.DisplayMember = "Name";
            cmbCalcBank.ValueMember = "Id";
        }
        private bool ReadClientFromFields(out Client client)
        {
            client = null;

            string name = txtClientName.Text;
            string phone = txtClientPhone.Text;
            string serviceType = cmbServiceType.Text;

            if (name == "" || phone == "")
            {
                MessageBox.Show("Заповніть ПІБ та телефон клієнта.");
                return false;
            }

            client = new Client(0, name, phone, serviceType);
            return true;
        }

        private bool ReadBankFromFields(out Bank bank)
        {
            bank = null;

            string name = txtBankName.Text;
            string address = txtBankAddress.Text;
            string ownership = txtBankOwnership.Text;
            string status = cmbBankStatus.Text;

            if (name == "" || address == "" || ownership == "")
            {
                MessageBox.Show("Заповніть назву, адресу та форму власності банку.");
                return false;
            }

            if (!double.TryParse(txtDepositRate.Text, out double depositRate))
            {
                MessageBox.Show("Некоректно введена депозитна ставка.");
                return false;
            }

            if (!double.TryParse(txtCreditRate.Text, out double creditRate))
            {
                MessageBox.Show("Некоректно введена кредитна ставка.");
                return false;
            }

            bank = new Bank(0, name, address, ownership, status, depositRate, creditRate);
            return true;
        }

        private int GetSelectedBankId()
        {
            if (tableBanks.CurrentRow == null)
            {
                return -1;
            }

            return Convert.ToInt32(tableBanks.CurrentRow.Cells["Id"].Value);
        }
        private int GetSelectedClientId()
        {
            if (tableClients.CurrentRow == null)
            {
                return -1;
            }

            return Convert.ToInt32(tableClients.CurrentRow.Cells["Id"].Value);
        }

        private string GetClientName(int id)
        {
            Client client = clients.FirstOrDefault(c => c.Id == id);

            if (client == null)
            {
                return "Невідомий клієнт";
            }

            return client.FullName;
        }

        private string GetBankName(int id)
        {
            Bank bank = banks.FirstOrDefault(b => b.Id == id);

            if (bank == null)
            {
                return "Невідомий банк";
            }

            return bank.Name;
        }

        private void ClearBankFields()
        {
            txtBankName.Clear();
            txtBankAddress.Clear();
            txtBankOwnership.Clear();
            txtDepositRate.Clear();
            txtCreditRate.Clear();
            cmbBankStatus.SelectedIndex = 0;
        }
        private void ClearClientFields()
        {
            txtClientName.Clear();
            txtClientPhone.Clear();
            cmbServiceType.SelectedIndex = 0;
        }
        private void SaveData()
        {
            StorageData data = new StorageData();

            data.Banks = banks;
            data.Clients = clients;
            data.ClientBanks = clientBanks;
            data.NextBankId = nextBankId;
            data.NextClientId = nextClientId;

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(fileName, json);
        }

        private void LoadData()
        {
            if (!File.Exists(fileName))
            {
                return;
            }

            string json = File.ReadAllText(fileName);

            StorageData data = JsonSerializer.Deserialize<StorageData>(json);

            if (data == null)
            {
                return;
            }

            banks = data.Banks;
            clients = data.Clients;
            clientBanks = data.ClientBanks;
            nextBankId = data.NextBankId;
            nextClientId = data.NextClientId;
        }
        private void BtnAddBank_Click(object sender, EventArgs e)
        {
            if (!ReadBankFromFields(out Bank bank))
            {
                return;
            }

            bank.Id = nextBankId++;
            banks.Add(bank);

            SaveData();
            RefreshAll();
            ClearBankFields();

            MessageBox.Show("Банк додано.");
        }

        private void BtnEditBank_Click(object sender, EventArgs e)
        {
            int id = GetSelectedBankId();

            if (id == -1)
            {
                MessageBox.Show("Оберіть банк у таблиці.");
                return;
            }

            Bank oldBank = banks.FirstOrDefault(b => b.Id == id);

            if (oldBank == null)
            {
                return;
            }

            if (!ReadBankFromFields(out Bank newBank))
            {
                return;
            }

            oldBank.Name = newBank.Name;
            oldBank.Address = newBank.Address;
            oldBank.Ownership = newBank.Ownership;
            oldBank.Status = newBank.Status;
            oldBank.DepositRate = newBank.DepositRate;
            oldBank.CreditRate = newBank.CreditRate;

            SaveData();
            RefreshAll();

            MessageBox.Show("Дані банку змінено.");
        }

        private void BtnDeleteBank_Click(object sender, EventArgs e)
        {
            int id = GetSelectedBankId();

            if (id == -1)
            {
                MessageBox.Show("Оберіть банк у таблиці.");
                return;
            }

            Bank bank = banks.FirstOrDefault(b => b.Id == id);

            if (bank == null)
            {
                return;
            }

            banks.Remove(bank);
            clientBanks.RemoveAll(cb => cb.BankId == id);

            SaveData();
            RefreshAll();
            ClearBankFields();

            MessageBox.Show("Банк видалено.");
        }

        private void BtnClearBank_Click(object sender, EventArgs e)
        {
            ClearBankFields();
        }
        private void BtnSearchBank_Click(object sender, EventArgs e)
        {
            string text = txtBankSearch.Text.ToLower();

            List<Bank> result = banks
                .Where(b => b.Name.ToLower().Contains(text))
                .ToList();

            ShowBanks(result);
        }

        private void CmbBankFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string status = cmbBankFilter.Text;

            if (status == "Всі")
            {
                ShowBanks(banks);
            }
            else
            {
                ShowBanks(banks.Where(b => b.Status == status).ToList());
            }
        }

        private void BtnShowAllBanks_Click(object sender, EventArgs e)
        {
            txtBankSearch.Clear();
            cmbBankFilter.SelectedIndex = 0;
            ShowBanks(banks);
        }

        private void BtnBestDeposit_Click(object sender, EventArgs e)
        {
            if (banks.Count == 0)
            {
                MessageBox.Show("Список банків порожній.");
                return;
            }

            Bank best = banks.OrderByDescending(b => b.DepositRate).First();

            MessageBox.Show("Найкращий банк для депозиту: " + best.Name +
                            "\nДепозитна ставка: " + best.DepositRate + "%");
        }

        private void BtnBestCredit_Click(object sender, EventArgs e)
        {
            if (banks.Count == 0)
            {
                MessageBox.Show("Список банків порожній.");
                return;
            }

            Bank best = banks.OrderBy(b => b.CreditRate).First();

            MessageBox.Show("Найкращий банк для кредиту: " + best.Name +
                            "\nКредитна ставка: " + best.CreditRate + "%");
        }
        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            if (!ReadClientFromFields(out Client client))
            {
                return;
            }

            client.Id = nextClientId++;
            clients.Add(client);

            SaveData();
            RefreshAll();
            ClearClientFields();

            MessageBox.Show("Клієнта додано.");
        }

        private void BtnEditClient_Click(object sender, EventArgs e)
        {
            int id = GetSelectedClientId();

            if (id == -1)
            {
                MessageBox.Show("Оберіть клієнта у таблиці.");
                return;
            }

            Client oldClient = clients.FirstOrDefault(c => c.Id == id);

            if (oldClient == null)
            {
                return;
            }

            if (!ReadClientFromFields(out Client newClient))
            {
                return;
            }

            oldClient.FullName = newClient.FullName;
            oldClient.Phone = newClient.Phone;
            oldClient.ServiceType = newClient.ServiceType;

            SaveData();
            RefreshAll();


            MessageBox.Show("Дані клієнта змінено.");
        }

        private void BtnDeleteClient_Click(object sender, EventArgs e)
        {
            int id = GetSelectedClientId();

            if (id == -1)
            {
                MessageBox.Show("Оберіть клієнта у таблиці.");
                return;
            }

            Client client = clients.FirstOrDefault(c => c.Id == id);

            if (client == null)
            {
                return;
            }

            clients.Remove(client);
            clientBanks.RemoveAll(cb => cb.ClientId == id);

            SaveData();
            RefreshAll();
            ClearClientFields();

            MessageBox.Show("Клієнта видалено.");
        }

        private void BtnClearClient_Click(object sender, EventArgs e)
        {
            ClearClientFields();
        }
        private void BtnAddClientBank_Click(object sender, EventArgs e)
        {
            if (cmbClientForBank.SelectedValue == null || cmbBankForClient.SelectedValue == null)
            {
                MessageBox.Show("Оберіть клієнта і банк.");
                return;
            }

            int clientId = Convert.ToInt32(cmbClientForBank.SelectedValue);
            int bankId = Convert.ToInt32(cmbBankForClient.SelectedValue);

            bool exists = clientBanks.Any(cb => cb.ClientId == clientId && cb.BankId == bankId);

            if (exists)
            {
                MessageBox.Show("Такий зв'язок вже існує.");
                return;
            }

            clientBanks.Add(new ClientBank(clientId, bankId));

            SaveData();
            ShowClientBanks();

            MessageBox.Show("Клієнта прив'язано до банку.");
        }

        private void BtnDeleteClientBank_Click(object sender, EventArgs e)
        {
            if (tableClientBanks.CurrentRow == null)
            {
                MessageBox.Show("Оберіть зв'язок у таблиці.");
                return;
            }

            int index = tableClientBanks.CurrentRow.Index;

            if (index < 0 || index >= clientBanks.Count)
            {
                return;
            }

            clientBanks.RemoveAt(index);

            SaveData();
            ShowClientBanks();

            MessageBox.Show("Зв'язок видалено.");
        }

        private void BtnSearchClientName_Click(object sender, EventArgs e)
        {
            string searchText = txtClientSearchName.Text.Trim().ToLower();

            if (searchText == "")
            {
                MessageBox.Show("Введіть ПІБ або частину ПІБ для пошуку.");
                return;
            }

            List<Client> result = clients
                .Where(c => c.FullName.ToLower().Contains(searchText))
                .ToList();

            ShowClientsList(result);

            if (result.Count == 0)
            {
                MessageBox.Show("Клієнта з таким ПІБ не знайдено.");
            }
        }

        private void BtnSearchClientPhone_Click(object sender, EventArgs e)
        {
            string phone = txtClientSearchPhone.Text.Trim();

            if (phone == "")
            {
                MessageBox.Show("Введіть номер телефону для пошуку.");
                return;
            }

            List<Client> result = clients
                .Where(c => c.Phone.Contains(phone))
                .ToList();

            ShowClientsList(result);

            if (result.Count == 0)
            {
                MessageBox.Show("Клієнта з таким номером телефону не знайдено.");
            }
        }

        private void BtnShowAllClients_Click(object sender, EventArgs e)
        {
            txtClientSearchName.Clear();
            txtClientSearchPhone.Clear();

            ShowClients();
        }

        private void BtnStatistics_Click(object sender, EventArgs e)
        {
            int bankCount = banks.Count;
            int clientCount = clients.Count;
            int clientBankCount = clientBanks.Count;

            int activeBanks = banks.Count(b => b.Status == "Активний");
            int inactiveBanks = banks.Count(b => b.Status == "Неактивний");

            int simpleClients = clients.Count(c => c.ServiceType == "Звичайний");
            int premiumClients = clients.Count(c => c.ServiceType == "Преміум");
            int businessClients = clients.Count(c => c.ServiceType == "Бізнес");

            double maxDepositRate = 0;
            double minCreditRate = 0;

            if (banks.Count > 0)
            {
                maxDepositRate = banks.Max(b => b.DepositRate);
                minCreditRate = banks.Min(b => b.CreditRate);
            }

            MessageBox.Show(
                "Статистика програми" +
                "\n\nКількість банків: " + bankCount +
                "\nКількість клієнтів: " + clientCount +
                "\nКількість зв'язків клієнт-банк: " + clientBankCount +
                "\n\nАктивних банків: " + activeBanks +
                "\nНеактивних банків: " + inactiveBanks +
                "\n\nКлієнтів зі звичайним обслуговуванням: " + simpleClients +
                "\nКлієнтів з преміум-обслуговуванням: " + premiumClients +
                "\nКлієнтів з бізнес-обслуговуванням: " + businessClients +
                "\n\nНайвища депозитна ставка: " + maxDepositRate + "%" +
                "\nНайнижча кредитна ставка: " + minCreditRate + "%"
            );
        }
        private void TableClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = GetSelectedClientId();

            if (id == -1)
            {
                return;
            }

            Client client = clients.FirstOrDefault(c => c.Id == id);

            if (client == null)
            {
                return;
            }

            txtClientName.Text = client.FullName;
            txtClientPhone.Text = client.Phone;
            cmbServiceType.Text = client.ServiceType;
        }

        private void TableClients_SelectionChanged(object sender, EventArgs e)
        {
            FillClientFieldsFromSelectedRow();
        }

        private void FillClientFieldsFromSelectedRow()
        {
            int id = GetSelectedClientId();

            if (id == -1)
            {
                return;
            }

            Client client = clients.FirstOrDefault(c => c.Id == id);

            if (client == null)
            {
                return;
            }

            txtClientName.Text = client.FullName;
            txtClientPhone.Text = client.Phone;
            cmbServiceType.Text = client.ServiceType;
        }
        private void BtnCalculateDeposit_Click(object sender, EventArgs e)
        {
            Bank bank = GetSelectedCalcBank();

            if (bank == null)
            {
                MessageBox.Show("Оберіть банк.");
                return;
            }

            if (!ReadAmountAndYears(out double amount, out int years))
            {
                return;
            }

            double profit = amount * bank.DepositRate / 100 * years;
            double total = amount + profit;

            MessageBox.Show("Розрахунок депозиту" +
                            "\nБанк: " + bank.Name +
                            "\nСума вкладу: " + amount +
                            "\nСтавка: " + bank.DepositRate + "%" +
                            "\nКількість років: " + years +
                            "\nОчікуваний прибуток: " + Math.Round(profit, 2) +
                            "\nЗагальна сума: " + Math.Round(total, 2));
        }

        private void BtnCalculateCredit_Click(object sender, EventArgs e)
        {
            Bank bank = GetSelectedCalcBank();

            if (bank == null)
            {
                MessageBox.Show("Оберіть банк.");
                return;
            }

            if (!ReadAmountAndYears(out double amount, out int years))
            {
                return;
            }

            double overpayment = amount * bank.CreditRate / 100 * years;
            double total = amount + overpayment;
            double monthlyPayment = total / (years * 12);

            MessageBox.Show("Розрахунок кредиту" +
                            "\nБанк: " + bank.Name +
                            "\nСума кредиту: " + amount +
                            "\nСтавка: " + bank.CreditRate + "%" +
                            "\nКількість років: " + years +
                            "\nПереплата: " + Math.Round(overpayment, 2) +
                            "\nЗагальна сума до сплати: " + Math.Round(total, 2) +
                            "\nЩомісячний платіж: " + Math.Round(monthlyPayment, 2));
        }

        private bool ReadAmountAndYears(out double amount, out int years)
        {
            amount = 0;
            years = 0;

            if (!double.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Некоректно введена сума.");
                return false;
            }

            if (!int.TryParse(txtYears.Text, out years))
            {
                MessageBox.Show("Некоректно введена кількість років.");
                return false;
            }

            if (amount <= 0 || years <= 0)
            {
                MessageBox.Show("Сума і кількість років мають бути більші за нуль.");
                return false;
            }

            return true;
        }

        private Bank GetSelectedCalcBank()
        {
            if (cmbCalcBank.SelectedValue == null)
            {
                return null;
            }

            int bankId = Convert.ToInt32(cmbCalcBank.SelectedValue);
            return banks.FirstOrDefault(b => b.Id == bankId);
        }
        private void TableBanks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = GetSelectedBankId();

            if (id == -1)
            {
                return;
            }

            Bank bank = banks.FirstOrDefault(b => b.Id == id);

            if (bank == null)
            {
                return;
            }

            txtBankName.Text = bank.Name;
            txtBankAddress.Text = bank.Address;
            txtBankOwnership.Text = bank.Ownership;
            cmbBankStatus.Text = bank.Status;
            txtDepositRate.Text = bank.DepositRate.ToString();
            txtCreditRate.Text = bank.CreditRate.ToString();
        }
    }
}