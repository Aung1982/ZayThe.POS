<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCIOOut
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.lblIn = New System.Windows.Forms.Label()
        Me.lblOut = New System.Windows.Forms.Label()
        Me.lblFix = New System.Windows.Forms.Label()
        Me.btnOut = New System.Windows.Forms.PictureBox()
        Me.btnIn = New System.Windows.Forms.PictureBox()
        Me.btnFix = New System.Windows.Forms.PictureBox()
        CType(Me.btnOut, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnIn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnFix, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblIn
        '
        Me.lblIn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIn.AutoSize = True
        Me.lblIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblIn.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIn.ForeColor = System.Drawing.Color.White
        Me.lblIn.Location = New System.Drawing.Point(938, 17)
        Me.lblIn.Name = "lblIn"
        Me.lblIn.Size = New System.Drawing.Size(85, 26)
        Me.lblIn.TabIndex = 3259
        Me.lblIn.Text = "အခြားဝင်ငွေ"
        '
        'lblOut
        '
        Me.lblOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblOut.AutoSize = True
        Me.lblOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblOut.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOut.ForeColor = System.Drawing.Color.White
        Me.lblOut.Location = New System.Drawing.Point(1038, 17)
        Me.lblOut.Name = "lblOut"
        Me.lblOut.Size = New System.Drawing.Size(99, 26)
        Me.lblOut.TabIndex = 3260
        Me.lblOut.Text = "အခြားထွက်ငွေ"
        '
        'lblFix
        '
        Me.lblFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFix.AutoSize = True
        Me.lblFix.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblFix.Font = New System.Drawing.Font("Pyidaungsu", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFix.ForeColor = System.Drawing.Color.White
        Me.lblFix.Location = New System.Drawing.Point(1143, 17)
        Me.lblFix.Name = "lblFix"
        Me.lblFix.Size = New System.Drawing.Size(133, 26)
        Me.lblFix.TabIndex = 3261
        Me.lblFix.Text = "ပုံသေကုန်ကျစားရိတ်"
        Me.lblFix.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnOut
        '
        Me.btnOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOut.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select_empty
        Me.btnOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOut.Location = New System.Drawing.Point(1051, 46)
        Me.btnOut.Name = "btnOut"
        Me.btnOut.Size = New System.Drawing.Size(75, 11)
        Me.btnOut.TabIndex = 3263
        Me.btnOut.TabStop = False
        '
        'btnIn
        '
        Me.btnIn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnIn.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select
        Me.btnIn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnIn.Location = New System.Drawing.Point(943, 46)
        Me.btnIn.Name = "btnIn"
        Me.btnIn.Size = New System.Drawing.Size(75, 11)
        Me.btnIn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnIn.TabIndex = 3262
        Me.btnIn.TabStop = False
        '
        'btnFix
        '
        Me.btnFix.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFix.BackgroundImage = Global.ZayThe.POS.My.Resources.Resources.sale_select_empty
        Me.btnFix.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFix.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFix.Location = New System.Drawing.Point(1171, 46)
        Me.btnFix.Name = "btnFix"
        Me.btnFix.Size = New System.Drawing.Size(75, 11)
        Me.btnFix.TabIndex = 3264
        Me.btnFix.TabStop = False
        '
        'UCIOOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.btnFix)
        Me.Controls.Add(Me.btnOut)
        Me.Controls.Add(Me.btnIn)
        Me.Controls.Add(Me.lblFix)
        Me.Controls.Add(Me.lblOut)
        Me.Controls.Add(Me.lblIn)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCIOOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.btnOut, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnIn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnFix, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblIn As Label
    Friend WithEvents lblOut As Label
    Friend WithEvents lblFix As Label
    Friend WithEvents btnOut As PictureBox
    Friend WithEvents btnIn As PictureBox
    Friend WithEvents btnFix As PictureBox
End Class
