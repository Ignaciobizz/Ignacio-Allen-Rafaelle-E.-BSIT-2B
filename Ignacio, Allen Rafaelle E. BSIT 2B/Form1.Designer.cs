namespace Ignacio__Allen_Rafaelle_E.BSIT_2B
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.firstnameTb = new System.Windows.Forms.Label();
            this.lastnamebb = new System.Windows.Forms.Label();
            this.Allen = new System.Windows.Forms.TextBox();
            this.Ignacio = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.Label111 = new System.Windows.Forms.Label();
            this.Label222 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // firstnameTb
            // 
            this.firstnameTb.AutoSize = true;
            this.firstnameTb.BackColor = System.Drawing.Color.White;
            this.firstnameTb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.firstnameTb.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstnameTb.Location = new System.Drawing.Point(223, 267);
            this.firstnameTb.Name = "firstnameTb";
            this.firstnameTb.Size = new System.Drawing.Size(119, 26);
            this.firstnameTb.TabIndex = 0;
            this.firstnameTb.Text = "First Name:";
            this.firstnameTb.Click += new System.EventHandler(this.label1_Click);
            // 
            // lastnamebb
            // 
            this.lastnamebb.AutoSize = true;
            this.lastnamebb.BackColor = System.Drawing.Color.White;
            this.lastnamebb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lastnamebb.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastnamebb.Location = new System.Drawing.Point(226, 309);
            this.lastnamebb.Name = "lastnamebb";
            this.lastnamebb.Size = new System.Drawing.Size(116, 26);
            this.lastnamebb.TabIndex = 1;
            this.lastnamebb.Text = "Last Name:";
            // 
            // Allen
            // 
            this.Allen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Allen.Location = new System.Drawing.Point(382, 264);
            this.Allen.Name = "Allen";
            this.Allen.Size = new System.Drawing.Size(179, 29);
            this.Allen.TabIndex = 2;
            // 
            // Ignacio
            // 
            this.Ignacio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ignacio.Location = new System.Drawing.Point(382, 306);
            this.Ignacio.Name = "Ignacio";
            this.Ignacio.Size = new System.Drawing.Size(179, 29);
            this.Ignacio.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkGray;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(311, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(179, 40);
            this.button1.TabIndex = 4;
            this.button1.Text = "Enter";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Label111
            // 
            this.Label111.AutoSize = true;
            this.Label111.BackColor = System.Drawing.Color.White;
            this.Label111.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label111.Location = new System.Drawing.Point(594, 118);
            this.Label111.Name = "Label111";
            this.Label111.Size = new System.Drawing.Size(156, 37);
            this.Label111.TabIndex = 5;
            this.Label111.Text = "TUKUNA";
            // 
            // Label222
            // 
            this.Label222.AutoSize = true;
            this.Label222.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label222.Location = new System.Drawing.Point(594, 174);
            this.Label222.Name = "Label222";
            this.Label222.Size = new System.Drawing.Size(119, 37);
            this.Label222.TabIndex = 6;
            this.Label222.Text = "DOGO";
            this.Label222.Click += new System.EventHandler(this.label2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Label222);
            this.Controls.Add(this.Label111);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Ignacio);
            this.Controls.Add(this.Allen);
            this.Controls.Add(this.lastnamebb);
            this.Controls.Add(this.firstnameTb);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label firstnameTb;
        private System.Windows.Forms.Label lastnamebb;
        private System.Windows.Forms.TextBox Allen;
        private System.Windows.Forms.TextBox Ignacio;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Label111;
        private System.Windows.Forms.Label Label222;
    }
}

