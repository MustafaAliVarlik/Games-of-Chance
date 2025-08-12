Public Class Rulet

    Private rotationAngle As Single = 0
    Private originalImage As Image = Nothing
    Private rotatedImage As Image = Nothing


    Private Sub Rulet_load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalImage = Image.FromFile(".png <file>")
        pb1.Image = originalImage
        pb1.SizeMode = PictureBoxSizeMode.AutoSize
        saat.Interval = 1000
        saat.Start()

    End Sub

    Private Sub RotateImage(angle As Single)

            If originalImage Is Nothing Then Exit Sub

            Dim bmp As New Bitmap(originalImage.Width, originalImage.Height)
            bmp.SetResolution(originalImage.HorizontalResolution, originalImage.VerticalResolution)

            Using g As Graphics = Graphics.FromImage(bmp)
            g.TranslateTransform(originalImage.Width / 2, originalImage.Height / 2)
            g.RotateTransform(angle)
            g.TranslateTransform(-originalImage.Width / 2, -originalImage.Height / 2)
            g.DrawImage(originalImage, New Point(0, 0))
        End Using

            rotatedImage = bmp
            pb1.Image = rotatedImage
        End Sub

        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

            Dim zaman1 As New Random
            Dim zaman2 As Integer = zaman1.Next(3000, 5001)
            Timer2.Interval = 20
            Timer1.Interval = zaman2
            Timer1.Start()
            Timer2.Start()


        End Sub
        Private Sub dondur()
        rotationAngle += 9.729
        RotateImage(rotationAngle)
        End Sub

        Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
            dondur()
        End Sub

        Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
            Timer1.Stop()
            Timer2.Stop()
            Dim rast As New Random
            Dim int As Integer

            int = rast.Next(0, 37)
            Label1.Text = int



        If int = 1 Or int = 3 Or int = 5 Or int = 7 Or int = 9 Or int = 12 Or int = 14 Or int = 16 Or int = 18 Or int = 19 Or int = 21 Or
            9 Or int = 23 Or int = 25 Or int = 27 Or int = 32 Or int = 30 Or int = 34 Or int = 36 Then
                Label1.BackColor = Color.Red
                Label1.BorderStyle = BorderStyle.FixedSingle
            End If

        If int = 2 Or int = 4 Or int = 6 Or int = 8 Or int = 10 Or int = 11 Or int = 13 Or int = 15 Or int = 17 Or int = 20 Or int = 22 Or
             int = 24 Or int = 26 Or int = 28 Or int = 29 Or int = 31 Or int = 33 Or int = 35 Then
            Label1.BackColor = Color.Black
            Label1.BorderStyle = BorderStyle.FixedSingle
        End If

        If no0.Checked Then
            If int = 0 Then
                Label1.BackColor = Color.Lime
                Label1.BorderStyle = BorderStyle.FixedSingle
                MessageBox.Show("Tebrikler 37x kazanç sağladınız.", "Bilgi")
            Else
                MessageBox.Show("Bahsi kaybettiniz. Tekrar denemeye ne dersiniz?", "Bilgi")
            End If

        End If

        If int = 3 And no3.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no3.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If

            End If

            'If int = 0 And no0.Checked Then
            '    MessageBox.Show("Tebrikler 36x kazanc sagladiniz.", "Bilgi")
            'Else
            '    If no0.Checked Then
            '        MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
            '    End If
            'End If

            If int = 1 And no1.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no1.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 2 And no2.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no2.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 4 And no4.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no4.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 5 And no5.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no5.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 6 And no6.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no6.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 7 And no7.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no7.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 8 And no8.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no8.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 9 And no9.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no9.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 10 And no10.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no10.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 11 And no11.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no11.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 12 And no12.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no12.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 13 And no13.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no13.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 14 And no14.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no14.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 15 And no15.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no15.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 16 And no16.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no16.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 17 And no17.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no17.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 18 And no18.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no18.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 19 And no19.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no19.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 20 And no20.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no20.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 21 And no21.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no21.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 22 And no22.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no22.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 23 And no23.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no23.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 24 And no24.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no24.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 25 And no25.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no25.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 26 And no26.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no26.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 27 And no27.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no27.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 28 And no28.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no28.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 29 And no29.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no29.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 30 And no30.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no30.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 31 And no31.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no31.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 32 And no32.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no32.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 33 And no33.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no33.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 34 And no34.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no34.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 35 And no35.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no35.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int = 36 And no36.Checked Then
                MessageBox.Show("Tebrikler 35x kazanc sagladiniz.", "Bilgi")
            Else
                If no36.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int >= 1 And int <= 12 And no112.Checked Then
                MessageBox.Show("Tebrikler 3x kazanc sagladiniz.", "Bilgi")
            Else
                If no112.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int >= 13 And int <= 24 And no1324.Checked Then
                MessageBox.Show("Tebrikler 3x kazanc sagladiniz.", "Bilgi")
            Else
                If no1324.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int >= 25 And int <= 36 And no2536.Checked Then
                MessageBox.Show("Tebrikler 3x kazanc sagladiniz.", "Bilgi")
            Else
                If no2536.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

        If (Label1.BackColor = Color.Black) And SiyahRBTN.Checked Then
            MessageBox.Show("Tebrikler 1.7x kazanc sagladiniz.", "Bilgi")
        Else
            If SiyahRBTN.Checked Then
                MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
            End If
        End If

        If (Label1.BackColor = Color.Red) And KirmiziRBTN.Checked Then
                MessageBox.Show("Tebrikler 1.7x kazanc sagladiniz.", "Bilgi")
            Else
                If KirmiziRBTN.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int >= 1 And int <= 18 And NO118.Checked Then
                MessageBox.Show("Tebrikler 2x kazanc sagladiniz.", "Bilgi")
            Else
                If NO118.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If

            If int >= 19 And int <= 36 And no1936.Checked Then
                MessageBox.Show("Tebrikler 2x kazanc sagladiniz.", "Bilgi")
            Else
                If no1936.Checked Then
                    MessageBox.Show("BAHSI KAYBETTINIZ. TEKRAR DENEMEYE NE DERSINIZ?", "Bilgi")
                End If
            End If


    End Sub

    Private Sub DonBTN1_Click(sender As Object, e As EventArgs) Handles DonBTN1.Click
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next
        Dim anasayfa As New Form1()
        anasayfa.Show()
        Me.Hide()
    End Sub

    Private Sub cikisBTN2_Click(sender As Object, e As EventArgs) Handles cikisBTN2.Click
        Me.Close()
        Form1.Close()
    End Sub

    Private Sub Rulet_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        saat.Stop()
    End Sub

    Private Sub saat_Tick(sender As Object, e As EventArgs) Handles saat.Tick
        SAATLBL.Text = Now.ToString("HH:mm:ss")
    End Sub
End Class

