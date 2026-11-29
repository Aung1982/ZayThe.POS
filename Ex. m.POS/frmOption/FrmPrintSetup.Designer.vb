<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPrintSetup
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPrintSetup))
        Me.cboPrinterName = New System.Windows.Forms.ComboBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadLansc = New System.Windows.Forms.RadioButton()
        Me.RadPortrait = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboPrinterName
        '
        Me.cboPrinterName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPrinterName.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.cboPrinterName.FormattingEnabled = True
        Me.cboPrinterName.Location = New System.Drawing.Point(3, 4)
        Me.cboPrinterName.Name = "cboPrinterName"
        Me.cboPrinterName.Size = New System.Drawing.Size(268, 34)
        Me.cboPrinterName.TabIndex = 36
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.Button4.ForeColor = System.Drawing.Color.White
        Me.Button4.Location = New System.Drawing.Point(274, 4)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 33)
        Me.Button4.TabIndex = 35
        Me.Button4.Text = "Save"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadLansc)
        Me.GroupBox1.Controls.Add(Me.RadPortrait)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 64)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(221, 64)
        Me.GroupBox1.TabIndex = 3163
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Orientation"
        Me.GroupBox1.Visible = False
        '
        'RadLansc
        '
        Me.RadLansc.AutoSize = True
        Me.RadLansc.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.RadLansc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadLansc.Location = New System.Drawing.Point(112, 23)
        Me.RadLansc.Name = "RadLansc"
        Me.RadLansc.Size = New System.Drawing.Size(97, 30)
        Me.RadLansc.TabIndex = 3164
        Me.RadLansc.Text = "Landscape"
        Me.RadLansc.UseVisualStyleBackColor = True
        '
        'RadPortrait
        '
        Me.RadPortrait.AutoSize = True
        Me.RadPortrait.Checked = True
        Me.RadPortrait.Font = New System.Drawing.Font("Pyidaungsu", 11.25!)
        Me.RadPortrait.ForeColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.RadPortrait.Location = New System.Drawing.Point(6, 23)
        Me.RadPortrait.Name = "RadPortrait"
        Me.RadPortrait.Size = New System.Drawing.Size(79, 30)
        Me.RadPortrait.TabIndex = 3163
        Me.RadPortrait.TabStop = True
        Me.RadPortrait.Text = "Portrait"
        Me.RadPortrait.UseVisualStyleBackColor = True
        '
        'FrmPrintSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(384, 42)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cboPrinterName)
        Me.Controls.Add(Me.Button4)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPrintSetup"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Printer Name"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cboPrinterName As ComboBox
    Friend WithEvents Button4 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadLansc As RadioButton
    Friend WithEvents RadPortrait As RadioButton
End Class
