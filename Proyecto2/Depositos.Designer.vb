<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Depositos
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
        Labeltitulo = New Label()
        DataGridView1 = New DataGridView()
        ComboBox1 = New ComboBox()
        TextBoxMonto = New TextBox()
        DateTimePicker1 = New DateTimePicker()
        ButtonRegistrar = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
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
        ButtonCerrar.TabIndex = 0
        ButtonCerrar.Text = "Cerrar"
        ButtonCerrar.UseVisualStyleBackColor = False
        ' 
        ' Labeltitulo
        ' 
        Labeltitulo.AutoSize = True
        Labeltitulo.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        Labeltitulo.ForeColor = Color.LightSlateGray
        Labeltitulo.Location = New Point(12, 12)
        Labeltitulo.Name = "Labeltitulo"
        Labeltitulo.Size = New Size(170, 45)
        Labeltitulo.TabIndex = 1
        Labeltitulo.Text = "Depósitos"
        Labeltitulo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DataGridView1.BackgroundColor = Color.LightSlateGray
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(403, 93)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.Size = New Size(541, 327)
        DataGridView1.TabIndex = 2
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"transferencia", "deposito directo"})
        ComboBox1.Location = New Point(170, 188)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(215, 23)
        ComboBox1.TabIndex = 3
        ' 
        ' TextBoxMonto
        ' 
        TextBoxMonto.Location = New Point(170, 93)
        TextBoxMonto.MaxLength = 11
        TextBoxMonto.Name = "TextBoxMonto"
        TextBoxMonto.Size = New Size(215, 23)
        TextBoxMonto.TabIndex = 4
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Format = DateTimePickerFormat.Short
        DateTimePicker1.Location = New Point(170, 141)
        DateTimePicker1.MaxDate = New Date(2025, 12, 31, 0, 0, 0, 0)
        DateTimePicker1.MinDate = New Date(2000, 1, 1, 0, 0, 0, 0)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(215, 23)
        DateTimePicker1.TabIndex = 5
        ' 
        ' ButtonRegistrar
        ' 
        ButtonRegistrar.BackColor = Color.White
        ButtonRegistrar.FlatAppearance.BorderColor = Color.LightSlateGray
        ButtonRegistrar.FlatAppearance.MouseDownBackColor = Color.LightSteelBlue
        ButtonRegistrar.FlatAppearance.MouseOverBackColor = Color.Gainsboro
        ButtonRegistrar.FlatStyle = FlatStyle.Flat
        ButtonRegistrar.Font = New Font("Segoe UI", 11F)
        ButtonRegistrar.Location = New Point(286, 232)
        ButtonRegistrar.Name = "ButtonRegistrar"
        ButtonRegistrar.Size = New Size(99, 40)
        ButtonRegistrar.TabIndex = 6
        ButtonRegistrar.Text = "Registrar"
        ButtonRegistrar.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F)
        Label1.Location = New Point(22, 96)
        Label1.Name = "Label1"
        Label1.Size = New Size(141, 20)
        Label1.TabIndex = 7
        Label1.Text = "Monto del depósito"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11F)
        Label2.Location = New Point(22, 144)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 20)
        Label2.TabIndex = 8
        Label2.Text = "Fecha del depósito"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11F)
        Label3.Location = New Point(22, 191)
        Label3.Name = "Label3"
        Label3.Size = New Size(123, 20)
        Label3.TabIndex = 9
        Label3.Text = "Tipo de depósito"
        ' 
        ' Depositos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(968, 441)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(ButtonRegistrar)
        Controls.Add(DateTimePicker1)
        Controls.Add(TextBoxMonto)
        Controls.Add(ComboBox1)
        Controls.Add(DataGridView1)
        Controls.Add(Labeltitulo)
        Controls.Add(ButtonCerrar)
        FormBorderStyle = FormBorderStyle.None
        Name = "Depositos"
        Text = "Depositos"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ButtonCerrar As Button
    Friend WithEvents Labeltitulo As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBoxMonto As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents ButtonRegistrar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
