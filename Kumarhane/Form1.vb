Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True
        Timer1.Interval = 1000
        Timer1.Start()
    End Sub
    Private Sub ZarBTN_Click(sender As Object, e As EventArgs) Handles ZarBTN.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next


        Dim Zar As New Zar()
        Zar.Show()
        Me.Hide()

    End Sub

    Private Sub RuletBTN_Click(sender As Object, e As EventArgs) Handles RuletBTN.Click

        For Each child As Form In Me.MdiChildren
            child.Close()
        Next

        Dim rulet As New Rulet()
        rulet.Show()
        Me.Hide()

    End Sub

    Private Sub SlotBTN_Click(sender As Object, e As EventArgs) Handles SlotBTN.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next

        Dim Slot As New Slot()
        Slot.Show()
        Me.Hide()

    End Sub

    Private Sub cikisBTN1_Click(sender As Object, e As EventArgs) Handles cikisBTN1.Click
        Me.Close()
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        SAATLBL.Text = Now.ToString("HH:mm:ss")
    End Sub
End Class
