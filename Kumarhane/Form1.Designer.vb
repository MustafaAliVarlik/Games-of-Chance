<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ZarBTN = New System.Windows.Forms.Button()
        Me.RuletBTN = New System.Windows.Forms.Button()
        Me.SlotBTN = New System.Windows.Forms.Button()
        Me.cikisBTN1 = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SAATLBL = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ZarBTN
        '
        Me.ZarBTN.BackColor = System.Drawing.Color.White
        Me.ZarBTN.Image = CType(resources.GetObject("ZarBTN.Image"), System.Drawing.Image)
        Me.ZarBTN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ZarBTN.Location = New System.Drawing.Point(96, 44)
        Me.ZarBTN.Name = "ZarBTN"
        Me.ZarBTN.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ZarBTN.Size = New System.Drawing.Size(367, 100)
        Me.ZarBTN.TabIndex = 0
        Me.ZarBTN.Text = "Zar Oyunu"
        Me.ZarBTN.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ZarBTN.UseVisualStyleBackColor = False
        '
        'RuletBTN
        '
        Me.RuletBTN.BackColor = System.Drawing.Color.White
        Me.RuletBTN.Image = CType(resources.GetObject("RuletBTN.Image"), System.Drawing.Image)
        Me.RuletBTN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.RuletBTN.Location = New System.Drawing.Point(96, 150)
        Me.RuletBTN.Name = "RuletBTN"
        Me.RuletBTN.Size = New System.Drawing.Size(367, 100)
        Me.RuletBTN.TabIndex = 1
        Me.RuletBTN.Text = "Rulet Oyunu"
        Me.RuletBTN.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.RuletBTN.UseVisualStyleBackColor = False
        '
        'SlotBTN
        '
        Me.SlotBTN.BackColor = System.Drawing.Color.White
        Me.SlotBTN.Image = CType(resources.GetObject("SlotBTN.Image"), System.Drawing.Image)
        Me.SlotBTN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SlotBTN.Location = New System.Drawing.Point(96, 256)
        Me.SlotBTN.Name = "SlotBTN"
        Me.SlotBTN.Size = New System.Drawing.Size(367, 100)
        Me.SlotBTN.TabIndex = 2
        Me.SlotBTN.Text = "Slot Oyunu"
        Me.SlotBTN.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SlotBTN.UseVisualStyleBackColor = False
        '
        'cikisBTN1
        '
        Me.cikisBTN1.Location = New System.Drawing.Point(480, 364)
        Me.cikisBTN1.Name = "cikisBTN1"
        Me.cikisBTN1.Size = New System.Drawing.Size(83, 23)
        Me.cikisBTN1.TabIndex = 9
        Me.cikisBTN1.Text = "Cikis"
        Me.cikisBTN1.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.SAATLBL})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 409)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(589, 22)
        Me.StatusStrip1.TabIndex = 10
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabel1.Text = "MUSTAFA ALI VARLIK"
        '
        'SAATLBL
        '
        Me.SAATLBL.Name = "SAATLBL"
        Me.SAATLBL.Size = New System.Drawing.Size(0, 17)
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(589, 431)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.cikisBTN1)
        Me.Controls.Add(Me.SlotBTN)
        Me.Controls.Add(Me.RuletBTN)
        Me.Controls.Add(Me.ZarBTN)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form1"
        Me.Text = "VARLIK KUMARHANESI"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ZarBTN As Button
    Friend WithEvents RuletBTN As Button
    Friend WithEvents SlotBTN As Button
    Friend WithEvents cikisBTN1 As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents SAATLBL As ToolStripStatusLabel
End Class
