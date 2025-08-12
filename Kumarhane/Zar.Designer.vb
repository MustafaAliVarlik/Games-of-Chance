<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Zar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Zar))
        Me.zarattimer = New System.Windows.Forms.Timer(Me.components)
        Me.oynatimer = New System.Windows.Forms.Timer(Me.components)
        Me.ımageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.cevirBTN = New System.Windows.Forms.Button()
        Me.zar2lbl = New System.Windows.Forms.Label()
        Me.zar1lbl = New System.Windows.Forms.Label()
        Me.SayiGirisTB = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DonBTN = New System.Windows.Forms.Button()
        Me.cikisBTN = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.saatlbl = New System.Windows.Forms.ToolStripStatusLabel()
        Me.saat = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'zarattimer
        '
        '
        'oynatimer
        '
        '
        'ımageList1
        '
        Me.ımageList1.ImageStream = CType(resources.GetObject("ımageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ımageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ımageList1.Images.SetKeyName(0, "zar1.png")
        Me.ımageList1.Images.SetKeyName(1, "zar2.png")
        Me.ımageList1.Images.SetKeyName(2, "zar3.png")
        Me.ımageList1.Images.SetKeyName(3, "zar4.png")
        Me.ımageList1.Images.SetKeyName(4, "zar5.png")
        Me.ımageList1.Images.SetKeyName(5, "zar6.png")
        '
        'cevirBTN
        '
        Me.cevirBTN.Location = New System.Drawing.Point(64, 223)
        Me.cevirBTN.Name = "cevirBTN"
        Me.cevirBTN.Size = New System.Drawing.Size(272, 52)
        Me.cevirBTN.TabIndex = 0
        Me.cevirBTN.Text = "Zar At"
        Me.cevirBTN.UseVisualStyleBackColor = True
        '
        'zar2lbl
        '
        Me.zar2lbl.BackColor = System.Drawing.Color.White
        Me.zar2lbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.zar2lbl.ImageKey = "zar1.png"
        Me.zar2lbl.ImageList = Me.ımageList1
        Me.zar2lbl.Location = New System.Drawing.Point(210, 95)
        Me.zar2lbl.Name = "zar2lbl"
        Me.zar2lbl.Size = New System.Drawing.Size(126, 125)
        Me.zar2lbl.TabIndex = 1
        '
        'zar1lbl
        '
        Me.zar1lbl.BackColor = System.Drawing.Color.White
        Me.zar1lbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.zar1lbl.ImageKey = "zar3.png"
        Me.zar1lbl.ImageList = Me.ımageList1
        Me.zar1lbl.Location = New System.Drawing.Point(64, 95)
        Me.zar1lbl.Name = "zar1lbl"
        Me.zar1lbl.Size = New System.Drawing.Size(126, 125)
        Me.zar1lbl.TabIndex = 2
        '
        'SayiGirisTB
        '
        Me.SayiGirisTB.Location = New System.Drawing.Point(64, 39)
        Me.SayiGirisTB.Multiline = True
        Me.SayiGirisTB.Name = "SayiGirisTB"
        Me.SayiGirisTB.Size = New System.Drawing.Size(90, 30)
        Me.SayiGirisTB.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Sayi Giris"
        '
        'DonBTN
        '
        Me.DonBTN.Location = New System.Drawing.Point(12, 322)
        Me.DonBTN.Name = "DonBTN"
        Me.DonBTN.Size = New System.Drawing.Size(83, 23)
        Me.DonBTN.TabIndex = 6
        Me.DonBTN.Text = "<= GERI DON"
        Me.DonBTN.UseVisualStyleBackColor = True
        '
        'cikisBTN
        '
        Me.cikisBTN.Location = New System.Drawing.Point(308, 322)
        Me.cikisBTN.Name = "cikisBTN"
        Me.cikisBTN.Size = New System.Drawing.Size(83, 23)
        Me.cikisBTN.TabIndex = 8
        Me.cikisBTN.Text = "Cikis"
        Me.cikisBTN.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.saatlbl})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 362)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(409, 22)
        Me.StatusStrip1.TabIndex = 9
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabel1.Text = "MUSTAFA ALI VARLIK"
        '
        'saatlbl
        '
        Me.saatlbl.Name = "saatlbl"
        Me.saatlbl.Size = New System.Drawing.Size(0, 17)
        '
        'saat
        '
        '
        'Zar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(409, 384)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.cikisBTN)
        Me.Controls.Add(Me.DonBTN)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SayiGirisTB)
        Me.Controls.Add(Me.zar1lbl)
        Me.Controls.Add(Me.zar2lbl)
        Me.Controls.Add(Me.cevirBTN)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Zar"
        Me.Text = "Zar"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents zarattimer As Timer
    Friend WithEvents oynatimer As Timer
    Friend WithEvents ımageList1 As ImageList
    Friend WithEvents cevirBTN As Button
    Friend WithEvents zar2lbl As Label
    Friend WithEvents zar1lbl As Label
    Friend WithEvents SayiGirisTB As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DonBTN As Button
    Friend WithEvents cikisBTN As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents saatlbl As ToolStripStatusLabel
    Friend WithEvents saat As Timer
End Class
