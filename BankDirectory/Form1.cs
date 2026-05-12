using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace BankDirectory
{
    public partial class Form1 : Form
    {
        private List<Bank> banks = new List<Bank>();
        private List<Client> clients = new List<Client>();
        private List<ClientBank> clientBanks = new List<ClientBank>();

        private int nextBankId = 1;
        private int nextClientId = 1;

        private TabControl tabs;
        // Вкладка "Банки"
        private DataGridView tableBanks;
        private TextBox txtBankName;
        private TextBox txtBankAddress;
        private TextBox txtBankOwnership;
        private ComboBox cmbBankStatus;
        private TextBox txtDepositRate;
        private TextBox txtCreditRate;

        // Вкладка "Клієнти"
        private DataGridView tableClients;
        private TextBox txtClientName;
        private TextBox txtClientPhone;
        private ComboBox cmbServiceType;

        public Form1()
        {
            InitializeComponent();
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

            Label lblCalculations = new Label();
            lblCalculations.Text = "Вкладка для фінансових розрахунків";
            lblCalculations.Left = 30;
            lblCalculations.Top = 30;
            lblCalculations.Width = 350;
            tabCalculations.Controls.Add(lblCalculations);

            ShowBanks(banks);
            ShowClients();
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

            Label lblClientsTable = new Label();
            lblClientsTable.Text = "Список клієнтів:";
            lblClientsTable.Left = 20;
            lblClientsTable.Top = 200;
            lblClientsTable.Width = 200;
            page.Controls.Add(lblClientsTable);

            tableClients = new DataGridView();
            tableClients.Left = 20;
            tableClients.Top = 230;
            tableClients.Width = 700;
            tableClients.Height = 360;
            tableClients.ReadOnly = true;
            tableClients.AllowUserToAddRows = false;
            tableClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableClients.CellClick += TableClients_CellClick;
            tableClients.SelectionChanged += TableClients_SelectionChanged;
            page.Controls.Add(tableClients);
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
        private void BtnAddBank_Click(object sender, EventArgs e)
        {
            if (!ReadBankFromFields(out Bank bank))
            {
                return;
            }

            bank.Id = nextBankId++;
            banks.Add(bank);

            ShowBanks(banks);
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

            ShowBanks(banks);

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

            ShowBanks(banks);
            ClearBankFields();

            MessageBox.Show("Банк видалено.");
        }

        private void BtnClearBank_Click(object sender, EventArgs e)
        {
            ClearBankFields();
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            if (!ReadClientFromFields(out Client client))
            {
                return;
            }

            client.Id = nextClientId++;
            clients.Add(client);

            ShowClients();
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

            ShowClients();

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

            ShowClients();
            ClearClientFields();

            MessageBox.Show("Клієнта видалено.");
        }

        private void BtnClearClient_Click(object sender, EventArgs e)
        {
            ClearClientFields();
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