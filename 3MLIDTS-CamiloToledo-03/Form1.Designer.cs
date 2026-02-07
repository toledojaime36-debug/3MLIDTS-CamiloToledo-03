namespace _3MLIDTS_CamiloToledo_03
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnborrar = new System.Windows.Forms.Button();
            this.gbtemperatura = new System.Windows.Forms.GroupBox();
            this.rbcelcius = new System.Windows.Forms.RadioButton();
            this.rbkelvin = new System.Windows.Forms.RadioButton();
            this.rbfarenheith = new System.Windows.Forms.RadioButton();
            this.lblcelcius = new System.Windows.Forms.Label();
            this.lblkelvin = new System.Windows.Forms.Label();
            this.lblfarenheith = new System.Windows.Forms.Label();
            this.txtcelcius = new System.Windows.Forms.TextBox();
            this.txtkelvin = new System.Windows.Forms.TextBox();
            this.txtfarenheith = new System.Windows.Forms.TextBox();
            this.gbtemperatura.SuspendLayout();
            this.SuspendLayout();
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(273, 308);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(75, 23);
            this.btncalcular.TabIndex = 0;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnborrar
            // 
            this.btnborrar.Location = new System.Drawing.Point(395, 308);
            this.btnborrar.Name = "btnborrar";
            this.btnborrar.Size = new System.Drawing.Size(75, 23);
            this.btnborrar.TabIndex = 1;
            this.btnborrar.Text = "Borrar";
            this.btnborrar.UseVisualStyleBackColor = true;
            this.btnborrar.Click += new System.EventHandler(this.btnborrar_Click);
            // 
            // gbtemperatura
            // 
            this.gbtemperatura.Controls.Add(this.rbkelvin);
            this.gbtemperatura.Controls.Add(this.rbcelcius);
            this.gbtemperatura.Location = new System.Drawing.Point(214, 214);
            this.gbtemperatura.Name = "gbtemperatura";
            this.gbtemperatura.Size = new System.Drawing.Size(325, 88);
            this.gbtemperatura.TabIndex = 2;
            this.gbtemperatura.TabStop = false;
            this.gbtemperatura.Text = "Seleccione la Temperatura a Ingresar";
            // 
            // rbcelcius
            // 
            this.rbcelcius.AutoSize = true;
            this.rbcelcius.Location = new System.Drawing.Point(7, 39);
            this.rbcelcius.Name = "rbcelcius";
            this.rbcelcius.Size = new System.Drawing.Size(70, 20);
            this.rbcelcius.TabIndex = 0;
            this.rbcelcius.TabStop = true;
            this.rbcelcius.Text = "celcius";
            this.rbcelcius.UseVisualStyleBackColor = false;
            // 
            // rbkelvin
            // 
            this.rbkelvin.AutoSize = true;
            this.rbkelvin.Location = new System.Drawing.Point(116, 39);
            this.rbkelvin.Name = "rbkelvin";
            this.rbkelvin.Size = new System.Drawing.Size(63, 20);
            this.rbkelvin.TabIndex = 1;
            this.rbkelvin.TabStop = true;
            this.rbkelvin.Text = "kelvin";
            this.rbkelvin.UseVisualStyleBackColor = true;
            // 
            // rbfarenheith
            // 
            this.rbfarenheith.AutoSize = true;
            this.rbfarenheith.Location = new System.Drawing.Point(439, 253);
            this.rbfarenheith.Name = "rbfarenheith";
            this.rbfarenheith.Size = new System.Drawing.Size(86, 20);
            this.rbfarenheith.TabIndex = 2;
            this.rbfarenheith.TabStop = true;
            this.rbfarenheith.Text = "farenheith";
            this.rbfarenheith.UseVisualStyleBackColor = true;
            // 
            // lblcelcius
            // 
            this.lblcelcius.AutoSize = true;
            this.lblcelcius.Location = new System.Drawing.Point(80, 88);
            this.lblcelcius.Name = "lblcelcius";
            this.lblcelcius.Size = new System.Drawing.Size(132, 16);
            this.lblcelcius.TabIndex = 3;
            this.lblcelcius.Text = "Temperatura Celcius";
            // 
            // lblkelvin
            // 
            this.lblkelvin.AutoSize = true;
            this.lblkelvin.Location = new System.Drawing.Point(80, 128);
            this.lblkelvin.Name = "lblkelvin";
            this.lblkelvin.Size = new System.Drawing.Size(124, 16);
            this.lblkelvin.TabIndex = 4;
            this.lblkelvin.Text = "Temperatura Kelvin";
            // 
            // lblfarenheith
            // 
            this.lblfarenheith.AutoSize = true;
            this.lblfarenheith.Location = new System.Drawing.Point(80, 169);
            this.lblfarenheith.Name = "lblfarenheith";
            this.lblfarenheith.Size = new System.Drawing.Size(151, 16);
            this.lblfarenheith.TabIndex = 5;
            this.lblfarenheith.Text = "Temperatura Farenheith";
            // 
            // txtcelcius
            // 
            this.txtcelcius.Location = new System.Drawing.Point(237, 82);
            this.txtcelcius.Name = "txtcelcius";
            this.txtcelcius.Size = new System.Drawing.Size(239, 22);
            this.txtcelcius.TabIndex = 6;
            // 
            // txtkelvin
            // 
            this.txtkelvin.Location = new System.Drawing.Point(237, 128);
            this.txtkelvin.Name = "txtkelvin";
            this.txtkelvin.Size = new System.Drawing.Size(239, 22);
            this.txtkelvin.TabIndex = 7;
            // 
            // txtfarenheith
            // 
            this.txtfarenheith.Location = new System.Drawing.Point(237, 166);
            this.txtfarenheith.Name = "txtfarenheith";
            this.txtfarenheith.Size = new System.Drawing.Size(239, 22);
            this.txtfarenheith.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtfarenheith);
            this.Controls.Add(this.txtkelvin);
            this.Controls.Add(this.txtcelcius);
            this.Controls.Add(this.lblfarenheith);
            this.Controls.Add(this.lblkelvin);
            this.Controls.Add(this.lblcelcius);
            this.Controls.Add(this.rbfarenheith);
            this.Controls.Add(this.gbtemperatura);
            this.Controls.Add(this.btnborrar);
            this.Controls.Add(this.btncalcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbtemperatura.ResumeLayout(false);
            this.gbtemperatura.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnborrar;
        private System.Windows.Forms.GroupBox gbtemperatura;
        private System.Windows.Forms.RadioButton rbkelvin;
        private System.Windows.Forms.RadioButton rbcelcius;
        private System.Windows.Forms.RadioButton rbfarenheith;
        private System.Windows.Forms.Label lblcelcius;
        private System.Windows.Forms.Label lblkelvin;
        private System.Windows.Forms.Label lblfarenheith;
        private System.Windows.Forms.TextBox txtcelcius;
        private System.Windows.Forms.TextBox txtkelvin;
        private System.Windows.Forms.TextBox txtfarenheith;
    }
}

