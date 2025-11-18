<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Conciliacion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        ButtonCerrar = New Button()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        TextBox5 = New TextBox()
        TextBox6 = New TextBox()
        TextBox7 = New TextBox()
        Label4 = New Label()
        TextBox8 = New TextBox()
        Label6 = New Label()
        TextBox9 = New TextBox()
        Label7 = New Label()
        TextBox10 = New TextBox()
        Panel1 = New Panel()
        TextBoxFecha2 = New TextBox()
        TextBoxFecha1 = New TextBox()
        Panel2 = New Panel()
        TextBoxFecha4 = New TextBox()
        TextBoxFecha3 = New TextBox()
        ButtonRegistrar = New Button()
        Label12 = New Label()
        TextBox14 = New TextBox()
        TextBox13 = New TextBox()
        Label11 = New Label()
        TextBox12 = New TextBox()
        TextBox11 = New TextBox()
        Label10 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        Labeltitulo = New Label()
        DateTimePicker1 = New DateTimePicker()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ButtonCerrar
        ' 
        ButtonCerrar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ButtonCerrar.BackColor = Color.White
        ButtonCerrar.FlatAppearance.BorderColor = Color.LightSlateGray
        ButtonCerrar.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonCerrar.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonCerrar.FlatStyle = FlatStyle.Flat
        ButtonCerrar.Font = New Font("Segoe UI", 11F)
        ButtonCerrar.Location = New Point(845, 17)
        ButtonCerrar.Name = "ButtonCerrar"
        ButtonCerrar.Size = New Size(99, 40)
        ButtonCerrar.TabIndex = 3
        ButtonCerrar.Text = "Cerrar"
        ButtonCerrar.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F)
        Label1.Location = New Point(316, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(70, 20)
        Label1.TabIndex = 4
        Label1.Text = "Empresa "
        ' 
        ' TextBox1
        ' 
        TextBox1.Anchor = AnchorStyles.Top
        TextBox1.BorderStyle = BorderStyle.FixedSingle
        TextBox1.Font = New Font("Segoe UI", 9F)
        TextBox1.Location = New Point(392, 23)
        TextBox1.MaxLength = 50
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(182, 23)
        TextBox1.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11F)
        Label2.Location = New Point(364, 53)
        Label2.Name = "Label2"
        Label2.Size = New Size(151, 20)
        Label2.TabIndex = 6
        Label2.Text = "Conciliación Bancaria"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11F)
        Label3.Location = New Point(276, 76)
        Label3.Name = "Label3"
        Label3.Size = New Size(187, 20)
        Label3.TabIndex = 7
        Label3.Text = "Correspondiente al mes de"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 10F)
        Label5.Location = New Point(7, 15)
        Label5.Name = "Label5"
        Label5.Size = New Size(128, 19)
        Label5.TabIndex = 11
        Label5.Text = "Saldo según libro al"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 10F)
        Label8.Location = New Point(42, 52)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 19)
        Label8.TabIndex = 17
        Label8.Text = "Depósitos"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 10F)
        Label9.Location = New Point(42, 81)
        Label9.Name = "Label9"
        Label9.Size = New Size(121, 19)
        Label9.TabIndex = 18
        Label9.Text = "Cheques anulados"
        ' 
        ' TextBox2
        ' 
        TextBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox2.Font = New Font("Segoe UI", 9F)
        TextBox2.Location = New Point(368, 11)
        TextBox2.MaxLength = 12
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(76, 23)
        TextBox2.TabIndex = 19
        ' 
        ' TextBox3
        ' 
        TextBox3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox3.Font = New Font("Segoe UI", 9F)
        TextBox3.Location = New Point(294, 47)
        TextBox3.MaxLength = 12
        TextBox3.Name = "TextBox3"
        TextBox3.ReadOnly = True
        TextBox3.Size = New Size(76, 23)
        TextBox3.TabIndex = 21
        ' 
        ' TextBox4
        ' 
        TextBox4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox4.Font = New Font("Segoe UI", 9F)
        TextBox4.Location = New Point(294, 76)
        TextBox4.MaxLength = 12
        TextBox4.Name = "TextBox4"
        TextBox4.ReadOnly = True
        TextBox4.Size = New Size(76, 23)
        TextBox4.TabIndex = 22
        ' 
        ' TextBox5
        ' 
        TextBox5.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox5.Font = New Font("Segoe UI", 9F)
        TextBox5.Location = New Point(368, 110)
        TextBox5.MaxLength = 12
        TextBox5.Name = "TextBox5"
        TextBox5.ReadOnly = True
        TextBox5.Size = New Size(76, 23)
        TextBox5.TabIndex = 23
        ' 
        ' TextBox6
        ' 
        TextBox6.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox6.Font = New Font("Segoe UI", 9F)
        TextBox6.Location = New Point(368, 139)
        TextBox6.MaxLength = 12
        TextBox6.Name = "TextBox6"
        TextBox6.ReadOnly = True
        TextBox6.Size = New Size(76, 23)
        TextBox6.TabIndex = 24
        ' 
        ' TextBox7
        ' 
        TextBox7.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox7.Font = New Font("Segoe UI", 9F)
        TextBox7.Location = New Point(294, 171)
        TextBox7.MaxLength = 12
        TextBox7.Name = "TextBox7"
        TextBox7.ReadOnly = True
        TextBox7.Size = New Size(76, 23)
        TextBox7.TabIndex = 25
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 10F)
        Label4.Location = New Point(42, 174)
        Label4.Name = "Label4"
        Label4.Size = New Size(111, 19)
        Label4.TabIndex = 26
        Label4.Text = "Cheques girados"
        ' 
        ' TextBox8
        ' 
        TextBox8.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox8.Font = New Font("Segoe UI", 9F)
        TextBox8.Location = New Point(368, 200)
        TextBox8.MaxLength = 12
        TextBox8.Name = "TextBox8"
        TextBox8.ReadOnly = True
        TextBox8.Size = New Size(76, 23)
        TextBox8.TabIndex = 27
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 10F)
        Label6.Location = New Point(7, 233)
        Label6.Name = "Label6"
        Label6.Size = New Size(120, 19)
        Label6.TabIndex = 28
        Label6.Text = "Saldo conciliado al"
        ' 
        ' TextBox9
        ' 
        TextBox9.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox9.Font = New Font("Segoe UI", 9F)
        TextBox9.Location = New Point(368, 229)
        TextBox9.MaxLength = 12
        TextBox9.Name = "TextBox9"
        TextBox9.ReadOnly = True
        TextBox9.Size = New Size(76, 23)
        TextBox9.TabIndex = 30
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 10F)
        Label7.Location = New Point(5, 15)
        Label7.Name = "Label7"
        Label7.Size = New Size(116, 19)
        Label7.TabIndex = 31
        Label7.Text = "Saldo en banco al"
        ' 
        ' TextBox10
        ' 
        TextBox10.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox10.Font = New Font("Segoe UI", 9F)
        TextBox10.Location = New Point(365, 11)
        TextBox10.MaxLength = 12
        TextBox10.Name = "TextBox10"
        TextBox10.Size = New Size(76, 23)
        TextBox10.TabIndex = 33
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(TextBoxFecha2)
        Panel1.Controls.Add(TextBoxFecha1)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(TextBox9)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(TextBox8)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(TextBox7)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(TextBox6)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(TextBox5)
        Panel1.Controls.Add(TextBox2)
        Panel1.Controls.Add(TextBox4)
        Panel1.Controls.Add(TextBox3)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(451, 299)
        Panel1.TabIndex = 34
        ' 
        ' TextBoxFecha2
        ' 
        TextBoxFecha2.Font = New Font("Segoe UI", 9F)
        TextBoxFecha2.Location = New Point(133, 229)
        TextBoxFecha2.MaxLength = 12
        TextBoxFecha2.Name = "TextBoxFecha2"
        TextBoxFecha2.ReadOnly = True
        TextBoxFecha2.Size = New Size(146, 23)
        TextBoxFecha2.TabIndex = 32
        ' 
        ' TextBoxFecha1
        ' 
        TextBoxFecha1.Font = New Font("Segoe UI", 9F)
        TextBoxFecha1.Location = New Point(141, 11)
        TextBoxFecha1.MaxLength = 12
        TextBoxFecha1.Name = "TextBoxFecha1"
        TextBoxFecha1.ReadOnly = True
        TextBoxFecha1.Size = New Size(138, 23)
        TextBoxFecha1.TabIndex = 31
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(TextBoxFecha4)
        Panel2.Controls.Add(TextBoxFecha3)
        Panel2.Controls.Add(ButtonRegistrar)
        Panel2.Controls.Add(TextBox10)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(TextBox14)
        Panel2.Controls.Add(TextBox13)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(TextBox12)
        Panel2.Controls.Add(TextBox11)
        Panel2.Controls.Add(Label10)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(465, 3)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(452, 299)
        Panel2.TabIndex = 35
        ' 
        ' TextBoxFecha4
        ' 
        TextBoxFecha4.Font = New Font("Segoe UI", 9F)
        TextBoxFecha4.Location = New Point(202, 139)
        TextBoxFecha4.MaxLength = 12
        TextBoxFecha4.Name = "TextBoxFecha4"
        TextBoxFecha4.ReadOnly = True
        TextBoxFecha4.Size = New Size(146, 23)
        TextBoxFecha4.TabIndex = 41
        ' 
        ' TextBoxFecha3
        ' 
        TextBoxFecha3.Font = New Font("Segoe UI", 9F)
        TextBoxFecha3.Location = New Point(127, 11)
        TextBoxFecha3.MaxLength = 12
        TextBoxFecha3.Name = "TextBoxFecha3"
        TextBoxFecha3.ReadOnly = True
        TextBoxFecha3.Size = New Size(146, 23)
        TextBoxFecha3.TabIndex = 33
        ' 
        ' ButtonRegistrar
        ' 
        ButtonRegistrar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonRegistrar.BackColor = Color.WhiteSmoke
        ButtonRegistrar.FlatAppearance.BorderColor = Color.LightSlateGray
        ButtonRegistrar.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonRegistrar.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonRegistrar.FlatStyle = FlatStyle.Flat
        ButtonRegistrar.Font = New Font("Segoe UI", 11F)
        ButtonRegistrar.Location = New Point(342, 246)
        ButtonRegistrar.Name = "ButtonRegistrar"
        ButtonRegistrar.Size = New Size(99, 40)
        ButtonRegistrar.TabIndex = 36
        ButtonRegistrar.Text = "Registrar"
        ButtonRegistrar.UseVisualStyleBackColor = False
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10F)
        Label12.Location = New Point(5, 142)
        Label12.Name = "Label12"
        Label12.Size = New Size(191, 19)
        Label12.TabIndex = 36
        Label12.Text = "Saldo conciliado igual a banco"
        ' 
        ' TextBox14
        ' 
        TextBox14.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox14.Font = New Font("Segoe UI", 9F)
        TextBox14.Location = New Point(365, 139)
        TextBox14.MaxLength = 12
        TextBox14.Name = "TextBox14"
        TextBox14.ReadOnly = True
        TextBox14.Size = New Size(76, 23)
        TextBox14.TabIndex = 40
        ' 
        ' TextBox13
        ' 
        TextBox13.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox13.Font = New Font("Segoe UI", 9F)
        TextBox13.Location = New Point(365, 110)
        TextBox13.MaxLength = 12
        TextBox13.Name = "TextBox13"
        TextBox13.ReadOnly = True
        TextBox13.Size = New Size(76, 23)
        TextBox13.TabIndex = 39
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 10F)
        Label11.Location = New Point(57, 80)
        Label11.Name = "Label11"
        Label11.Size = New Size(148, 19)
        Label11.TabIndex = 38
        Label11.Text = "Cheques en circulación"
        ' 
        ' TextBox12
        ' 
        TextBox12.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox12.Font = New Font("Segoe UI", 9F)
        TextBox12.Location = New Point(290, 77)
        TextBox12.MaxLength = 12
        TextBox12.Name = "TextBox12"
        TextBox12.ReadOnly = True
        TextBox12.Size = New Size(76, 23)
        TextBox12.TabIndex = 37
        ' 
        ' TextBox11
        ' 
        TextBox11.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TextBox11.Font = New Font("Segoe UI", 9F)
        TextBox11.Location = New Point(290, 47)
        TextBox11.MaxLength = 12
        TextBox11.Name = "TextBox11"
        TextBox11.ReadOnly = True
        TextBox11.Size = New Size(76, 23)
        TextBox11.TabIndex = 36
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 10F)
        Label10.Location = New Point(57, 51)
        Label10.Name = "Label10"
        Label10.Size = New Size(140, 19)
        Label10.TabIndex = 36
        Label10.Text = "Depósitos en tránsito"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 5F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(Panel1, 0, 0)
        TableLayoutPanel1.Controls.Add(Panel2, 2, 0)
        TableLayoutPanel1.Location = New Point(24, 124)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(920, 305)
        TableLayoutPanel1.TabIndex = 36
        ' 
        ' Labeltitulo
        ' 
        Labeltitulo.AutoSize = True
        Labeltitulo.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        Labeltitulo.ForeColor = Color.LightSlateGray
        Labeltitulo.Location = New Point(12, 12)
        Labeltitulo.Name = "Labeltitulo"
        Labeltitulo.Size = New Size(201, 45)
        Labeltitulo.TabIndex = 37
        Labeltitulo.Text = "Conciliación"
        Labeltitulo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Anchor = AnchorStyles.Top
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.Location = New Point(469, 76)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(179, 23)
        DateTimePicker1.TabIndex = 42
        ' 
        ' Conciliacion
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(968, 441)
        Controls.Add(DateTimePicker1)
        Controls.Add(Labeltitulo)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Controls.Add(ButtonCerrar)
        FormBorderStyle = FormBorderStyle.None
        Name = "Conciliacion"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents ButtonCerrar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TextBox13 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents TextBox11 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TextBox14 As TextBox
    Friend WithEvents ButtonRegistrar As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Labeltitulo As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents TextBoxFecha2 As TextBox
    Friend WithEvents TextBoxFecha1 As TextBox
    Friend WithEvents TextBoxFecha4 As TextBox
    Friend WithEvents TextBoxFecha3 As TextBox
End Class
