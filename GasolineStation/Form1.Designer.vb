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
        components = New ComponentModel.Container()
        Label1 = New Label()
        Timer1 = New Timer(components)
        txtNumberOfLiters = New TextBox()
        txtPrice = New TextBox()
        Label2 = New Label()
        txtPricePerLiter = New Label()
        txtPricePerLiters = New TextBox()
        btnDiesel = New Button()
        btnUnleaded = New Button()
        btnPremium = New Button()
        GroupBox1 = New GroupBox()
        btnClr = New Button()
        btn0 = New Button()
        btnDot = New Button()
        btnStart = New Button()
        btn9 = New Button()
        btn8 = New Button()
        btn7 = New Button()
        btn6 = New Button()
        btn5 = New Button()
        btn4 = New Button()
        btn3 = New Button()
        btn2 = New Button()
        btn1 = New Button()
        GroupBox2 = New GroupBox()
        GroupBox3 = New GroupBox()
        Label4 = New Label()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        GroupBox4 = New GroupBox()
        Label3 = New Label()
        Button1 = New Button()
        lblProgress = New Label()
        ProgressBar1 = New ProgressBar()
        DataGridView1 = New DataGridView()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Cursor = Cursors.IBeam
        Label1.Font = New Font("Arial Rounded MT Bold", 22F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(202, 27)
        Label1.Name = "Label1"
        Label1.Size = New Size(375, 51)
        Label1.TabIndex = 0
        Label1.Text = "Gasoline Station"
        ' 
        ' Timer1
        ' 
        ' 
        ' txtNumberOfLiters
        ' 
        txtNumberOfLiters.Location = New Point(35, 123)
        txtNumberOfLiters.Name = "txtNumberOfLiters"
        txtNumberOfLiters.Size = New Size(233, 31)
        txtNumberOfLiters.TabIndex = 1
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(473, 123)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(247, 31)
        txtPrice.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(473, 157)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 32)
        Label2.TabIndex = 3
        Label2.Text = "Price"
        ' 
        ' txtPricePerLiter
        ' 
        txtPricePerLiter.AutoSize = True
        txtPricePerLiter.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPricePerLiter.ForeColor = SystemColors.ControlLight
        txtPricePerLiter.Location = New Point(473, 252)
        txtPricePerLiter.Name = "txtPricePerLiter"
        txtPricePerLiter.Size = New Size(222, 32)
        txtPricePerLiter.TabIndex = 6
        txtPricePerLiter.Text = "Price per Liter (Php)"
        ' 
        ' txtPricePerLiters
        ' 
        txtPricePerLiters.Location = New Point(473, 218)
        txtPricePerLiters.Name = "txtPricePerLiters"
        txtPricePerLiters.Size = New Size(247, 31)
        txtPricePerLiters.TabIndex = 5
        ' 
        ' btnDiesel
        ' 
        btnDiesel.BackColor = Color.Orange
        btnDiesel.ForeColor = SystemColors.ActiveCaptionText
        btnDiesel.Location = New Point(74, 166)
        btnDiesel.Name = "btnDiesel"
        btnDiesel.Size = New Size(112, 34)
        btnDiesel.TabIndex = 7
        btnDiesel.Text = "Diesel"
        btnDiesel.UseVisualStyleBackColor = False
        ' 
        ' btnUnleaded
        ' 
        btnUnleaded.BackColor = Color.Green
        btnUnleaded.Location = New Point(53, 298)
        btnUnleaded.Name = "btnUnleaded"
        btnUnleaded.Size = New Size(161, 34)
        btnUnleaded.TabIndex = 8
        btnUnleaded.Text = "Unleaded"
        btnUnleaded.UseVisualStyleBackColor = False
        ' 
        ' btnPremium
        ' 
        btnPremium.BackColor = Color.Red
        btnPremium.Location = New Point(76, 444)
        btnPremium.Name = "btnPremium"
        btnPremium.Size = New Size(112, 34)
        btnPremium.TabIndex = 9
        btnPremium.Text = "Premium"
        btnPremium.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnClr)
        GroupBox1.Controls.Add(btn0)
        GroupBox1.Controls.Add(btnDot)
        GroupBox1.Controls.Add(btnStart)
        GroupBox1.Controls.Add(btn9)
        GroupBox1.Controls.Add(btn8)
        GroupBox1.Controls.Add(btn7)
        GroupBox1.Controls.Add(btn6)
        GroupBox1.Controls.Add(btn5)
        GroupBox1.Controls.Add(btn4)
        GroupBox1.Controls.Add(btn3)
        GroupBox1.Controls.Add(btn2)
        GroupBox1.Controls.Add(btn1)
        GroupBox1.Location = New Point(35, 218)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(325, 251)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        ' 
        ' btnClr
        ' 
        btnClr.Font = New Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClr.Location = New Point(137, 183)
        btnClr.Name = "btnClr"
        btnClr.Size = New Size(43, 45)
        btnClr.TabIndex = 14
        btnClr.Text = "CLR"
        btnClr.UseVisualStyleBackColor = True
        ' 
        ' btn0
        ' 
        btn0.Location = New Point(88, 183)
        btn0.Name = "btn0"
        btn0.Size = New Size(43, 45)
        btn0.TabIndex = 13
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = True
        ' 
        ' btnDot
        ' 
        btnDot.Location = New Point(39, 183)
        btnDot.Name = "btnDot"
        btnDot.Size = New Size(43, 45)
        btnDot.TabIndex = 12
        btnDot.Text = "."
        btnDot.UseVisualStyleBackColor = True
        ' 
        ' btnStart
        ' 
        btnStart.ForeColor = Color.Black
        btnStart.Location = New Point(197, 30)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(112, 198)
        btnStart.TabIndex = 11
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = True
        ' 
        ' btn9
        ' 
        btn9.Location = New Point(137, 132)
        btn9.Name = "btn9"
        btn9.Size = New Size(43, 45)
        btn9.TabIndex = 8
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = True
        ' 
        ' btn8
        ' 
        btn8.Location = New Point(88, 132)
        btn8.Name = "btn8"
        btn8.Size = New Size(43, 45)
        btn8.TabIndex = 7
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = True
        ' 
        ' btn7
        ' 
        btn7.Location = New Point(39, 132)
        btn7.Name = "btn7"
        btn7.Size = New Size(43, 45)
        btn7.TabIndex = 6
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = True
        ' 
        ' btn6
        ' 
        btn6.Location = New Point(137, 81)
        btn6.Name = "btn6"
        btn6.Size = New Size(43, 45)
        btn6.TabIndex = 5
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(88, 81)
        btn5.Name = "btn5"
        btn5.Size = New Size(43, 45)
        btn5.TabIndex = 4
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(39, 81)
        btn4.Name = "btn4"
        btn4.Size = New Size(43, 45)
        btn4.TabIndex = 3
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(137, 30)
        btn3.Name = "btn3"
        btn3.Size = New Size(43, 45)
        btn3.TabIndex = 2
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(88, 30)
        btn2.Name = "btn2"
        btn2.Size = New Size(43, 45)
        btn2.TabIndex = 1
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(39, 30)
        btn1.Name = "btn1"
        btn1.Size = New Size(43, 45)
        btn1.TabIndex = 0
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Red
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Location = New Point(12, 0)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(746, 92)
        GroupBox2.TabIndex = 11
        GroupBox2.TabStop = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.MidnightBlue
        GroupBox3.Controls.Add(Label4)
        GroupBox3.Controls.Add(btnUnleaded)
        GroupBox3.Controls.Add(btnPremium)
        GroupBox3.Controls.Add(PictureBox3)
        GroupBox3.Controls.Add(PictureBox2)
        GroupBox3.Controls.Add(PictureBox1)
        GroupBox3.Controls.Add(btnDiesel)
        GroupBox3.Location = New Point(764, 0)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(276, 490)
        GroupBox3.TabIndex = 12
        GroupBox3.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Cursor = Cursors.IBeam
        Label4.Font = New Font("Arial Rounded MT Bold", 16F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(53, 30)
        Label4.Name = "Label4"
        Label4.Size = New Size(162, 37)
        Label4.TabIndex = 1
        Label4.Text = "Gas Type"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.Untitled_design__3_
        PictureBox3.Location = New Point(29, 328)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(218, 132)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 16
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.pngwing_com__1_
        PictureBox2.Location = New Point(64, 217)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(150, 75)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 15
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.pngwing_com
        PictureBox1.Location = New Point(64, 88)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(150, 75)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 14
        PictureBox1.TabStop = False
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.MidnightBlue
        GroupBox4.Controls.Add(Label3)
        GroupBox4.Controls.Add(Button1)
        GroupBox4.Controls.Add(lblProgress)
        GroupBox4.Controls.Add(ProgressBar1)
        GroupBox4.Controls.Add(GroupBox1)
        GroupBox4.Controls.Add(txtNumberOfLiters)
        GroupBox4.Controls.Add(txtPrice)
        GroupBox4.Controls.Add(Label2)
        GroupBox4.Controls.Add(txtPricePerLiter)
        GroupBox4.Controls.Add(txtPricePerLiters)
        GroupBox4.Location = New Point(12, 0)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(746, 490)
        GroupBox4.TabIndex = 14
        GroupBox4.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(35, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(194, 32)
        Label3.TabIndex = 20
        Label3.Text = "Number of Liters"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(3, 27)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 34)
        Button1.TabIndex = 19
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lblProgress
        ' 
        lblProgress.AutoSize = True
        lblProgress.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblProgress.ForeColor = SystemColors.ControlLightLight
        lblProgress.Location = New Point(473, 428)
        lblProgress.Name = "lblProgress"
        lblProgress.Size = New Size(0, 32)
        lblProgress.TabIndex = 18
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(473, 387)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(247, 34)
        ProgressBar1.TabIndex = 17
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.ControlLight
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 496)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(1028, 206)
        DataGridView1.TabIndex = 15
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(1054, 714)
        Controls.Add(DataGridView1)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents txtNumberOfLiters As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPricePerLiter As Label
    Friend WithEvents txtPricePerLiters As TextBox
    Friend WithEvents btnDiesel As Button
    Friend WithEvents btnUnleaded As Button
    Friend WithEvents btnPremium As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btn1 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnStart As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnClr As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnDot As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblProgress As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label3 As Label

End Class
