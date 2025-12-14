namespace WindowsFormsApplication1
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.solduvar = new System.Windows.Forms.Label();
            this.sagduvar = new System.Windows.Forms.Label();
            this.altduvar = new System.Windows.Forms.Label();
            this.ustduvar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.raketsol = new System.Windows.Forms.Label();
            this.raketsag = new System.Windows.Forms.Label();
            this.ball = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.timer4 = new System.Windows.Forms.Timer(this.components);
            this.timer5 = new System.Windows.Forms.Timer(this.components);
            this.labelGol = new System.Windows.Forms.Label();
            this.timerGol = new System.Windows.Forms.Timer(this.components);
            this.timer6 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ball)).BeginInit();
            this.SuspendLayout();
            // 
            // solduvar
            // 
            this.solduvar.BackColor = System.Drawing.Color.Red;
            this.solduvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.solduvar.Location = new System.Drawing.Point(-5, 91);
            this.solduvar.Name = "solduvar";
            this.solduvar.Size = new System.Drawing.Size(14, 463);
            this.solduvar.TabIndex = 0;
            // 
            // sagduvar
            // 
            this.sagduvar.BackColor = System.Drawing.Color.Red;
            this.sagduvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.sagduvar.Location = new System.Drawing.Point(1139, 78);
            this.sagduvar.Name = "sagduvar";
            this.sagduvar.Size = new System.Drawing.Size(22, 476);
            this.sagduvar.TabIndex = 1;
            // 
            // altduvar
            // 
            this.altduvar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.altduvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.altduvar.Location = new System.Drawing.Point(37, 565);
            this.altduvar.Name = "altduvar";
            this.altduvar.Size = new System.Drawing.Size(1096, 28);
            this.altduvar.TabIndex = 2;
            // 
            // ustduvar
            // 
            this.ustduvar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ustduvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ustduvar.Location = new System.Drawing.Point(53, 51);
            this.ustduvar.Name = "ustduvar";
            this.ustduvar.Size = new System.Drawing.Size(1080, 20);
            this.ustduvar.TabIndex = 3;
            this.ustduvar.Click += new System.EventHandler(this.ustduvar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(17, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 29);
            this.label1.TabIndex = 4;
            this.label1.Text = "KIRMIZI KRAL";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(200, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(1088, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label4.Location = new System.Drawing.Point(943, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "MAVİ KRAL";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(535, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 54);
            this.label5.TabIndex = 8;
            this.label5.Text = "3";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // raketsol
            // 
            this.raketsol.BackColor = System.Drawing.Color.White;
            this.raketsol.Location = new System.Drawing.Point(37, 234);
            this.raketsol.Name = "raketsol";
            this.raketsol.Size = new System.Drawing.Size(16, 138);
            this.raketsol.TabIndex = 9;
            // 
            // raketsag
            // 
            this.raketsag.BackColor = System.Drawing.Color.White;
            this.raketsag.Location = new System.Drawing.Point(1117, 234);
            this.raketsag.Name = "raketsag";
            this.raketsag.Size = new System.Drawing.Size(16, 138);
            this.raketsag.TabIndex = 10;
            this.raketsag.Click += new System.EventHandler(this.raketsag_Click);
            // 
            // ball
            // 
            this.ball.Image = global::WindowsFormsApplication1.Properties.Resources.pngegg;
            this.ball.Location = new System.Drawing.Point(527, 258);
            this.ball.Name = "ball";
            this.ball.Size = new System.Drawing.Size(55, 58);
            this.ball.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ball.TabIndex = 11;
            this.ball.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 25;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 25;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // timer3
            // 
            this.timer3.Interval = 35;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // timer4
            // 
            this.timer4.Interval = 25;
            this.timer4.Tick += new System.EventHandler(this.timer4_Tick);
            // 
            // timer5
            // 
            this.timer5.Interval = 1000;
            this.timer5.Tick += new System.EventHandler(this.timer5_Tick);
            // 
            // labelGol
            // 
            this.labelGol.AutoSize = true;
            this.labelGol.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelGol.ForeColor = System.Drawing.Color.White;
            this.labelGol.Location = new System.Drawing.Point(537, 108);
            this.labelGol.Name = "labelGol";
            this.labelGol.Size = new System.Drawing.Size(71, 42);
            this.labelGol.TabIndex = 12;
            this.labelGol.Text = "gol";
            this.labelGol.Visible = false;
            this.labelGol.Click += new System.EventHandler(this.labelGol_Click);
            // 
            // timerGol
            // 
            this.timerGol.Interval = 1000;
            this.timerGol.Tick += new System.EventHandler(this.timerGol_Tick);
            // 
            // timer6
            // 
            this.timer6.Interval = 1000;
            this.timer6.Tick += new System.EventHandler(this.timer6_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1159, 602);
            this.Controls.Add(this.labelGol);
            this.Controls.Add(this.ball);
            this.Controls.Add(this.raketsag);
            this.Controls.Add(this.raketsol);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ustduvar);
            this.Controls.Add(this.altduvar);
            this.Controls.Add(this.sagduvar);
            this.Controls.Add(this.solduvar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "Form2";
            this.Text = "0";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form2_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.ball)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label solduvar;
        private System.Windows.Forms.Label sagduvar;
        private System.Windows.Forms.Label altduvar;
        private System.Windows.Forms.Label ustduvar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label raketsol;
        private System.Windows.Forms.Label raketsag;
        private System.Windows.Forms.PictureBox ball;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Label labelGol;
        private System.Windows.Forms.Timer timerGol;
        private System.Windows.Forms.Timer timer6;
    }
}