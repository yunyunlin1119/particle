namespace Particle.Forms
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
            
            // Main Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 732);
            this.Name = "MainForm";
            this.Text = "Particle Monitor Client V1.0";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        // Control declarations will be added as needed
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBoxMonitor;
        private System.Windows.Forms.GroupBox groupBoxChart;
        private System.Windows.Forms.TextBox txtClientIP;
        private System.Windows.Forms.TextBox txtClientPort;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClientStatus;
        private System.Windows.Forms.ComboBox comboStockerName;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnTimerToggle;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.TextBox txtTimerInterval;
        private System.Windows.Forms.Label lblTimerSet;
        private System.Windows.Forms.TextBox txt03Value;
        private System.Windows.Forms.TextBox txt05Value;
        private System.Windows.Forms.TextBox txt10Value;
        private System.Windows.Forms.TextBox txt03Spec;
        private System.Windows.Forms.TextBox txt05Spec;
        private System.Windows.Forms.TextBox txt10Spec;
        private System.Windows.Forms.Label lbl03um;
        private System.Windows.Forms.Label lbl05um;
        private System.Windows.Forms.Label lbl10um;
        private Panel indicator03;
        private Panel indicator05;
        private Panel indicator10;
        private System.Windows.Forms.PictureBox pictureBoxChart;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
    }
}
