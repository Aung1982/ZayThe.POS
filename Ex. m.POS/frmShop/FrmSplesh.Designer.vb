<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSplesh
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSplesh))
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblNet = New System.Windows.Forms.Label()
        Me.NICComboBox = New System.Windows.Forms.ComboBox()
        Me.BandwidthUpdateTimer = New System.Windows.Forms.Timer(Me.components)
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblsf_version = New System.Windows.Forms.Label()
        Me.lblSfVersion = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ProgressBar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ProgressBar1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ProgressBar1.Location = New System.Drawing.Point(0, 338)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(1000, 18)
        Me.ProgressBar1.TabIndex = 4
        '
        'BackgroundWorker1
        '
        Me.BackgroundWorker1.WorkerReportsProgress = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.White
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(5, 320)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(25, 13)
        Me.lblStatus.TabIndex = 3178
        Me.lblStatus.Text = "123"
        '
        'lblNet
        '
        Me.lblNet.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNet.Location = New System.Drawing.Point(642, 314)
        Me.lblNet.Name = "lblNet"
        Me.lblNet.Size = New System.Drawing.Size(354, 23)
        Me.lblNet.TabIndex = 3180
        Me.lblNet.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'NICComboBox
        '
        Me.NICComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NICComboBox.FormattingEnabled = True
        Me.NICComboBox.Location = New System.Drawing.Point(472, 41)
        Me.NICComboBox.Name = "NICComboBox"
        Me.NICComboBox.Size = New System.Drawing.Size(10, 21)
        Me.NICComboBox.TabIndex = 3181
        Me.NICComboBox.Visible = False
        '
        'BandwidthUpdateTimer
        '
        Me.BandwidthUpdateTimer.Enabled = True
        Me.BandwidthUpdateTimer.Interval = 1000
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(126, 231)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(387, 20)
        Me.TextBox1.TabIndex = 3182
        Me.TextBox1.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(197, 271)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 3183
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.starting_Page_pc
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1000, 338)
        Me.PictureBox1.TabIndex = 3177
        Me.PictureBox1.TabStop = False
        '
        'lblsf_version
        '
        Me.lblsf_version.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblsf_version.AutoSize = True
        Me.lblsf_version.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsf_version.ForeColor = System.Drawing.Color.Gray
        Me.lblsf_version.Location = New System.Drawing.Point(955, 6)
        Me.lblsf_version.Name = "lblsf_version"
        Me.lblsf_version.Size = New System.Drawing.Size(35, 16)
        Me.lblsf_version.TabIndex = 3403
        Me.lblsf_version.Text = "1.0.1.0.5"
        '
        'lblSfVersion
        '
        Me.lblSfVersion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSfVersion.AutoSize = True
        Me.lblSfVersion.Font = New System.Drawing.Font("Pyidaungsu", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSfVersion.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblSfVersion.Location = New System.Drawing.Point(3, 217)
        Me.lblSfVersion.Name = "lblSfVersion"
        Me.lblSfVersion.Size = New System.Drawing.Size(52, 16)
        Me.lblSfVersion.TabIndex = 3404
        Me.lblSfVersion.Text = "10-2026 (PC)"
        '
        'FrmSplesh
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1000, 356)
        Me.Controls.Add(Me.lblSfVersion)
        Me.Controls.Add(Me.lblsf_version)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.NICComboBox)
        Me.Controls.Add(Me.lblNet)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.ProgressBar1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSplesh"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSplesh"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblNet As Label
    Friend WithEvents NICComboBox As ComboBox
    Friend WithEvents BandwidthUpdateTimer As Timer
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents lblsf_version As Label
    Friend WithEvents lblSfVersion As Label
End Class
