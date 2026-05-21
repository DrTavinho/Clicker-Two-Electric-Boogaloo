Public Class Form1

    Structure Compravel

        Dim Quant As Integer
        Dim Multi As Decimal
        Dim Multi2 As Decimal
        Dim Speed As Integer
        Dim Preco As Decimal
        Dim Total As Decimal
        Dim Upg1 As Decimal
        Dim Upg2 As Decimal
        Dim Upg3 As Decimal

    End Structure

    Dim Fazenda As Compravel
    Dim Ferreiro As Compravel
    Dim Taberna As Compravel
    Dim Torre As Compravel
    Dim Catedral As Compravel
    Dim Castelo As Compravel
    Dim Portal As Compravel
    Dim Salao As Compravel
    Dim Mouse As Compravel

    Dim Money As Decimal
    Dim Anjos As Integer
    Dim TotalMoney As Decimal
    Dim ProxAnjos As Decimal = 50000
    Dim TempAnjos As Integer
    Dim MultiAnjo As Decimal

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Fazenda.
        'Ferreiro.
        'Taberna.
        'Torre.
        'Catedral.
        'Castelo.
        'Portal.
        'Salao.

        Panel_Main.Visible = True
        Panel_Menu2.Visible = False
        Panel_Menu3.Visible = False
        Panel_Confirm.Visible = False

        lblBuyQuant.Visible = False
        txbBuyQuant.Visible = False

        picCursor1.Visible = False
        picCursor2.Visible = False
        picCursor3.Visible = False
        picCursor4.Visible = False

        lblProd.Text = "0,00/m"

        Money = 0
        Money2 = 0
        TotalMoney = 0
        TempAnjos = 0
        ClickersCount = 0
        Pagina = 0

        Fazenda.Quant = 0
        Ferreiro.Quant = 0
        Taberna.Quant = 0
        Torre.Quant = 0
        Catedral.Quant = 0
        Castelo.Quant = 0
        Portal.Quant = 0
        Salao.Quant = 0
        Mouse.Quant = 0

        Fazenda.Speed = 0
        Ferreiro.Speed = 0
        Taberna.Speed = 0
        Torre.Speed = 0
        Catedral.Speed = 0
        Castelo.Speed = 0
        Portal.Speed = 0
        Salao.Speed = 0
        Mouse.Speed = 0

        Fazenda.Upg1 = 10 * 3.5
        Ferreiro.Upg1 = 125 * 3.5
        Taberna.Upg1 = 600 * 3.5
        Torre.Upg1 = 1800 * 3
        Catedral.Upg1 = 5600 * 3
        Castelo.Upg1 = 38000 * 2.5
        Portal.Upg1 = 450000 * 2.5
        Salao.Upg1 = 7300000 * 2.5
        Mouse.Upg1 = 250 * 3.5

        Fazenda.Upg2 = 10 * 4.5
        Ferreiro.Upg2 = 125 * 4.5
        Taberna.Upg2 = 600 * 4.5
        Torre.Upg2 = 1800 * 4
        Catedral.Upg2 = 5600 * 4
        Castelo.Upg2 = 38000 * 3.5
        Portal.Upg2 = 450000 * 3.5
        Salao.Upg2 = 7300000 * 3.2
        Mouse.Upg2 = 250 * 4.5

        Fazenda.Upg3 = 10 * 3.5
        Ferreiro.Upg3 = 125 * 3.5
        Taberna.Upg3 = 600 * 3.5
        Torre.Upg3 = 1800 * 3
        Catedral.Upg3 = 5600 * 3
        Castelo.Upg3 = 38000 * 2.5
        Portal.Upg3 = 450000 * 2.5
        Salao.Upg3 = 7300000 * 2
        Mouse.Upg3 = 230000

        Fazenda.Preco = 10
        Ferreiro.Preco = 125
        Taberna.Preco = 600
        Torre.Preco = 1800
        Catedral.Preco = 5600
        Castelo.Preco = 38000
        Portal.Preco = 450000
        Salao.Preco = 7300000
        Mouse.Preco = 250

        Fazenda.Multi = 1
        Ferreiro.Multi = 1
        Taberna.Multi = 1
        Torre.Multi = 1
        Catedral.Multi = 1
        Castelo.Multi = 1
        Portal.Multi = 1
        Salao.Multi = 1
        Mouse.Multi = 1

        Fazenda.Multi2 = 1
        Ferreiro.Multi2 = 1
        Taberna.Multi2 = 1
        Torre.Multi2 = 1
        Catedral.Multi2 = 1
        Castelo.Multi2 = 1
        Portal.Multi2 = 1
        Salao.Multi2 = 1
        Mouse.Multi2 = 1

        Timer_Faz.Stop()
        Timer_Fer.Stop()
        Timer_Tab.Stop()
        Timer_Tor.Stop()
        Timer_Cat.Stop()
        Timer_Cas.Stop()
        Timer_Por.Stop()
        Timer_Sal.Stop()
        Timer_Click1.Stop()
        Timer_Click2.Stop()
        Timer_Click3.Stop()
        Timer_Click4.Stop()

        pgbFaz.Value = pgbFaz.Minimum
        pgbFer.Value = pgbFer.Minimum
        pgbTab.Value = pgbTab.Minimum
        pgbTor.Value = pgbTor.Minimum
        pgbCat.Value = pgbCat.Minimum
        pgbCas.Value = pgbCas.Minimum
        pgbPor.Value = pgbPor.Minimum
        pgbSal.Value = pgbSal.Minimum
        pgbClicker1.Value = pgbClicker1.Minimum
        pgbClicker2.Value = pgbClicker2.Minimum
        pgbClicker3.Value = pgbClicker3.Minimum
        pgbClicker4.Value = pgbClicker4.Minimum

        AtualizarMelhoria(Pagina)

    End Sub

    Private Sub picCookie_Click(sender As Object, e As EventArgs) Handles picCookie.Click
        Money += 1 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
        TotalMoney += 1 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
        lblMoney.Text = "$" & String.Format("{0:n2}", Money)
        picCookie.Left = 28
        picCookie.Left += Math.Ceiling(Rnd() * 6) - 3
    End Sub

    Private Sub picCookie_DoubleClick(sender As Object, e As EventArgs) Handles picCookie.DoubleClick
        Money += 1 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
        TotalMoney += 1 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
        lblMoney.Text = "$" & String.Format("{0:n2}", Money)
        picCookie.Left = 28
        picCookie.Left += Math.Ceiling(Rnd() * 6) - 3
    End Sub

    Dim ProxAnjosDisplay As Decimal
    Private Sub Timer_Update_Tick(sender As Object, e As EventArgs) Handles Timer_Update.Tick

        MultiAnjo = 1 + (Anjos * 0.01)

        Money += (
            Fazenda.Total + Ferreiro.Total +
            Taberna.Total + Torre.Total + Catedral.Total +
            Castelo.Total + Portal.Total + Salao.Total
            )

        TotalMoney += (
            Fazenda.Total + Ferreiro.Total +
            Taberna.Total + Torre.Total + Catedral.Total +
            Castelo.Total + Portal.Total + Salao.Total
            )

        If TotalMoney >= ProxAnjos Then
            TempAnjos += 1
            TotalMoney = TotalMoney - ProxAnjos
            Money2 = Money2 - ProxAnjos
            ProxAnjos = ProxAnjos ^ 1.005
        End If

        Fazenda.Total = 0
        Ferreiro.Total = 0
        Taberna.Total = 0
        Torre.Total = 0
        Catedral.Total = 0
        Castelo.Total = 0
        Portal.Total = 0
        Salao.Total = 0

        ProxAnjosDisplay = ProxAnjos - TotalMoney

        lblMoney.Text = "$" & String.Format("{0:n2}", Money)
        lblAnjosAtivos.Text = "Anjos: " & Anjos
        lblTotalMoney.Text = "Produção Total:    $" & String.Format("{0:n2}", TotalMoney)
        lblProxAnjo.Text = "Próximo Anjo Em: $" & String.Format("{0:n2}", ProxAnjosDisplay)
        lblAnjosAReceber.Text = "Sacrifique e Receba " & TempAnjos & " Anjos"
        lblAnjoQuant.Text = "Você receberá " & CStr(TempAnjos) & " Anjos"

        lblFazPreco.Text = "Preço: $" & String.Format("{0:n2}", Fazenda.Preco)
        lblFerPreco.Text = "Preço: $" & String.Format("{0:n2}", Ferreiro.Preco)
        lblTabPreco.Text = "Preço: $" & String.Format("{0:n2}", Taberna.Preco)
        lblTorPreco.Text = "Preço: $" & String.Format("{0:n2}", Torre.Preco)
        lblCatPreco.Text = "Preço: $" & String.Format("{0:n2}", Catedral.Preco)
        lblCasPreco.Text = "Preço: $" & String.Format("{0:n2}", Castelo.Preco)
        lblPorPreco.Text = "Preço: $" & String.Format("{0:n2}", Portal.Preco)
        lblSalPreco.Text = "Preço: $" & String.Format("{0:n2}", Salao.Preco)

        lblFazQuant.Text = "Quantidade: " & CStr(Fazenda.Quant)
        lblFerQuant.Text = "Quantidade: " & CStr(Ferreiro.Quant)
        lblTabQuant.Text = "Quantidade: " & CStr(Taberna.Quant)
        lblTorQuant.Text = "Quantidade: " & CStr(Torre.Quant)
        lblCatQuant.Text = "Quantidade: " & CStr(Catedral.Quant)
        lblCasQuant.Text = "Quantidade: " & CStr(Castelo.Quant)
        lblPorQuant.Text = "Quantidade: " & CStr(Portal.Quant)
        lblSalQuant.Text = "Quantidade: " & CStr(Salao.Quant)

        lblFazProd.Text = "Produz: $" & String.Format("{0:n2}", Fazenda.Quant * MultiAnjo * (Fazenda.Multi * Fazenda.Multi2 * 3))
        lblFerProd.Text = "Produz: $" & String.Format("{0:n2}", Ferreiro.Quant * MultiAnjo * (Ferreiro.Multi * Ferreiro.Multi2 * 8))
        lblTabProd.Text = "Produz: $" & String.Format("{0:n2}", Taberna.Quant * MultiAnjo * (Taberna.Multi * Taberna.Multi2 * 26))
        lblTorProd.Text = "Produz: $" & String.Format("{0:n2}", Torre.Quant * MultiAnjo * (Torre.Multi * Torre.Multi2 * 84))
        lblCatProd.Text = "Produz: $" & String.Format("{0:n2}", Catedral.Quant * MultiAnjo * (Catedral.Multi * Catedral.Multi2 * 260))
        lblCasProd.Text = "Produz: $" & String.Format("{0:n2}", Castelo.Quant * MultiAnjo * (Castelo.Multi * Castelo.Multi2 * 840))
        lblPorProd.Text = "Produz: $" & String.Format("{0:n2}", Portal.Quant * MultiAnjo * (Portal.Multi * Portal.Multi2 * 2400))
        lblSalProd.Text = "Produz: $" & String.Format("{0:n2}", Salao.Quant * MultiAnjo * (Salao.Multi * Salao.Multi2 * 12400))

        If Money >= Fazenda.Preco Then
            btnCfaz.Visible = True
        Else
            btnCfaz.Visible = False
        End If

        If Money >= Ferreiro.Preco Then
            btnCfer.Visible = True
        Else
            btnCfer.Visible = False
        End If

        If Money >= Taberna.Preco Then
            btnCTab.Visible = True
        Else
            btnCTab.Visible = False
        End If

        If Money >= Torre.Preco Then
            btnCtor.Visible = True
        Else
            btnCtor.Visible = False
        End If

        If Money >= Catedral.Preco Then
            btnCcat.Visible = True
        Else
            btnCcat.Visible = False
        End If

        If Money >= Castelo.Preco Then
            btnCcas.Visible = True
        Else
            btnCcas.Visible = False
        End If

        If Money >= Portal.Preco Then
            btnCpor.Visible = True
        Else
            btnCpor.Visible = False
        End If

        If Money >= Salao.Preco Then
            btnCsal.Visible = True
        Else
            btnCsal.Visible = False
        End If

    End Sub

    Private Sub btnCfaz_Click(sender As Object, e As EventArgs) Handles btnCfaz.Click
        If Money >= Fazenda.Preco Then
            Fazenda.Quant += 1
            Money = Money - Fazenda.Preco
            Fazenda.Preco = Fazenda.Preco * 1.155
            If Fazenda.Quant = 1 Then Timer_Faz.Start()

        End If
    End Sub

    Private Sub btnCfer_Click(sender As Object, e As EventArgs) Handles btnCfer.Click
        If Money >= Ferreiro.Preco Then
            Ferreiro.Quant += 1
            Money = Money - Ferreiro.Preco
            Ferreiro.Preco = Ferreiro.Preco * 1.155
            If Ferreiro.Quant = 1 Then Timer_Fer.Start()
        End If
    End Sub

    Private Sub btnCTab_Click(sender As Object, e As EventArgs) Handles btnCTab.Click
        If Money >= Taberna.Preco Then
            Taberna.Quant += 1
            Money = Money - Taberna.Preco
            Taberna.Preco = Taberna.Preco * 1.155
            If Taberna.Quant = 1 Then Timer_Tab.Start()
        End If
    End Sub

    Private Sub btnCtor_Click(sender As Object, e As EventArgs) Handles btnCtor.Click
        If Money >= Torre.Preco Then
            Torre.Quant += 1
            Money = Money - Torre.Preco
            Torre.Preco = Torre.Preco * 1.155
            If Torre.Quant = 1 Then Timer_Tor.Start()
        End If
    End Sub

    Private Sub btnCcat_Click(sender As Object, e As EventArgs) Handles btnCcat.Click
        If Money >= Catedral.Preco Then
            Catedral.Quant += 1
            Money = Money - Catedral.Preco
            Catedral.Preco = Catedral.Preco * 1.165
            If Catedral.Quant = 1 Then Timer_Cat.Start()
        End If
    End Sub

    Private Sub btnCcas_Click(sender As Object, e As EventArgs) Handles btnCcas.Click
        If Money >= Castelo.Preco Then
            Castelo.Quant += 1
            Money = Money - Castelo.Preco
            Castelo.Preco = Castelo.Preco * 1.165
            If Castelo.Quant = 1 Then Timer_Cas.Start()
        End If
    End Sub

    Private Sub btnCpor_Click(sender As Object, e As EventArgs) Handles btnCpor.Click
        If Money >= Portal.Preco Then
            Portal.Quant += 1
            Money = Money - Portal.Preco
            Portal.Preco = Portal.Preco * 1.175
            If Portal.Quant = 1 Then Timer_Por.Start()
        End If
    End Sub

    Private Sub btnCsal_Click(sender As Object, e As EventArgs) Handles btnCsal.Click
        If Money >= Salao.Preco Then
            Salao.Quant += 1
            Money = Money - Salao.Preco
            Salao.Preco = Salao.Preco * 1.185
            If Salao.Quant = 1 Then Timer_Sal.Start()
        End If
    End Sub

    Private Sub Timer_Faz_Tick(sender As Object, e As EventArgs) Handles Timer_Faz.Tick

        If pgbFaz.Value = pgbFaz.Maximum Then
            pgbFaz.Value -= pgbFaz.Maximum
            Fazenda.Total += Fazenda.Quant * MultiAnjo * (Fazenda.Multi * Fazenda.Multi2 * 3)
        End If

        pgbFaz.Increment(25 + Fazenda.Speed)
    End Sub

    Private Sub Timer_Fer_Tick(sender As Object, e As EventArgs) Handles Timer_Fer.Tick

        If pgbFer.Value = pgbFer.Maximum Then
            pgbFer.Value -= pgbFer.Maximum
            Ferreiro.Total += Ferreiro.Quant * MultiAnjo * (Ferreiro.Multi * Ferreiro.Multi2 * 8)
        End If

        pgbFer.Increment(23 + Ferreiro.Speed)
    End Sub

    Private Sub Timer_Tab_Tick(sender As Object, e As EventArgs) Handles Timer_Tab.Tick

        If pgbTab.Value = pgbTab.Maximum Then
            pgbTab.Value -= pgbTab.Maximum
            Taberna.Total += Taberna.Quant * MultiAnjo * (Taberna.Multi * Taberna.Multi2 * 26)
        End If

        pgbTab.Increment(21 + Taberna.Speed)
    End Sub

    Private Sub Timer_Tor_Tick(sender As Object, e As EventArgs) Handles Timer_Tor.Tick

        If pgbTor.Value = pgbTor.Maximum Then
            pgbTor.Value -= pgbTor.Maximum
            Torre.Total += Torre.Quant * MultiAnjo * (Torre.Multi * Torre.Multi2 * 84)
        End If

        pgbTor.Increment(19 + Torre.Speed)
    End Sub

    Private Sub Timer_Cat_Tick(sender As Object, e As EventArgs) Handles Timer_Cat.Tick

        If pgbCat.Value = pgbCat.Maximum Then
            pgbCat.Value -= pgbCat.Maximum
            Catedral.Total += Catedral.Quant * MultiAnjo * (Catedral.Multi * Catedral.Multi2 * 260)
        End If

        pgbCat.Increment(18 + Catedral.Speed)
    End Sub

    Private Sub Timer_Cas_Tick(sender As Object, e As EventArgs) Handles Timer_Cas.Tick

        If pgbCas.Value = pgbCas.Maximum Then
            pgbCas.Value -= pgbCas.Maximum
            Castelo.Total += Castelo.Quant * MultiAnjo * (Castelo.Multi * Castelo.Multi2 * 840)
        End If

        pgbCas.Increment(17 + Castelo.Speed)
    End Sub

    Private Sub Timer_Por_Tick(sender As Object, e As EventArgs) Handles Timer_Por.Tick

        If pgbPor.Value = pgbPor.Maximum Then
            pgbPor.Value -= pgbPor.Maximum
            Portal.Total += Portal.Quant * MultiAnjo * (Portal.Multi * Portal.Multi2 * 2400)
        End If

        pgbPor.Increment(16 + Portal.Speed)
    End Sub

    Private Sub Timer_Sal_Tick(sender As Object, e As EventArgs) Handles Timer_Sal.Tick

        If pgbSal.Value = pgbSal.Maximum Then
            pgbSal.Value -= pgbSal.Maximum
            Salao.Total += Salao.Quant * MultiAnjo * (Salao.Multi * Salao.Multi2 * 12400)
        End If

        pgbSal.Increment(9 + Salao.Speed)
    End Sub

    Dim Money2 As Decimal
    Private Sub Timer_Prod_Tick(sender As Object, e As EventArgs) Handles Timer_Prod.Tick
        Money2 = TotalMoney - Money2
        If Money2 < 0 Then Money2 = 0

        lblProd.Text = String.Format("{0:n2}", Money2) & "/m"
        Money2 = TotalMoney
    End Sub

    Dim x As Double
    Private Sub Timer_CookieAnim_Tick(sender As Object, e As EventArgs) Handles Timer_CookieAnim.Tick
        x += 0.6

        picCookie.Top = (Math.Sin(x)) + 150

        If x >= (2 * 3.14) Then x = 0

        picCookie.Left = 28

    End Sub

    Private Sub btnMenu1_Click(sender As Object, e As EventArgs) Handles btnMenu1.Click
        Panel_Main.Visible = True
        Panel_Menu2.Visible = False
        Panel_Menu3.Visible = False
        Panel_Confirm.Visible = False
    End Sub

    Private Sub btnMenu2_Click(sender As Object, e As EventArgs) Handles btnMenu2.Click
        Panel_Main.Visible = False
        Panel_Menu2.Visible = True
        Panel_Menu3.Visible = False
        Panel_Confirm.Visible = False
    End Sub

    Private Sub btnMenu3_Click(sender As Object, e As EventArgs) Handles btnMenu3.Click
        Panel_Main.Visible = False
        Panel_Menu2.Visible = False
        Panel_Menu3.Visible = True
        Panel_Confirm.Visible = False

        AtualizarMelhoria(Pagina)
    End Sub

    Private Sub txbBuyQuant_KeyPress(sender As Object, e As EventArgs) Handles txbBuyQuant.KeyPress
        NumberOnly(e)
    End Sub

    Public Sub NumberOnly(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If (Asc(e.KeyChar) >= 48 And Asc(e.KeyChar) <= 57) Or Asc(e.KeyChar) = 8 Then
            ' Deixar vazio
        Else
            e.Handled = True
        End If
    End Sub

    Dim BuyQuant As Integer
    Private Sub txbBuyQuant_TextChanged(sender As Object, e As EventArgs) Handles txbBuyQuant.TextChanged
        If txbBuyQuant.Text = "" Then
            txbBuyQuant.Text = 1
        ElseIf CInt(txbBuyQuant.Text) <= 0 Then
            txbBuyQuant.Text = 1
        End If

        BuyQuant = CInt(txbBuyQuant.Text)
    End Sub

    Dim SacrifCont As Integer
    Private Sub btnSacrif_Click(sender As Object, e As EventArgs) Handles btnSacrif.Click
        If TempAnjos > 0 Then
            Panel_Confirm.Visible = True
            Panel_Confirm.BringToFront()
        End If
    End Sub

    Private Sub btnSim_Click(sender As Object, e As EventArgs) Handles btnSim.Click
        If TempAnjos > 0 Then
            Anjos += TempAnjos
            SacrifCont += 1
            lblSacrNum.Text = "Número de Sacrifícios: " & CStr(SacrifCont)
            Form1_Load(e, e)
        End If
    End Sub

    Private Sub btnNao_Click(sender As Object, e As EventArgs) Handles btnNao.Click
        Panel_Confirm.Visible = False
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Panel_Confirm.Visible = False
    End Sub

    Dim Pagina As Integer = 1
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click

        If Pagina < 9 Then
            Pagina += 1
        ElseIf Pagina = 9 Then
            Pagina = 1
        End If

        AtualizarMelhoria(Pagina)
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        If Pagina = 1 Then
            Pagina = 9
        ElseIf Pagina > 0 Then
            Pagina -= 1
        End If

        AtualizarMelhoria(Pagina)
    End Sub

    Private Sub AtualizarMelhoria(ByVal pag As Integer)

        Select Case pag
            Case 1 To 8
                btnUpgrade1.Visible = True
                btnUpgrade2.Visible = True
                btnUpgrade3.Visible = False

                lblPag.Text = CStr(pag) & "/9"

                btnUpgrade1.Text = "++ Velocidade ++" & Environment.NewLine
                btnUpgrade1.Text &= "Aumenta Velocidade" & Environment.NewLine

                btnUpgrade2.Text = "++ Produção ++" & Environment.NewLine
                btnUpgrade2.Text &= "Aumenta Produção" & Environment.NewLine

                If pag = 1 Then
                    lblName.Text = " FAZENDAS"
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Fazenda.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Fazenda.Upg2)
                ElseIf pag = 2 Then
                    lblName.Text = "FERREIROS"
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Ferreiro.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Ferreiro.Upg2)
                ElseIf pag = 3 Then
                    lblName.Text = " TABERNAS"
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Taberna.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Taberna.Upg2)
                ElseIf pag = 4 Then
                    lblName.Text = " TORRES M."
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Torre.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Torre.Upg2)
                ElseIf pag = 5 Then
                    lblName.Text = "CATEDRAIS"
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Catedral.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Catedral.Upg2)
                ElseIf pag = 6 Then
                    lblName.Text = " CASTELOS"
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Castelo.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Castelo.Upg2)
                ElseIf pag = 7 Then
                    lblName.Text = "PORTAIS C."
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Portal.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Portal.Upg2)
                ElseIf pag = 8 Then
                    lblName.Text = " SALÕES L."
                    btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Salao.Upg1)
                    btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Salao.Upg2)
                End If

            Case 9
                btnUpgrade1.Visible = True
                btnUpgrade2.Visible = True
                btnUpgrade3.Visible = True
                lblPag.Text = CStr(pag) & "/9"

                lblName.Text = "  CLICKERS"
                btnUpgrade1.Text = "++ Velocidade ++" & Environment.NewLine
                btnUpgrade1.Text &= "Aumenta Velocidade Dos Clickers" & Environment.NewLine
                btnUpgrade1.Text &= "Custo: $" & String.Format("{0:n2}", Mouse.Upg1)

                btnUpgrade2.Text = "++ Produção ++" & Environment.NewLine
                btnUpgrade2.Text &= "Aumenta Produção Dos Clicks" & Environment.NewLine
                btnUpgrade2.Text &= "Custo: $" & String.Format("{0:n2}", Mouse.Upg2)

                btnUpgrade3.Text = "++ Clickers ++" & Environment.NewLine
                btnUpgrade3.Text &= "Clicam Automaticamente" & Environment.NewLine

                If ClickersCount < 4 Then
                    btnUpgrade3.Text &= "Custo: $" & String.Format("{0:n2}", Mouse.Upg3)
                Else
                    btnUpgrade3.Text &= "MÁXIMO ALCANÇADO"
                End If

            Case Else
                Pagina = 1
                AtualizarMelhoria(Pagina)

        End Select

    End Sub

    Private Sub btnUpgrade1_Click(sender As Object, e As EventArgs) Handles btnUpgrade1.Click
        If Pagina = 1 Then
            If Money >= Fazenda.Upg1 Then
                Money -= Fazenda.Upg1
                Fazenda.Upg1 *= 1.4
                Fazenda.Speed += 1
            End If
        ElseIf Pagina = 2 Then
            If Money >= Ferreiro.Upg1 Then
                Money -= Ferreiro.Upg1
                Ferreiro.Upg1 *= 1.4
                Ferreiro.Speed += 1
            End If
        ElseIf Pagina = 3 Then
            If Money >= Taberna.Upg1 Then
                Money -= Taberna.Upg1
                Taberna.Upg1 *= 1.4
                Taberna.Speed += 1
            End If
        ElseIf Pagina = 4 Then
            If Money >= Torre.Upg1 Then
                Money -= Torre.Upg1
                Torre.Upg1 *= 1.6
                Torre.Speed += 1
            End If
        ElseIf Pagina = 5 Then
            If Money >= Catedral.Upg1 Then
                Money -= Catedral.Upg1
                Catedral.Upg1 *= 1.6
                Catedral.Speed += 1
            End If
        ElseIf Pagina = 6 Then
            If Money >= Castelo.Upg1 Then
                Money -= Castelo.Upg1
                Castelo.Upg1 *= 1.6
                Castelo.Speed += 1
            End If
        ElseIf Pagina = 7 Then
            If Money >= Portal.Upg1 Then
                Money -= Portal.Upg1
                Portal.Upg1 *= 1.6
                Portal.Speed += 1
            End If
        ElseIf Pagina = 8 Then
            If Money >= Salao.Upg1 Then
                Money -= Salao.Upg1
                Salao.Upg1 *= 1.8
                Salao.Speed += 1
            End If
        ElseIf Pagina = 9 Then
            If Money >= Mouse.Upg1 And ClickersCount > 0 Then
                Money -= Mouse.Upg1
                Mouse.Upg1 *= 1.6
                Mouse.Speed += 4
            End If
        End If
        AtualizarMelhoria(Pagina)
    End Sub

    Private Sub btnUpgrade2_Click(sender As Object, e As EventArgs) Handles btnUpgrade2.Click
        If Pagina = 1 Then
            If Money >= Fazenda.Upg2 Then
                Money -= Fazenda.Upg2
                Fazenda.Upg2 *= 1.4
                Fazenda.Multi += 0.1
            End If
        ElseIf Pagina = 2 Then
            If Money >= Ferreiro.Upg2 Then
                Money -= Ferreiro.Upg2
                Ferreiro.Upg2 *= 1.4
                Ferreiro.Multi += 0.1
            End If
        ElseIf Pagina = 3 Then
            If Money >= Taberna.Upg2 Then
                Money -= Taberna.Upg2
                Taberna.Upg2 *= 1.4
                Taberna.Multi += 0.1
            End If
        ElseIf Pagina = 4 Then
            If Money >= Torre.Upg2 Then
                Money -= Torre.Upg2
                Torre.Upg2 *= 1.6
                Torre.Multi += 0.1
            End If
        ElseIf Pagina = 5 Then
            If Money >= Catedral.Upg2 Then
                Money -= Catedral.Upg2
                Catedral.Upg2 *= 1.6
                Catedral.Multi += 0.1
            End If
        ElseIf Pagina = 6 Then
            If Money >= Castelo.Upg2 Then
                Money -= Castelo.Upg2
                Castelo.Upg2 *= 1.6
                Castelo.Multi += 0.1
            End If
        ElseIf Pagina = 7 Then
            If Money >= Portal.Upg2 Then
                Money -= Portal.Upg2
                Portal.Upg2 *= 1.6
                Portal.Multi += 0.1
            End If
        ElseIf Pagina = 8 Then
            If Money >= Salao.Upg2 Then
                Money -= Salao.Upg2
                Salao.Upg2 *= 1.8
                Salao.Multi += 0.1
            End If
        ElseIf Pagina = 9 Then
            If Money >= Mouse.Upg2 Then
                Money -= Mouse.Upg2
                Mouse.Upg2 *= 1.6
                Mouse.Multi += 0.1
            End If
        End If
        AtualizarMelhoria(Pagina)
    End Sub

    Dim ClickersCount As Integer
    Private Sub btnUpgrade3_Click(sender As Object, e As EventArgs) Handles btnUpgrade3.Click
        If Money >= Mouse.Upg3 And ClickersCount < 4 Then

            Money -= Mouse.Upg3
            ClickersCount += 1

            If ClickersCount = 1 Then
                picCursor1.Visible = True
                Timer_Click1.Start()
                Mouse.Upg3 = 7500000
            ElseIf ClickersCount = 2 Then
                picCursor2.Visible = True
                Timer_Click2.Start()
                Mouse.Upg3 = 86000000
            ElseIf ClickersCount = 3 Then
                picCursor3.Visible = True
                Timer_Click3.Start()
                Mouse.Upg3 = 924000000
            ElseIf ClickersCount = 4 Then
                picCursor4.Visible = True
                Timer_Click4.Start()
            End If

        End If

        AtualizarMelhoria(Pagina)
    End Sub

    Private Sub Timer_Click1_Tick(sender As Object, e As EventArgs) Handles Timer_Click1.Tick

        If pgbClicker1.Value >= pgbClicker1.Maximum / 5 Then
            picCursor1.Top = 139
            picCursor1.Left = 8
        End If

        If pgbClicker1.Value = pgbClicker1.Maximum Then
            pgbClicker1.Value -= pgbClicker1.Maximum
            Money += 1.1 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            TotalMoney += 1.2 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            lblMoney.Text = "$" & String.Format("{0:n2}", Money)

            picCookie.Left = 28
            picCookie.Left += Math.Ceiling(Rnd() * 6) - 3

            picCursor1.Left += 2
            picCursor1.Top += 2
        End If

        pgbClicker1.Increment(20 + Mouse.Speed)

    End Sub

    Private Sub Timer_Click2_Tick(sender As Object, e As EventArgs) Handles Timer_Click2.Tick

        If pgbClicker2.Value >= pgbClicker2.Maximum / 5 Then
            picCursor2.Top = 139
            picCursor2.Left = 186
        End If

        If pgbClicker2.Value = pgbClicker2.Maximum Then
            pgbClicker2.Value -= pgbClicker2.Maximum
            Money += 1.3 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            TotalMoney += 1.3 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            lblMoney.Text = "$" & String.Format("{0:n2}", Money)

            picCookie.Left = 28
            picCookie.Left += Math.Ceiling(Rnd() * 6) - 3

            picCursor2.Left -= 2
            picCursor2.Top += 2
        End If

        pgbClicker2.Increment(20 + Mouse.Speed)

    End Sub

    Private Sub Timer_Click3_Tick(sender As Object, e As EventArgs) Handles Timer_Click3.Tick

        If pgbClicker3.Value >= pgbClicker3.Maximum / 5 Then
            picCursor3.Top = 297
            picCursor3.Left = 186
        End If

        If pgbClicker3.Value = pgbClicker3.Maximum Then
            pgbClicker3.Value -= pgbClicker3.Maximum
            Money += 1.5 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            TotalMoney += 1.5 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            lblMoney.Text = "$" & String.Format("{0:n2}", Money)

            picCookie.Left = 28
            picCookie.Left += Math.Ceiling(Rnd() * 6) - 3

            picCursor3.Left -= 2
            picCursor3.Top -= 2
        End If

        pgbClicker3.Increment(20 + Mouse.Speed)

    End Sub

    Private Sub Timer_Click4_Tick(sender As Object, e As EventArgs) Handles Timer_Click4.Tick

        If pgbClicker4.Value >= pgbClicker4.Maximum / 5 Then
            picCursor4.Top = 297
            picCursor4.Left = 8
        End If

        If pgbClicker4.Value = pgbClicker4.Maximum Then
            pgbClicker4.Value -= pgbClicker4.Maximum
            Money += 1.8 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            TotalMoney += 1.7 * Mouse.Multi * Mouse.Multi2 * MultiAnjo
            lblMoney.Text = "$" & String.Format("{0:n2}", Money)

            picCookie.Left = 28
            picCookie.Left += Math.Ceiling(Rnd() * 6) - 3

            picCursor4.Left += 2
            picCursor4.Top -= 2
        End If

        pgbClicker4.Increment(20 + Mouse.Speed)

    End Sub

    Private Sub lblProd_Click(sender As Object, e As EventArgs) Handles lblProd.Click
        Money2 = TotalMoney - Money2
        If Money2 < 0 Then Money2 = 0

        lblProd.Text = String.Format("{0:n2}", Money2) & "/m"
        Money2 = TotalMoney
        Timer_Prod.Stop()
        Timer_Prod.Start()
    End Sub

    Private Sub lblMoney_Click(sender As Object, e As EventArgs) Handles lblMoney.Click
        ' Money = 9999999999999
    End Sub
End Class
