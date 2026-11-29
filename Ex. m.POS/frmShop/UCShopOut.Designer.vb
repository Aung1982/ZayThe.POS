<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCShopOut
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
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.picInfo = New System.Windows.Forms.PictureBox()
        CType(Me.picInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblInfo
        '
        Me.lblInfo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblInfo.Font = New System.Drawing.Font("Pyidaungsu", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfo.ForeColor = System.Drawing.Color.Yellow
        Me.lblInfo.Location = New System.Drawing.Point(179, 41)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(60, 10)
        Me.lblInfo.TabIndex = 3371
        Me.lblInfo.Text = "ပြင်ဦးလွင်သည် ယခင်က မေမြို့ဟု လူသိများသော မြန်မာနိုင်ငံတွင် ပန်းများပွင့်ပြီး လှပ" &
    "သောမြို့ဖြစ်သည်။ ချိုမြိန်သာယာပြီး လန်းဆန်းအေးမြသောလေသည် အထူးသဖြင့် နွေရာသီအားလပ" &
    "်ရက်အတွက် ခရီးသွားများကို ဆွဲဆောင်သည်။ "
        Me.lblInfo.Visible = False
        '
        'picInfo
        '
        Me.picInfo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.picInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picInfo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picInfo.Location = New System.Drawing.Point(0, 0)
        Me.picInfo.Name = "picInfo"
        Me.picInfo.Size = New System.Drawing.Size(1280, 65)
        Me.picInfo.TabIndex = 3372
        Me.picInfo.TabStop = False
        '
        'UCShopOut
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Controls.Add(Me.picInfo)
        Me.Controls.Add(Me.lblInfo)
        Me.Font = New System.Drawing.Font("Pyidaungsu", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.Name = "UCShopOut"
        Me.Size = New System.Drawing.Size(1280, 65)
        CType(Me.picInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblInfo As Label
    Friend WithEvents picInfo As PictureBox
End Class
