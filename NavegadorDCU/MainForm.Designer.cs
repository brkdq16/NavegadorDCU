namespace NavegadorDCU
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            btnGo = new Button();
            txtUrl = new TextBox();
            btnHome = new Button();
            btnRefresh = new Button();
            btnForward = new Button();
            btnBack = new Button();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.LightGray;
            panelTop.Controls.Add(btnGo);
            panelTop.Controls.Add(txtUrl);
            panelTop.Controls.Add(btnHome);
            panelTop.Controls.Add(btnRefresh);
            panelTop.Controls.Add(btnForward);
            panelTop.Controls.Add(btnBack);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1184, 50);
            panelTop.TabIndex = 0;
            // 
            // btnGo
            // 
            btnGo.Location = new Point(1122, 12);
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(50, 25);
            btnGo.TabIndex = 1;
            btnGo.Text = "Go";
            btnGo.UseVisualStyleBackColor = true;
            btnGo.Click += BtnGo_Click;
            // 
            // txtUrl
            // 
            txtUrl.BorderStyle = BorderStyle.FixedSingle;
            txtUrl.Location = new Point(225, 12);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(888, 25);
            txtUrl.TabIndex = 1;
            txtUrl.KeyDown += txtUrl_KeyDown;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(160, 12);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(55, 25);
            btnHome.TabIndex = 1;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(110, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(40, 25);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "⟳";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnForward
            // 
            btnForward.Location = new Point(60, 12);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(40, 25);
            btnForward.TabIndex = 1;
            btnForward.Text = "→";
            btnForward.UseVisualStyleBackColor = true;
            btnForward.Click += btnForward_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(10, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(40, 25);
            btnBack.TabIndex = 0;
            btnBack.Text = "←";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 50);
            webView.Name = "webView";
            webView.Size = new Size(1184, 812);
            webView.TabIndex = 1;
            webView.ZoomFactor = 1D;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1184, 862);
            Controls.Add(webView);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Navegador";
            Load += MainForm_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnRefresh;
        private Button btnForward;
        private Button btnBack;
        private Button btnGo;
        private TextBox txtUrl;
        private Button btnHome;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
