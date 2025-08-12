Public Class Slot
    Private Sub SlotBTN_Click(sender As Object, e As EventArgs) Handles SlotBTN.Click
        Dim cevirzaman As New Random
        Dim oynazaman As Integer = cevirzaman.Next(1000, 3001)

        cevirtimer.Interval = 85
        oynatimer.Interval = oynazaman
        cevirtimer.Start()
        oynatimer.Start()
    End Sub

    Private Sub Cevir()
        Dim lbl1, lbl2, lbl3 As Short
        Dim rast As New Random
        lbl1 = rast.Next(0, 7)
        lbl2 = rast.Next(0, 7)
        lbl3 = rast.Next(0, 7)

        slot1.ImageIndex = lbl1
        slot1.Tag = lbl1 + 1

        slo2.ImageIndex = lbl2
        slo2.Tag = lbl2 + 1

        slo3.ImageIndex = lbl3
        slo3.Tag = lbl3 + 1

    End Sub

    Private Sub cevirtimer_Tick(sender As Object, e As EventArgs) Handles cevirtimer.Tick
        Cevir()
    End Sub

    Private Sub oynatimer_Tick(sender As Object, e As EventArgs) Handles oynatimer.Tick
        oynatimer.Stop()
        cevirtimer.Stop()

        If slot1.Tag = slo2.Tag Or slo2.Tag = slo3.Tag Or slot1.Tag = slo3.Tag Then
            KaybetLbl.Text = Nothing
            MessageBox.Show("Tebrikler 2x kazandiniz.", "BILGI")
        ElseIf slot1.Tag = slo2.Tag And slo2.Tag = slo3.Tag Then
            KaybetLbl.Text = Nothing
            MessageBox.Show("Tebrikler vurgun yaptiniz.", "BILGI")
        Else
            KaybetLbl.Text = "Uzgunum kaybettiniz. Tekrar denemeye ne dersiniz?"
        End If
    End Sub

    Private Sub DonBTN2_Click(sender As Object, e As EventArgs) Handles DonBTN2.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next

        Dim anasayfa As New Form1()
        anasayfa.Show()
        Me.Hide()
    End Sub

    Private Sub cikisBTN3_Click(sender As Object, e As EventArgs) Handles cikisBTN3.Click
        Me.Close()
        Form1.Close()
    End Sub

    Private Sub saat_Tick(sender As Object, e As EventArgs) Handles saat.Tick
        saatlbl.Text = Now.ToString("HH:mm:ss")
    End Sub

    Private Sub Slot_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        saat.Stop()
    End Sub

    Private Sub Slot_Load(sender As Object, e As EventArgs) Handles Me.Load
        saat.Interval = 1000
        saat.Start()
    End Sub
End Class