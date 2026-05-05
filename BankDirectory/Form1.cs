using System;
using System.Collections.Generic;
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

            Label lblBanks = new Label();
            lblBanks.Text = "Вкладка для роботи з банками";
            lblBanks.Left = 30;
            lblBanks.Top = 30;
            lblBanks.Width = 300;
            tabBanks.Controls.Add(lblBanks);

            Label lblClients = new Label();
            lblClients.Text = "Вкладка для роботи з клієнтами";
            lblClients.Left = 30;
            lblClients.Top = 30;
            lblClients.Width = 300;
            tabClients.Controls.Add(lblClients);

            Label lblCalculations = new Label();
            lblCalculations.Text = "Вкладка для фінансових розрахунків";
            lblCalculations.Left = 30;
            lblCalculations.Top = 30;
            lblCalculations.Width = 350;
            tabCalculations.Controls.Add(lblCalculations);
        }
    }
}