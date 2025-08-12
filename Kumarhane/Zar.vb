Public Class Zar
    Private sayac As Integer

    Private Sub cevirBTN_Click(sender As Object, e As EventArgs) Handles cevirBTN.Click
        Dim kullaniciSayi As Integer
        If Not Integer.TryParse(SayiGirisTB.Text, kullaniciSayi) OrElse kullaniciSayi < 2 OrElse kullaniciSayi > 12 Then
            MessageBox.Show("Lütfen 2 ile 12 arasında geçerli bir sayı giriniz.")
            Return
        End If

        sayac += 1
        Dim oyna As New Random
        Dim zaman As Integer = oyna.Next(1000, 3001)

        zarattimer.Interval = 50
        oynatimer.Interval = zaman
        zarattimer.Start()
        oynatimer.Start()

    End Sub

    Private Sub ZarAt()
        Dim zar1, zar2 As Short
        Dim rastgele As New Random
        zar1 = rastgele.Next(0, 6)
        zar2 = rastgele.Next(0, 6)
        zar1lbl.ImageIndex = zar1
        zar1lbl.Tag = zar1 + 1
        zar2lbl.ImageIndex = zar2
        zar2lbl.Tag = zar2 + 1

    End Sub

    Private Sub zarattimer_Tick(sender As Object, e As EventArgs) Handles zarattimer.Tick
        ZarAt()
    End Sub

    Private Sub oynatimer_Tick(sender As Object, e As EventArgs) Handles oynatimer.Tick
        zarattimer.Stop()
        oynatimer.Stop()
        Dim kullaniciSayi As Integer
        kullaniciSayi = SayiGirisTB.Text
        Dim zar1Deger As Integer = Convert.ToInt32(zar1lbl.Tag)
        Dim zar2Deger As Integer = Convert.ToInt32(zar2lbl.Tag)
        Dim toplam As Integer = zar1Deger + zar2Deger

        If sayac <= 3 And kullaniciSayi = toplam Then
            MessageBox.Show("Tebrikler! Doğru tahmin. " & sayac & " Denemede buldunuz")
            sayac = 0
        ElseIf sayac >= 3 And kullaniciSayi <> toplam Then
            MessageBox.Show("Üzgünüm, yanlış tahmin.")
            sayac = 0
        End If
    End Sub

    Private Sub DonBTN_Click(sender As Object, e As EventArgs) Handles DonBTN.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next


        Dim anasayfa As New Form1()
        anasayfa.Show()
        Me.Hide()
    End Sub

    Private Sub cikisBTN_Click(sender As Object, e As EventArgs) Handles cikisBTN.Click
        Me.Close()
        Form1.Close()
    End Sub

    Private Sub Zar_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        saat.Stop()
    End Sub

    Private Sub saat_Tick(sender As Object, e As EventArgs) Handles saat.Tick
        saatlbl.Text = Now.ToString("HH:mm:ss")
    End Sub

    Private Sub Zar_Load(sender As Object, e As EventArgs) Handles Me.Load
        saat.Interval = 1000
        saat.Start()
    End Sub
End Class