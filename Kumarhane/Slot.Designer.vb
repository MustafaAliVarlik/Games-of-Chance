<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Slot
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Slot))
        Me.slot1 = New System.Windows.Forms.Label()
        Me.ımageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.slo3 = New System.Windows.Forms.Label()
        Me.slo2 = New System.Windows.Forms.Label()
        Me.cevirtimer = New System.Windows.Forms.Timer(Me.components)
        Me.oynatimer = New System.Windows.Forms.Timer(Me.components)
        Me.SlotBTN = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.KaybetLbl = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.saatlbl = New System.Windows.Forms.ToolStripStatusLabel()
        Me.DonBTN2 = New System.Windows.Forms.Button()
        Me.cikisBTN3 = New System.Windows.Forms.Button()
        Me.saat = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'slot1
        '
        Me.slot1.BackColor = System.Drawing.Color.White
        Me.slot1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.slot1.ImageKey = "kiraz.png"
        Me.slot1.ImageList = Me.ımageList1
        Me.slot1.Location = New System.Drawing.Point(72, 108)
        Me.slot1.Name = "slot1"
        Me.slot1.Size = New System.Drawing.Size(128, 128)
        Me.slot1.TabIndex = 0
        '
        'ımageList1
        '
        Me.ımageList1.ImageStream = CType(resources.GetObject("ımageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ımageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ımageList1.Images.SetKeyName(0, "7.png")
        Me.ımageList1.Images.SetKeyName(1, "cilek.png")
        Me.ımageList1.Images.SetKeyName(2, "Jackpot.png")
        Me.ımageList1.Images.SetKeyName(3, "karpuz.png")
        Me.ımageList1.Images.SetKeyName(4, "kiraz.png")
        Me.ımageList1.Images.SetKeyName(5, "limon.png")
        Me.ımageList1.Images.SetKeyName(6, "muz.png")
        Me.ımageList1.Images.SetKeyName(7, "portakal.png")
        '
        'slo3
        '
        Me.slo3.BackColor = System.Drawing.Color.White
        Me.slo3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.slo3.ImageKey = "7.png"
        Me.slo3.ImageList = Me.ımageList1
        Me.slo3.Location = New System.Drawing.Point(340, 108)
        Me.slo3.Name = "slo3"
        Me.slo3.Size = New System.Drawing.Size(128, 128)
        Me.slo3.TabIndex = 1
        '
        'slo2
        '
        Me.slo2.BackColor = System.Drawing.Color.White
        Me.slo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.slo2.ImageKey = "muz.png"
        Me.slo2.ImageList = Me.ımageList1
        Me.slo2.Location = New System.Drawing.Point(206, 108)
        Me.slo2.Name = "slo2"
        Me.slo2.Size = New System.Drawing.Size(128, 128)
        Me.slo2.TabIndex = 2
        '
        'cevirtimer
        '
        '
        'oynatimer
        '
        '
        'SlotBTN
        '
        Me.SlotBTN.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.SlotBTN.Location = New System.Drawing.Point(72, 293)
        Me.SlotBTN.Name = "SlotBTN"
        Me.SlotBTN.Size = New System.Drawing.Size(396, 76)
        Me.SlotBTN.TabIndex = 3
        Me.SlotBTN.Text = "KAZANMAK ICIN CEVIR"
        Me.SlotBTN.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.KaybetLbl, Me.ToolStripStatusLabel1, Me.saatlbl})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 446)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(553, 22)
        Me.StatusStrip1.TabIndex = 4
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'KaybetLbl
        '
        Me.KaybetLbl.Name = "KaybetLbl"
        Me.KaybetLbl.Size = New System.Drawing.Size(0, 17)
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
        'DonBTN2
        '
        Me.DonBTN2.Location = New System.Drawing.Point(12, 420)
        Me.DonBTN2.Name = "DonBTN2"
        Me.DonBTN2.Size = New System.Drawing.Size(83, 23)
        Me.DonBTN2.TabIndex = 22
        Me.DonBTN2.Text = "<= GERI DON"
        Me.DonBTN2.UseVisualStyleBackColor = True
        '
        'cikisBTN3
        '
        Me.cikisBTN3.Location = New System.Drawing.Point(458, 420)
        Me.cikisBTN3.Name = "cikisBTN3"
        Me.cikisBTN3.Size = New System.Drawing.Size(83, 23)
        Me.cikisBTN3.TabIndex = 23
        Me.cikisBTN3.Text = "Cikis"
        Me.cikisBTN3.UseVisualStyleBackColor = True
        '
        'saat
        '
        '
        'Slot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(553, 468)
        Me.Controls.Add(Me.cikisBTN3)
        Me.Controls.Add(Me.DonBTN2)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.SlotBTN)
        Me.Controls.Add(Me.slo2)
        Me.Controls.Add(Me.slo3)
        Me.Controls.Add(Me.slot1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Slot"
        Me.Text = "Slot"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents slot1 As Label
    Friend WithEvents ımageList1 As ImageList
    Friend WithEvents slo3 As Label
    Friend WithEvents slo2 As Label
    Friend WithEvents cevirtimer As Timer
    Friend WithEvents oynatimer As Timer
    Friend WithEvents SlotBTN As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents KaybetLbl As ToolStripStatusLabel
    Friend WithEvents DonBTN2 As Button
    Friend WithEvents cikisBTN3 As Button
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents saatlbl As ToolStripStatusLabel
    Friend WithEvents saat As Timer
End Class
